# ================================================================
#  Medical Center Reception - build script for Blender GUI (3.6 / 4.x / 5.x)
#  Run:  Scripting > Text > Open this file > Run Script
#  Textures are read from the "textures" folder next to this script.
# ================================================================
import bpy, bmesh, math, os, sys, random
from mathutils import Vector, Matrix, Euler

BASE = r"C:\Users\Haruthai\Desktop\MedicalReception_FBX"
TEX = os.path.join(BASE, "textures")
OUT = BASE
COLL = None

def step(msg):
    print("[MedicalReception]", msg)
    if not bpy.app.background:
        try:
            for a in bpy.context.screen.areas:
                if a.type == 'VIEW_3D':
                    for sp in a.spaces:
                        if sp.type == 'VIEW_3D':
                            sp.shading.type = 'MATERIAL'
            bpy.ops.wm.redraw_timer(type='DRAW_WIN_SWAP', iterations=1)
        except Exception as e:
            print('redraw skipped', e)

# ---- clear current scene (keeps the UI)
for o in list(bpy.data.objects):
    bpy.data.objects.remove(o, do_unlink=True)
for coll in (bpy.data.meshes, bpy.data.materials, bpy.data.lights, bpy.data.cameras, bpy.data.images):
    for b in list(coll):
        if b.users == 0:
            coll.remove(b)
for c in list(bpy.data.collections):
    if c.name.startswith('Render_Lights'):
        bpy.data.collections.remove(c)

# ---------------- helpers
from mathutils import Vector, Matrix, Euler

_imgs = {}

def img(name, data=False):
    key = (name, data)
    if key in _imgs: return _imgs[key]
    im = bpy.data.images.load(os.path.join(TEX, name), check_existing=True)
    if data:
        im.colorspace_settings.name = 'Non-Color'
    _imgs[key] = im
    return im

def _tex(nt, image, x, y):
    n = nt.nodes.new('ShaderNodeTexImage'); n.image = image; n.location = (x, y)
    return n

def mat(name, base=None, color=(0.8, 0.8, 0.8), rough=None, rough_val=0.5, normal=None, nstr=1.0,
        metal=0.0, emit_img=False, emit_color=None, emit_str=0.0, alpha_tex=False, alpha=1.0,
        transmission=0.0, ior=1.45, coat=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True
    nt = m.node_tree; b = nt.nodes.get('Principled BSDF')
    b.location = (300, 0)
    I = b.inputs
    def _in(*names):
        for n in names:
            if n in I: return I[n]
        return None
    btex = None
    if base:
        btex = _tex(nt, img(base), -400, 300)
        nt.links.new(btex.outputs['Color'], I['Base Color'])
        if alpha_tex:
            nt.links.new(btex.outputs['Alpha'], I['Alpha'])
    else:
        I['Base Color'].default_value = (*color, 1.0)
    if rough:
        t = _tex(nt, img(rough, True), -400, 0)
        nt.links.new(t.outputs['Color'], I['Roughness'])
    else:
        I['Roughness'].default_value = rough_val
    if normal:
        t = _tex(nt, img(normal, True), -700, -300)
        nm = nt.nodes.new('ShaderNodeNormalMap'); nm.location = (-200, -300); nm.inputs['Strength'].default_value = nstr
        nt.links.new(t.outputs['Color'], nm.inputs['Color']); nt.links.new(nm.outputs['Normal'], I['Normal'])
    I['Metallic'].default_value = metal
    if not alpha_tex: I['Alpha'].default_value = alpha
    if transmission > 0:
        _in('Transmission Weight', 'Transmission').default_value = transmission
        I['IOR'].default_value = ior
    if coat > 0:
        _in('Coat Weight', 'Clearcoat').default_value = coat
    if emit_img and btex is not None:
        nt.links.new(btex.outputs['Color'], _in('Emission Color', 'Emission'))
        I['Emission Strength'].default_value = emit_str
    elif emit_color is not None:
        _in('Emission Color', 'Emission').default_value = (*emit_color, 1.0)
        I['Emission Strength'].default_value = emit_str
    if alpha_tex or alpha < 1.0:
        for attr, val in (('blend_method', 'HASHED'), ('surface_render_method', 'DITHERED')):
            if hasattr(m, attr):
                try: setattr(m, attr, val)
                except Exception: pass
        if hasattr(m, 'use_backface_culling'): m.use_backface_culling = False
    if base is None:
        m.diffuse_color = (*color, 1.0)
    return m

def proj(w, n):
    ax = max(range(3), key=lambda i: abs(n[i]))
    if ax == 0: return (w.y if n.x > 0 else -w.y, w.z)
    if ax == 1: return (-w.x if n.y > 0 else w.x, w.z)
    return (w.x, w.y if n.z > 0 else -w.y)

class Item:
    def __init__(self, name, loc=(0, 0, 0), rotz=0.0, parent=None):
        self.name = name; self.parent = parent
        self.bm = bmesh.new(); self.uvl = self.bm.loops.layers.uv.verify()
        self.mats = []
        self.M = Matrix.Translation(Vector(loc)) @ Matrix.Rotation(math.radians(rotz), 4, 'Z')

    def _mi(self, m):
        if m not in self.mats: self.mats.append(m)
        return self.mats.index(m)

    def _faces(self, faces, m, s=1.0, uvrot=False, off=(0.0, 0.0)):
        idx = self._mi(m); R = self.M.to_3x3()
        for f in faces:
            f.material_index = idx
            f.normal_update()
            n = (R @ f.normal).normalized()
            for l in f.loops:
                w = self.M @ l.vert.co
                u, v = proj(w, n)
                if uvrot: u, v = v, -u
                l[self.uvl].uv = (u / s + off[0], v / s + off[1])

    def _new_faces(self, verts):
        return list({f for v in verts for f in v.link_faces})

    def box(self, m, c, size, rot=(0, 0, 0), s=1.0, uvrot=False):
        M = Matrix.Translation(Vector(c)) @ Euler([math.radians(a) for a in rot]).to_matrix().to_4x4() @ Matrix.Diagonal((*size, 1))
        r = bmesh.ops.create_cube(self.bm, size=1.0, matrix=M)
        self._faces(self._new_faces(r['verts']), m, s, uvrot)

    def bb(self, m, mn, mx, s=1.0, uvrot=False):
        mn = Vector(mn); mx = Vector(mx)
        self.box(m, (mn + mx) / 2, mx - mn, s=s, uvrot=uvrot)

    def cyl(self, m, c, r, h, seg=12, r2=None, rot=(0, 0, 0), s=1.0, caps=True):
        R = Euler([math.radians(a) for a in rot]).to_matrix().to_4x4()
        M = Matrix.Translation(Vector(c)) @ R @ Matrix.Translation((0, 0, h / 2))
        res = bmesh.ops.create_cone(self.bm, cap_ends=caps, cap_tris=False, segments=seg, radius1=r,
                                    radius2=r if r2 is None else r2, depth=h, matrix=M)
        self._faces(self._new_faces(res['verts']), m, s)

    def tube(self, m, p0, p1, r, seg=6, s=1.0):
        p0 = Vector(p0); p1 = Vector(p1); d = p1 - p0
        q = Vector((0, 0, 1)).rotation_difference(d.normalized()).to_matrix().to_4x4()
        M = Matrix.Translation((p0 + p1) / 2) @ q
        res = bmesh.ops.create_cone(self.bm, cap_ends=True, cap_tris=False, segments=seg, radius1=r, radius2=r, depth=d.length, matrix=M)
        self._faces(self._new_faces(res['verts']), m, s)

    def sphere(self, m, c, r, seg=8, rings=5, scale=(1, 1, 1), s=1.0):
        M = Matrix.Translation(Vector(c)) @ Matrix.Diagonal((*scale, 1))
        res = bmesh.ops.create_uvsphere(self.bm, u_segments=seg, v_segments=rings, radius=r, matrix=M)
        self._faces(self._new_faces(res['verts']), m, s)

    def poly(self, m, pts, uvs=None, s=1.0):
        vs = [self.bm.verts.new(Vector(p)) for p in pts]
        f = self.bm.faces.new(vs)
        if uvs is None:
            self._faces([f], m, s)
        else:
            f.material_index = self._mi(m)
            for l, uv in zip(f.loops, uvs): l[self.uvl].uv = uv
        return f

    def quad(self, m, c, right, up, w, h, uv=(0, 0, 1, 1), box=False, s=1.0):
        c = Vector(c); r = Vector(right).normalized() * (w / 2); u = Vector(up).normalized() * (h / 2)
        pts = [c - r - u, c + r - u, c + r + u, c - r + u]
        u0, v0, u1, v1 = uv
        return self.poly(m, pts, None if box else [(u0, v0), (u1, v0), (u1, v1), (u0, v1)], s)

    def disc(self, m, c, right, up, r, seg=24):
        c = Vector(c); R = Vector(right).normalized(); U = Vector(up).normalized()
        pts = []; uvs = []
        for i in range(seg):
            a = 2 * math.pi * i / seg
            pts.append(c + r * (math.cos(a) * R + math.sin(a) * U)); uvs.append((0.5 + 0.5 * math.cos(a), 0.5 + 0.5 * math.sin(a)))
        return self.poly(m, pts, uvs)

    def leaf(self, m, base, yaw, pitch, L, W, roll=0.0, bend=0.2, double=True):
        base = Vector(base)
        y, p = math.radians(yaw), math.radians(pitch)
        D = Vector((math.cos(p) * math.cos(y), math.cos(p) * math.sin(y), math.sin(p)))
        S = D.cross(Vector((0, 0, 1)))
        if S.length < 1e-4: S = Vector((1, 0, 0))
        S.normalize()
        S = Matrix.Rotation(math.radians(roll), 3, D) @ S
        Z = Vector((0, 0, 1))
        rows = [base, base + D * (L * 0.5) - Z * (bend * L * 0.25), base + D * L - Z * (bend * L)]
        vs = [(r - S * (W / 2), r + S * (W / 2)) for r in rows]
        vv = [0.0, 0.5, 1.0]
        for i in range(2):
            pts = [vs[i][0], vs[i][1], vs[i + 1][1], vs[i + 1][0]]
            uvs = [(0, vv[i]), (1, vv[i]), (1, vv[i + 1]), (0, vv[i + 1])]
            self.poly(m, pts, uvs)
            if double:
                self.poly(m, pts[::-1], uvs[::-1])

    def finish(self, recenter=True):
        bm = self.bm
        if recenter and len(bm.verts):
            xs = [v.co.x for v in bm.verts]; ys = [v.co.y for v in bm.verts]; zs = [v.co.z for v in bm.verts]
            off = Vector(((min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2, min(zs)))
            for v in bm.verts: v.co -= off
            self.M = self.M @ Matrix.Translation(off)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6) if False else None
        me = bpy.data.meshes.new(self.name)
        bm.to_mesh(me); bm.free()
        for m in self.mats: me.materials.append(m)
        ob = bpy.data.objects.new(self.name, me)
        ob.matrix_world = self.M
        COLL.objects.link(ob)
        if self.parent is not None: ob.parent = self.parent
        return ob

def dup(ob, name, loc, rotz=0.0, parent=None):
    o = ob.copy(); o.name = name
    o.matrix_world = Matrix.Translation(Vector(loc)) @ Matrix.Rotation(math.radians(rotz), 4, 'Z')
    COLL.objects.link(o)
    if parent is not None: o.parent = parent
    return o

def empty(name, parent=None):
    e = bpy.data.objects.new(name, None); e.empty_display_size = 0.5
    COLL.objects.link(e)
    if parent is not None: e.parent = parent
    return e

# ---------------- scene
scene = bpy.context.scene
COLL = scene.collection
random.seed(7)

# =============================================================== MATERIALS
M = {}
M['floor'] = mat('M_FloorTile', 'floor_tile_basecolor.jpg', rough='floor_tile_roughness.jpg', normal='floor_tile_normal.png', nstr=0.6)
M['wall'] = mat('M_WallPaint_White', 'wall_paint_white_basecolor.jpg', rough='wall_paint_roughness.jpg', normal='wall_paint_normal.png', nstr=0.3)
M['mint'] = mat('M_WallPaint_Mint', 'wall_paint_mint_basecolor.jpg', rough='wall_paint_roughness.jpg', normal='wall_paint_normal.png', nstr=0.3)
M['slats'] = mat('M_WoodSlats', 'wood_slats_basecolor.jpg', rough='wood_slats_roughness.jpg', normal='wood_slats_normal.png', nstr=1.0)
M['veneer'] = mat('M_WoodVeneer', 'wood_veneer_basecolor.jpg', rough='wood_veneer_roughness.jpg', normal='wood_veneer_normal.png', nstr=0.5)
M['quartz'] = mat('M_Quartz_White', 'quartz_white_basecolor.jpg', rough='quartz_white_roughness.jpg')
M['ceiling'] = mat('M_CeilingTile', 'ceiling_tile_basecolor.jpg', rough='ceiling_tile_roughness.jpg', normal='ceiling_tile_normal.png', nstr=0.7)
M['fabric'] = mat('M_Fabric_Teal', 'fabric_teal_basecolor.jpg', rough='fabric_roughness.jpg', normal='fabric_normal.png', nstr=0.8)
M['blind'] = mat('M_Fabric_Blind', 'fabric_blind_basecolor.jpg', rough_val=0.9, normal='fabric_normal.png', nstr=0.3)
M['leather'] = mat('M_Leather_Black', 'leather_black_basecolor.jpg', rough='leather_roughness.jpg', normal='leather_normal.png', nstr=0.6)
M['metal'] = mat('M_Metal_Brushed', 'metal_brushed_basecolor.jpg', rough='metal_brushed_roughness.jpg', normal='metal_brushed_normal.png', nstr=0.2, metal=1.0)
M['pwhite'] = mat('M_Plastic_White', 'plastic_white_basecolor.jpg', rough_val=0.35, normal='plastic_normal.png', nstr=0.2)
M['pblack'] = mat('M_Plastic_Black', 'plastic_black_basecolor.jpg', rough_val=0.4, normal='plastic_normal.png', nstr=0.2)
M['laminate'] = mat('M_Laminate_White', 'laminate_white_basecolor.jpg', rough_val=0.3, normal='plastic_normal.png', nstr=0.15)
M['ceramic'] = mat('M_Ceramic_Charcoal', 'ceramic_charcoal_basecolor.jpg', rough_val=0.55, normal='plastic_normal.png', nstr=0.4)
M['soil'] = mat('M_Soil', 'soil_basecolor.jpg', rough_val=0.95, normal='soil_normal.png', nstr=1.0)
M['leaf'] = mat('M_Leaf_Broad', 'leaf_broad_basecolor.png', rough_val=0.45, alpha_tex=True)
M['leaf2'] = mat('M_Leaf_Long', 'leaf_long_basecolor.png', rough_val=0.5, alpha_tex=True)
M['trunk'] = mat('M_Trunk', color=(0.22, 0.15, 0.09), rough_val=0.8)
M['keyboard'] = mat('M_Keyboard', 'keyboard_basecolor.jpg', rough_val=0.6)
M['scr_his'] = mat('M_Screen_HIS', 'screen_his_basecolor.jpg', rough_val=0.15, emit_img=True, emit_str=1.6)
M['scr_tv'] = mat('M_Screen_QueueTV', 'screen_queue_tv_basecolor.jpg', rough_val=0.15, emit_img=True, emit_str=1.8)
M['scr_kiosk'] = mat('M_Screen_Kiosk', 'screen_kiosk_basecolor.jpg', rough_val=0.15, emit_img=True, emit_str=1.6)
M['letters'] = mat('M_Sign_Letters', 'sign_letters_basecolor.png', rough_val=0.3, alpha_tex=True, emit_img=True, emit_str=0.6)
M['logo'] = mat('M_Logo_Cross', 'logo_cross_basecolor.png', rough_val=0.3, alpha_tex=True)
M['bulk_sign'] = mat('M_Sign_Bulkhead', 'bulkhead_sign_basecolor.jpg', rough_val=0.4)
M['dir1'] = mat('M_Sign_ExamRooms', 'sign_direction_basecolor.jpg', rough_val=0.35)
M['dir2'] = mat('M_Sign_Restroom', 'sign_direction2_basecolor.jpg', rough_val=0.35)
M['poster1'] = mat('M_Poster_Handwash', 'poster_handwash_basecolor.jpg', rough_val=0.25)
M['poster2'] = mat('M_Poster_Checkup', 'poster_checkup_basecolor.jpg', rough_val=0.25)
M['art'] = mat('M_Art_Canvas', 'art_canvas_basecolor.jpg', rough_val=0.8)
M['clock'] = mat('M_Clock_Face', 'clock_face_basecolor.jpg', rough_val=0.2)
M['exterior'] = mat('M_Exterior_View', 'exterior_view_basecolor.jpg', rough_val=1.0, emit_img=True, emit_str=1.4)
M['band'] = mat('M_Glass_Band', 'glass_band_basecolor.png', rough_val=0.4, alpha_tex=True)
M['mat'] = mat('M_Entrance_Mat', 'entrance_mat_basecolor.jpg', rough_val=0.95)
M['mag1'] = mat('M_Magazine_1', 'magazine_1_basecolor.jpg', rough_val=0.3)
M['mag2'] = mat('M_Magazine_2', 'magazine_2_basecolor.jpg', rough_val=0.3)
M['mag3'] = mat('M_Magazine_3', 'magazine_3_basecolor.jpg', rough_val=0.3)
M['glass'] = mat('M_Glass_Clear', color=(0.86, 0.95, 0.95), rough_val=0.03, alpha=0.16)
M['bottle'] = mat('M_Glass_WaterBottle', color=(0.45, 0.7, 0.95), rough_val=0.05, transmission=1.0, alpha=0.55)
M['neon'] = mat('M_Neon_Teal', color=(0.0, 1.0, 0.82), rough_val=0.3, emit_color=(0.0, 1.0, 0.82), emit_str=18.0)
M['panel'] = mat('M_LightPanel', color=(1, 1, 1), rough_val=0.3, emit_color=(1.0, 0.97, 0.92), emit_str=6.0)
M['led_warm'] = mat('M_LED_Warm', color=(1, 0.9, 0.75), rough_val=0.3, emit_color=(1.0, 0.85, 0.65), emit_str=10.0)
M['led_teal'] = mat('M_LED_Teal', color=(0, 0.9, 0.8), rough_val=0.3, emit_color=(0.0, 0.9, 0.8), emit_str=10.0)
M['downlight'] = mat('M_Downlight', color=(1, 0.95, 0.85), rough_val=0.3, emit_color=(1.0, 0.92, 0.8), emit_str=14.0)
M['b_teal'] = mat('M_Binder_Teal', color=(0.0, 0.42, 0.4), rough_val=0.4)
M['b_navy'] = mat('M_Binder_Navy', color=(0.06, 0.12, 0.3), rough_val=0.4)
M['b_orange'] = mat('M_Binder_Orange', color=(0.85, 0.45, 0.08), rough_val=0.4)
M['paper'] = mat('M_Paper', color=(0.93, 0.93, 0.9), rough_val=0.8)
M['red'] = mat('M_Red', color=(0.75, 0.08, 0.06), rough_val=0.4)
M['blue'] = mat('M_Blue', color=(0.05, 0.25, 0.75), rough_val=0.4)
M['green'] = mat('M_Succulent', color=(0.2, 0.45, 0.25), rough_val=0.6)
M['rubber'] = mat('M_Rubber_Dark', color=(0.03, 0.03, 0.035), rough_val=0.8)

# =============================================================== HIERARCHY
ROOT = empty('MedicalReception')
G = {k: empty(k, ROOT) for k in ['Architecture', 'Reception_Desk', 'Waiting_Area', 'Plants', 'Signage_Decor',
                                   'Ceiling_Fixtures', 'Entrance', 'Exterior_Backdrop']}

X0, X1, Y0, Y1, HT = -6.0, 6.0, -5.0, 5.0, 3.2
WT = 0.15
up = (0, 0, 1)

step('materials ready')
# =============================================================== ARCHITECTURE
fl = Item('Floor', parent=G['Architecture'])
fl.quad(M['floor'], (0, 0, 0), (1, 0, 0), (0, 1, 0), 12, 10, box=True, s=2.4)
fl.quad(M['floor'], (0, -6.6, 0), (1, 0, 0), (0, 1, 0), 6, 3.2, box=True, s=2.4)   # outside entrance apron
fl.finish()

ce = Item('Ceiling', parent=G['Architecture'])
ce.quad(M['ceiling'], (0, 0, HT), (1, 0, 0), (0, -1, 0), 12, 10, box=True, s=2.4)
ce.finish()

W = Item('Walls', parent=G['Architecture'])
# back wall (y=+5)
W.bb(M['wall'], (X0 - WT, Y1, 0), (X1 + WT, Y1 + WT, HT + 0.1), s=2.0)
# left wall (x=-6) with window opening y[-3.9,1.5] z[0.85,2.55]
wy0, wy1, wz0, wz1 = -3.9, 1.5, 0.85, 2.55
W.bb(M['wall'], (X0 - WT, Y0 - WT, 0), (X0, Y1 + WT, wz0), s=2.0)
W.bb(M['wall'], (X0 - WT, Y0 - WT, wz1), (X0, Y1 + WT, HT + 0.1), s=2.0)
W.bb(M['wall'], (X0 - WT, Y0 - WT, wz0), (X0, wy0, wz1), s=2.0)
W.bb(M['wall'], (X0 - WT, wy1, wz0), (X0, Y1 + WT, wz1), s=2.0)
# front wall (y=-5) with entrance opening x[-2.4,2.4] z[0,2.8]
W.bb(M['wall'], (X0 - WT, Y0 - WT, 0), (-2.4, Y0, HT + 0.1), s=2.0)
W.bb(M['wall'], (2.4, Y0 - WT, 0), (X1 + WT, Y0, HT + 0.1), s=2.0)
W.bb(M['wall'], (-2.4, Y0 - WT, 2.8), (2.4, Y0, HT + 0.1), s=2.0)
# right wall (x=+6) mint, corridor door opening y[1.0,2.6] z[0,2.2]
W.bb(M['mint'], (X1, Y0 - WT, 0), (X1 + WT, 1.0, HT + 0.1), s=2.0)
W.bb(M['mint'], (X1, 2.6, 0), (X1 + WT, Y1 + WT, HT + 0.1), s=2.0)
W.bb(M['mint'], (X1, 1.0, 2.2), (X1 + WT, 2.6, HT + 0.1), s=2.0)
# wood slat feature wall behind reception
W.bb(M['slats'], (-3.2, Y1 - 0.06, 0), (3.2, Y1, HT), s=2.0)
W.finish(recenter=False)

# skirting
sk = Item('Skirting', parent=G['Architecture'])
h, t = 0.09, 0.012
sk.bb(M['pblack'], (X0, Y1 - t, 0), (-3.2, Y1, h)); sk.bb(M['pblack'], (3.2, Y1 - t, 0), (X1, Y1, h))
sk.bb(M['pblack'], (X0, Y0, 0), (-2.4, Y0 + t, h)); sk.bb(M['pblack'], (2.4, Y0, 0), (X1, Y0 + t, h))
sk.bb(M['pblack'], (X0, Y0, 0), (X0 + t, Y1, h))
sk.bb(M['pblack'], (X1 - t, Y0, 0), (X1, 1.0, h)); sk.bb(M['pblack'], (X1 - t, 2.6, 0), (X1, Y1, h))
sk.finish(recenter=False)

# --- Window (left wall)
win = Item('Window_Left', parent=G['Architecture'])
fx = X0 - 0.07
for k in range(5):
    yy = wy0 + k * (wy1 - wy0) / 4
    win.bb(M['metal'], (fx - 0.03, yy - 0.025, wz0), (fx + 0.03, yy + 0.025, wz1), s=0.5)
win.bb(M['metal'], (fx - 0.03, wy0, wz0), (fx + 0.03, wy1, wz0 + 0.05), s=0.5)
win.bb(M['metal'], (fx - 0.03, wy0, wz1 - 0.05), (fx + 0.03, wy1, wz1), s=0.5)
win.bb(M['glass'], (fx - 0.006, wy0, wz0), (fx + 0.006, wy1, wz1))
win.bb(M['quartz'], (X0 - 0.02, wy0 - 0.05, wz0 - 0.04), (X0 + 0.17, wy1 + 0.05, wz0))   # sill
bay = (wy1 - wy0) / 4
for k in range(4):
    yc = wy0 + bay * (k + 0.5)
    drop = [0.55, 0.85, 0.4, 0.7][k]
    win.bb(M['blind'], (X0 + 0.04, yc - bay / 2 + 0.03, wz1 - drop), (X0 + 0.045, yc + bay / 2 - 0.03, wz1 - 0.06), s=0.5)
    win.bb(M['pblack'], (X0 + 0.035, yc - bay / 2 + 0.03, wz1 - drop - 0.025), (X0 + 0.05, yc + bay / 2 - 0.03, wz1 - drop))
    win.bb(M['pwhite'], (X0 + 0.02, yc - bay / 2 + 0.02, wz1 - 0.08), (X0 + 0.09, yc + bay / 2 - 0.02, wz1))
    win.cyl(M['pwhite'], (X0 + 0.042, yc + bay / 2 - 0.08, wz1 - drop - 0.35), 0.004, 0.33, seg=4)   # pull cord
win.finish()

# --- Corridor door (right wall)
dr = Item('Door_ExamCorridor', parent=G['Architecture'])
dr.bb(M['laminate'], (X1 - 0.03, 0.94, 0), (X1 + WT, 1.0, 2.26))
dr.bb(M['laminate'], (X1 - 0.03, 2.6, 0), (X1 + WT, 2.66, 2.26))
dr.bb(M['laminate'], (X1 - 0.03, 0.94, 2.2), (X1 + WT, 2.66, 2.26))
for (ya, yb) in [(1.0, 1.795), (1.805, 2.6)]:
    dr.bb(M['veneer'], (X1 + 0.03, ya, 0.01), (X1 + 0.075, yb, 2.19), s=2.0, uvrot=True)
    dr.bb(M['metal'], (X1 + 0.025, ya + 0.02, 0.01), (X1 + 0.03, yb - 0.02, 0.26), s=0.5)   # kick plate
    hy = yb - 0.1 if ya < 1.5 else ya + 0.1
    dr.bb(M['metal'], (X1 + 0.022, hy - 0.06, 1.0), (X1 + 0.03, hy + 0.06, 1.25), s=0.5)   # push plate
    dr.bb(M['glass'], (X1 + 0.028, (ya + yb) / 2 - 0.1, 1.3), (X1 + 0.034, (ya + yb) / 2 + 0.1, 1.95))
dr.finish()
cor = Item('Corridor_Backdrop', parent=G['Architecture'])
cor.quad(M['wall'], (X1 + 1.2, 1.8, 1.4), (0, -1, 0), up, 3, 2.8, box=True, s=2.0)
cor.quad(M['floor'], (X1 + 0.65, 1.8, 0.001), (1, 0, 0), (0, 1, 0), 1.1, 1.8, box=True, s=2.4)
cor.finish()

# --- Entrance glazing (front wall)
en = Item('Entrance_GlassDoors', parent=G['Entrance'])
ey = Y0 - 0.07
for xx in (-2.37, -1.2, 1.2, 2.37):
    en.bb(M['metal'], (xx - 0.035, ey - 0.04, 0), (xx + 0.035, ey + 0.04, 2.8), s=0.5)
en.bb(M['metal'], (-2.4, ey - 0.06, 2.36), (2.4, ey + 0.06, 2.46), s=0.5)     # door header / track
en.bb(M['metal'], (-2.4, ey - 0.04, 2.74), (2.4, ey + 0.04, 2.8), s=0.5)
en.bb(M['metal'], (-2.4, ey - 0.04, 0), (2.4, ey + 0.04, 0.02), s=0.5)
en.bb(M['glass'], (-2.34, ey - 0.006, 0.02), (-1.235, ey + 0.006, 2.36))
en.bb(M['glass'], (1.235, ey - 0.006, 0.02), (2.34, ey + 0.006, 2.36))
en.bb(M['glass'], (-2.34, ey - 0.006, 2.46), (2.34, ey + 0.006, 2.74))
for (xa, xb, dy) in [(-1.18, 0.0, 0.035), (0.0, 1.18, -0.035)]:
    yy = ey + dy
    en.bb(M['metal'], (xa, yy - 0.02, 0.02), (xa + 0.04, yy + 0.02, 2.35), s=0.5)
    en.bb(M['metal'], (xb - 0.04, yy - 0.02, 0.02), (xb, yy + 0.02, 2.35), s=0.5)
    en.bb(M['metal'], (xa, yy - 0.02, 0.02), (xb, yy + 0.02, 0.1), s=0.5)
    en.bb(M['metal'], (xa, yy - 0.02, 2.31), (xb, yy + 0.02, 2.35), s=0.5)
    en.bb(M['glass'], (xa + 0.04, yy - 0.005, 0.1), (xb - 0.04, yy + 0.005, 2.31))
    xc = (xa + xb) / 2
    en.quad(M['band'], (xc, yy + 0.0065, 1.1), (-1, 0, 0), up, 1.12, 0.14)      # inside-facing
    en.quad(M['band'], (xc, yy - 0.0065, 1.1), (1, 0, 0), up, 1.12, 0.14)       # outside-facing
    hx = xb - 0.12 if xa < -0.5 else xa + 0.12
    for sgn in (1, -1):
        en.tube(M['metal'], (hx, yy + sgn * 0.07, 0.8), (hx, yy + sgn * 0.07, 1.4), 0.013, seg=8, s=0.5)
        en.tube(M['metal'], (hx, yy + sgn * 0.005, 0.85), (hx, yy + sgn * 0.07, 0.85), 0.008, seg=6)
        en.tube(M['metal'], (hx, yy + sgn * 0.005, 1.35), (hx, yy + sgn * 0.07, 1.35), 0.008, seg=6)
en.bb(M['pblack'], (-0.18, ey + 0.06, 2.47), (0.18, ey + 0.12, 2.55))     # motion sensor
en.bb(M['led_teal'], (-0.06, ey + 0.121, 2.49), (0.06, ey + 0.123, 2.5))
en.finish()

mt = Item('Entrance_Mat', parent=G['Entrance'])
mt.bb(M['rubber'], (-0.9, -4.85, 0), (0.9, -3.65, 0.008))
mt.quad(M['mat'], (0, -4.25, 0.0085), (1, 0, 0), (0, 1, 0), 1.8, 1.2)
mt.finish()

step('architecture: floor, walls, ceiling, window, doors')
# =============================================================== EXTERIOR BACKDROPS
ex = Item('Exterior_View_Left', parent=G['Exterior_Backdrop'])
ex.quad(M['exterior'], (X0 - 2.2, -1.0, 1.9), (0, 1, 0), up, 16, 6)
ex.finish()
ex = Item('Exterior_View_Front', parent=G['Exterior_Backdrop'])
ex.quad(M['exterior'], (1.5, Y0 - 3.4, 1.9), (-1, 0, 0), up, 16, 6, uv=(0.15, 0, 1.15, 1))
ex.finish()



# ---- executed inside build_room.py namespace ----
# =============================================================== RECEPTION DESK
D = Item('Reception_Counter', parent=G['Reception_Desk'])
# tall section x[-2.4,1.0]
D.bb(M['veneer'], (-2.4, 2.2, 0.1), (1.0, 2.45, 1.08), s=2.0)
D.bb(M['pblack'], (-2.35, 2.27, 0), (0.95, 2.45, 0.1))
D.bb(M['quartz'], (-2.5, 2.1, 1.08), (1.0, 2.5, 1.12))
D.bb(M['led_warm'], (-2.45, 2.13, 1.065), (0.98, 2.17, 1.08))
# low accessible section x[1.0,2.4]
D.bb(M['veneer'], (1.0, 2.2, 0.1), (2.4, 2.45, 0.76), s=2.0)
D.bb(M['pblack'], (1.0, 2.27, 0), (2.35, 2.45, 0.1))
D.bb(M['quartz'], (1.0, 2.1, 0.76), (2.5, 3.2, 0.8))
D.bb(M['led_warm'], (1.02, 2.13, 0.745), (2.48, 2.17, 0.76))
# work surface + end panels
D.bb(M['laminate'], (-2.4, 2.45, 0.72), (1.0, 3.2, 0.75))
D.bb(M['veneer'], (-2.5, 2.2, 0), (-2.4, 3.2, 1.08), s=2.0)
D.bb(M['veneer'], (2.4, 2.2, 0), (2.5, 3.2, 0.76), s=2.0)
D.bb(M['laminate'], (0.96, 2.45, 0), (1.0, 3.2, 0.72))
# drawer pedestals (staff side faces +y)
for px in (-1.95, -0.25):
    D.bb(M['laminate'], (px - 0.22, 2.5, 0.02), (px + 0.22, 3.12, 0.71))
    for k, (za, zb) in enumerate([(0.03, 0.3), (0.31, 0.5), (0.51, 0.7)]):
        D.bb(M['laminate'], (px - 0.215, 3.12, za), (px + 0.215, 3.14, zb))
        D.bb(M['metal'], (px - 0.08, 3.14, zb - 0.06), (px + 0.08, 3.16, zb - 0.045), s=0.5)
# logo on front panel
D.quad(M['logo'], (-0.7, 2.197, 0.6), (1, 0, 0), up, 0.5, 0.5)
# acrylic sneeze guards on the transaction ledge
for gx in (-1.45, 0.25):
    D.bb(M['glass'], (gx - 0.45, 2.28, 1.24), (gx + 0.45, 2.29, 1.75))
    D.bb(M['metal'], (gx - 0.42, 2.25, 1.12), (gx - 0.36, 2.32, 1.24), s=0.5)
    D.bb(M['metal'], (gx + 0.36, 2.25, 1.12), (gx + 0.42, 2.32, 1.24), s=0.5)
D.finish()

step('reception counter')
def monitor(name, loc, rotz, parent):
    I = Item(name, loc, rotz, parent)
    I.bb(M['pblack'], (-0.11, -0.12, 0), (0.11, 0.06, 0.012))
    I.bb(M['pblack'], (-0.025, -0.06, 0.012), (0.025, -0.035, 0.32))
    I.bb(M['pblack'], (-0.29, -0.035, 0.2), (0.29, -0.01, 0.55))
    I.quad(M['scr_his'], (0, -0.0095, 0.378), (-1, 0, 0), up, 0.555, 0.312)
    return I.finish()

def keyboard(name, loc, rotz, parent):
    I = Item(name, loc, rotz, parent)
    I.bb(M['pblack'], (-0.225, -0.07, 0), (0.225, 0.07, 0.022))
    I.quad(M['keyboard'], (0, 0, 0.0225), (-1, 0, 0), (0, -1, 0), 0.44, 0.1375)
    I.sphere(M['pblack'], (-0.33, 0.02, 0.014), 0.035, seg=8, rings=4, scale=(0.9, 1.5, 0.55))  # mouse
    I.bb(M['rubber'], (-0.43, -0.1, 0), (-0.23, 0.12, 0.003))   # mouse pad
    return I.finish()

for i, x in enumerate((-1.45, 0.25)):
    monitor(f'Monitor_{i + 1}', (x, 2.62, 0.75), 0, G['Reception_Desk'])
    keyboard(f'Keyboard_Mouse_{i + 1}', (x + 0.03, 2.92, 0.75), 0, G['Reception_Desk'])

# desk accessories
A = Item('Desk_Accessories', parent=G['Reception_Desk'])
# phone
A.bb(M['pblack'], (-2.15, 2.6, 0.75), (-1.95, 2.82, 0.8))
A.bb(M['pblack'], (-2.16, 2.6, 0.8), (-2.1, 2.82, 0.83))
A.bb(M['plastic' if False else 'pwhite'], (-2.08, 2.68, 0.801), (-1.97, 2.8, 0.802))
# document trays
for k in range(3):
    A.bb(M['pblack'], (-1.0, 2.55, 0.75 + k * 0.07), (-0.72, 2.9, 0.755 + k * 0.07))
    A.bb(M['paper'], (-0.98, 2.57, 0.755 + k * 0.07), (-0.74, 2.88, 0.77 + k * 0.07))
    for sx in (-1.0, -0.725):
        A.bb(M['pblack'], (sx, 2.55, 0.75 + k * 0.07), (sx + 0.005, 2.9, 0.8 + k * 0.07))
# pen cup + pens
A.cyl(M['metal'], (0.75, 2.6, 0.75), 0.04, 0.1, seg=10, s=0.3)
for k, c in enumerate([M['blue'], M['red'], M['pblack']]):
    A.tube(c, (0.74 + k * 0.012, 2.6, 0.78), (0.73 + k * 0.025, 2.61 - k * 0.01, 0.92), 0.004, seg=4)
# card terminal + pen + papers on low counter
A.bb(M['pblack'], (1.75, 2.35, 0.8), (1.85, 2.53, 0.84))
A.bb(M['scr_kiosk'], (1.765, 2.44, 0.8401), (1.835, 2.51, 0.8402))
A.bb(M['paper'], (1.35, 2.3, 0.8), (1.56, 2.6, 0.803))
A.bb(M['paper'], (2.0, 2.9, 0.8), (2.21, 3.15, 0.806))
# succulent
A.cyl(M['ceramic'], (2.25, 2.4, 0.8), 0.05, 0.08, seg=10, r2=0.06, s=0.3)
A.sphere(M['green'], (2.25, 2.4, 0.9), 0.05, seg=8, rings=5, scale=(1, 1, 0.7))
for k in range(5):
    a = k * 72
    A.leaf(M['leaf2'], (2.25, 2.4, 0.88), a, 55, 0.12, 0.03, bend=0.1)
# laser printer on credenza
A.bb(M['pwhite'], (1.6, 4.5, 0.92), (2.05, 4.9, 1.17))
A.bb(M['pblack'], (1.65, 4.48, 1.17), (2.0, 4.88, 1.2))
A.bb(M['paper'], (1.68, 4.42, 1.05), (1.97, 4.5, 1.06))
A.finish()

# credenza with binders
C = Item('Back_Credenza', parent=G['Reception_Desk'])
C.bb(M['laminate'], (-2.9, 4.5, 0.08), (2.9, 4.94, 0.88))
C.bb(M['pblack'], (-2.85, 4.55, 0), (2.85, 4.94, 0.08))
C.bb(M['quartz'], (-2.95, 4.46, 0.88), (2.95, 4.94, 0.92))
for k in range(6):
    xa = -2.9 + k * (5.8 / 6)
    C.bb(M['veneer'], (xa + 0.005, 4.48, 0.1), (xa + 5.8 / 6 - 0.005, 4.5, 0.86), s=2.0, uvrot=True)
    hx = xa + 5.8 / 6 - 0.06 if k % 2 == 0 else xa + 0.06
    C.bb(M['metal'], (hx - 0.008, 4.465, 0.55), (hx + 0.008, 4.48, 0.8), s=0.5)
bx = -2.6
cols = [M['b_teal'], M['b_navy'], M['b_teal'], M['b_orange'], M['pwhite'], M['b_navy'], M['b_teal'], M['b_teal'], M['b_orange'], M['b_navy'], M['pwhite'], M['b_teal']]
for k, c in enumerate(cols):
    w_ = 0.06 + 0.02 * (k % 3)
    C.bb(c, (bx, 4.6, 0.92), (bx + w_, 4.88, 1.22))
    C.bb(M['paper'], (bx + 0.01, 4.598, 1.0), (bx + w_ - 0.01, 4.6, 1.12))
    bx += w_ + 0.005
C.bb(M['metal'], (bx + 0.01, 4.6, 0.92), (bx + 0.02, 4.88, 1.12), s=0.5)
C.finish()

def office_chair(name, loc, rotz, parent):
    I = Item(name, loc, rotz, parent)
    for k in range(5):
        a = math.radians(k * 72 + 18)
        d = Vector((math.cos(a), math.sin(a), 0))
        I.tube(M['pblack'], Vector((0, 0, 0.09)), d * 0.3 + Vector((0, 0, 0.075)), 0.022, seg=6)
        I.sphere(M['pblack'], d * 0.3 + Vector((0, 0, 0.03)), 0.03, seg=6, rings=4)
    I.cyl(M['pblack'], (0, 0, 0.07), 0.045, 0.22, seg=10)
    I.cyl(M['metal'], (0, 0, 0.29), 0.025, 0.14, seg=8, s=0.3)
    I.bb(M['pblack'], (-0.15, -0.15, 0.42), (0.15, 0.15, 0.46))
    I.bb(M['leather'], (-0.25, -0.25, 0.46), (0.25, 0.24, 0.54), s=0.5)
    I.bb(M['pblack'], (-0.04, 0.2, 0.44), (0.04, 0.25, 0.68))
    I.box(M['leather'], (0, 0.28, 0.86), (0.46, 0.07, 0.48), rot=(-10, 0, 0), s=0.5)
    for sx in (-0.27, 0.27):
        I.bb(M['pblack'], (sx - 0.015, -0.03, 0.46), (sx + 0.015, 0.07, 0.68))
        I.bb(M['pblack'], (sx - 0.035, -0.12, 0.68), (sx + 0.035, 0.12, 0.71))
    return I.finish()

oc = office_chair('Office_Chair_1', (-1.4, 3.6, 0), 12, G['Reception_Desk'])
dup(oc, 'Office_Chair_2', (0.35, 3.65, 0), -8, G['Reception_Desk'])

step('desk equipment + office chairs')
# bulkhead (dropped ceiling feature) over the desk
B = Item('Ceiling_Bulkhead', parent=G['Ceiling_Fixtures'])
B.bb(M['laminate'], (-3.0, 1.7, 2.8), (3.0, 3.7, HT), s=2.0)
B.quad(M['bulk_sign'], (0, 1.699, 3.0), (1, 0, 0), up, 3.2, 0.4)
B.bb(M['led_teal'], (-3.0, 1.68, 2.79), (3.0, 1.7, 2.805))
for x in (-2.25, -0.75, 0.75, 2.25):
    for y in (2.2, 3.2):
        B.cyl(M['pwhite'], (x, y, 2.79), 0.075, 0.012, seg=12)
        B.disc(M['downlight'], (x, y, 2.789), (1, 0, 0), (0, -1, 0), 0.055, seg=12)
B.finish()

# feature wall sign + neon
S = Item('Feature_Sign_Letters', parent=G['Signage_Decor'])
S.quad(M['letters'], (0, Y1 - 0.065, 1.62), (1, 0, 0), up, 2.4, 0.6)
S.finish()
N = Item('Neon_Cross', parent=G['Signage_Decor'])
a_, b_ = 0.1, 0.3
cz, cy = 2.42, Y1 - 0.09
pts = [(a_, b_), (-a_, b_), (-a_, a_), (-b_, a_), (-b_, -a_), (-a_, -a_), (-a_, -b_), (a_, -b_), (a_, -a_), (b_, -a_), (b_, a_), (a_, a_)]
P3 = [Vector((p[0], cy, cz + p[1])) for p in pts]
for i in range(len(P3)):
    N.tube(M['neon'], P3[i], P3[(i + 1) % len(P3)], 0.012, seg=6)
    N.sphere(M['neon'], P3[i], 0.012, seg=6, rings=4)
ring = [Vector((0.43 * math.cos(2 * math.pi * k / 28), cy, cz + 0.43 * math.sin(2 * math.pi * k / 28))) for k in range(28)]
for i in range(28):
    N.tube(M['neon'], ring[i], ring[(i + 1) % 28], 0.01, seg=6)
for p in (P3[0], P3[3], P3[6], P3[9]):
    N.tube(M['metal'], p, p + Vector((0, 0.03, 0)), 0.006, seg=4)
N.finish()



# ---- executed inside build_room.py namespace ----
# =============================================================== WAITING AREA
def beam_seat(name, parent):
    I = Item(name, (0, 0, 0), 0, parent)
    I.bb(M['metal'], (-0.95, -0.03, 0.33), (0.95, 0.03, 0.39), s=0.5)
    for lx in (-0.75, 0.75):
        I.bb(M['metal'], (lx - 0.025, -0.025, 0.02), (lx + 0.025, 0.025, 0.33), s=0.5)
        I.bb(M['metal'], (lx - 0.03, -0.28, 0), (lx + 0.03, 0.28, 0.03), s=0.5)
        I.bb(M['rubber'], (lx - 0.03, -0.29, 0), (lx + 0.03, -0.27, 0.01))
        I.bb(M['rubber'], (lx - 0.03, 0.27, 0), (lx + 0.03, 0.29, 0.01))
    for sx in (-0.6, 0.0, 0.6):
        I.bb(M['pblack'], (sx - 0.25, -0.2, 0.39), (sx + 0.25, 0.25, 0.42))
        I.bb(M['fabric'], (sx - 0.26, -0.21, 0.42), (sx + 0.26, 0.27, 0.49), s=0.25)
        I.box(M['fabric'], (sx, -0.26, 0.76), (0.52, 0.07, 0.46), rot=(10, 0, 0), s=0.25)
        I.box(M['pblack'], (sx, -0.3, 0.76), (0.5, 0.02, 0.44), rot=(10, 0, 0))
        I.bb(M['metal'], (sx - 0.02, -0.25, 0.36), (sx + 0.02, -0.21, 0.55), s=0.5)
    for ax in (-0.9, -0.3, 0.3, 0.9):
        I.bb(M['metal'], (ax - 0.015, 0.1, 0.42), (ax + 0.015, 0.13, 0.64), s=0.5)
        I.bb(M['pblack'], (ax - 0.028, -0.17, 0.64), (ax + 0.028, 0.16, 0.67))
    return I.finish()

ws = beam_seat('Waiting_Bench_3Seat_01', G['Waiting_Area'])
ws.matrix_world = Matrix.Translation((-4.25, -0.4, 0))
k = 2
for (x, y) in [(-2.3, -0.4), (-4.25, -2.0), (-2.3, -2.0), (2.3, -0.4), (4.25, -0.4), (2.3, -2.0), (4.25, -2.0)]:
    dup(ws, f'Waiting_Bench_3Seat_{k:02d}', (x, y, 0), 0, G['Waiting_Area']); k += 1

# side tables with magazines
def side_table(name, loc, parent):
    I = Item(name, loc, 0, parent)
    I.cyl(M['metal'], (0, 0, 0), 0.2, 0.015, seg=16, s=0.5)
    I.cyl(M['metal'], (0, 0, 0.015), 0.025, 0.47, seg=8, s=0.5)
    I.cyl(M['veneer'], (0, 0, 0.485), 0.3, 0.03, seg=20, s=1.0)
    for j, (mm, dx, dy, rz) in enumerate([(M['mag1'], -0.06, 0.02, 15), (M['mag2'], 0.07, -0.04, -20), (M['mag3'], 0.0, 0.08, 40)]):
        z = 0.515 + j * 0.006
        I.box(M['paper'], (dx, dy, z + 0.0025), (0.18, 0.24, 0.005), rot=(0, 0, rz))
        r = Matrix.Rotation(math.radians(rz), 3, 'Z')
        I.quad(mm, Vector((dx, dy, z + 0.0052)), r @ Vector((1, 0, 0)), r @ Vector((0, 1, 0)), 0.18, 0.24)
    return I.finish()
side_table('Side_Table_Magazines_L', (-5.55, -1.2, 0), G['Waiting_Area'])
side_table('Side_Table_Magazines_R', (5.55, -1.2, 0), G['Waiting_Area'])

step('waiting area seating')
# =============================================================== PLANTS
def ficus(name, loc, height, parent, seed):
    rnd = random.Random(seed)
    I = Item(name, loc, rnd.uniform(0, 360), parent)
    I.cyl(M['ceramic'], (0, 0, 0), 0.2, 0.5, seg=14, r2=0.25, s=0.6)
    I.cyl(M['ceramic'], (0, 0, 0.5), 0.26, 0.03, seg=14, s=0.6)
    I.cyl(M['soil'], (0, 0, 0.49), 0.235, 0.045, seg=14, s=0.4)
    top = height
    I.tube(M['trunk'], (0, 0, 0.5), (0.03, -0.02, top * 0.75), 0.022, seg=6)
    branches = []
    for b in range(5):
        a = math.radians(b * 72 + rnd.uniform(-20, 20))
        z0 = 0.85 + b * (top * 0.75 - 0.85) / 5
        p0 = Vector((0.03 * (z0 - 0.5) / (top * 0.75 - 0.5), -0.02 * (z0 - 0.5) / (top * 0.75 - 0.5), z0))
        p1 = p0 + Vector((math.cos(a) * 0.25, math.sin(a) * 0.25, rnd.uniform(0.25, 0.45)))
        I.tube(M['trunk'], p0, p1, 0.011, seg=5)
        branches.append((p0, p1, math.degrees(a)))
    branches.append((Vector((0.03, -0.02, top * 0.75)), Vector((0.03, -0.02, top)), rnd.uniform(0, 360)))
    for (p0, p1, ang) in branches:
        for j in range(8):
            t = 0.35 + 0.65 * j / 7
            base = p0.lerp(p1, t)
            yaw = ang + rnd.uniform(-110, 110)
            pitch = rnd.uniform(-5, 45)
            L = rnd.uniform(0.2, 0.28)
            I.leaf(M['leaf'], base, yaw, pitch, L, L * 0.75, roll=rnd.uniform(-25, 25), bend=rnd.uniform(0.1, 0.3))
    return I.finish()

def dracaena(name, loc, parent, seed):
    rnd = random.Random(seed)
    I = Item(name, loc, rnd.uniform(0, 360), parent)
    I.cyl(M['ceramic'], (0, 0, 0), 0.22, 0.55, seg=14, r2=0.22, s=0.6)
    I.cyl(M['soil'], (0, 0, 0.53), 0.205, 0.03, seg=14, s=0.4)
    for c, (h, dx, dy) in enumerate([(1.05, 0.05, 0.03), (1.35, -0.05, 0.02), (1.65, 0.0, -0.06)]):
        p0 = Vector((dx, dy, 0.55)); p1 = Vector((dx * 2.5, dy * 2.5, h))
        I.tube(M['trunk'], p0, p1, 0.02, seg=6)
        for j in range(18):
            yaw = j * (360 / 18) + rnd.uniform(-12, 12)
            pitch = rnd.uniform(-15, 70)
            I.leaf(M['leaf2'], p1 + Vector((0, 0, rnd.uniform(-0.08, 0.04))), yaw, pitch, rnd.uniform(0.38, 0.55), 0.07,
                   roll=rnd.uniform(-20, 20), bend=rnd.uniform(0.15, 0.4))
    return I.finish()

ficus('Plant_Ficus_BackLeft', (-5.4, 4.4, 0), 1.9, G['Plants'], 1)
ficus('Plant_Ficus_Entrance', (-3.0, -4.5, 0), 1.6, G['Plants'], 2)
dracaena('Plant_Dracaena_BackRight', (5.4, 4.4, 0), G['Plants'], 3)
dracaena('Plant_Dracaena_FrontLeft', (-5.45, -4.45, 0), G['Plants'], 4)

step('plants')
# =============================================================== WALL DECOR & SIGNAGE
def framed(name, mt_, c, right, w, h, depth=0.03, frame=0.025, parent=None):
    c = Vector(c); R = Vector(right).normalized(); U = Vector((0, 0, 1)); Nn = R.cross(U)
    I = Item(name, (0, 0, 0), 0, parent)
    back = c - Nn * (depth / 2)
    ax = max(range(3), key=lambda i: abs(Nn[i]))
    size = [0, 0, 0]
    size[ax] = depth
    size[0 if ax == 1 else 1] = w + 2 * frame
    size[2] = h + 2 * frame
    I.box(M['pblack'], back, size, s=0.5)
    I.quad(mt_, c + Nn * 0.0005, R, U, w, h)
    return I.finish()

# right wall (facing -x)
framed('Poster_Handwash', M['poster1'], (X1 - 0.03, -3.9, 1.5), (0, -1, 0), 0.6, 0.85, parent=G['Signage_Decor'])
framed('Poster_Checkup', M['poster2'], (X1 - 0.03, 0.25, 1.5), (0, -1, 0), 0.6, 0.85, parent=G['Signage_Decor'])
framed('Sign_ExamRooms', M['dir1'], (X1 - 0.02, 1.8, 2.5), (0, -1, 0), 1.2, 0.3, depth=0.02, frame=0.0, parent=G['Signage_Decor'])
framed('Sign_Restroom_Pharmacy', M['dir2'], (X1 - 0.02, 3.9, 2.35), (0, -1, 0), 1.2, 0.3, depth=0.02, frame=0.0, parent=G['Signage_Decor'])
# back wall (facing -y)
framed('Art_Canvas', M['art'], (-4.6, Y1 - 0.03, 1.7), (1, 0, 0), 1.8, 0.9, depth=0.04, frame=0.0, parent=G['Signage_Decor'])

TV = Item('TV_QueueDisplay', parent=G['Signage_Decor'])
TV.bb(M['pblack'], (X1 - 0.07, -1.73, 1.73), (X1 - 0.01, -0.47, 2.45))
TV.quad(M['scr_tv'], (X1 - 0.0705, -1.1, 2.09), (0, -1, 0), up, 1.2, 0.675)
TV.bb(M['metal'], (X1 - 0.01, -1.3, 1.9), (X1, -0.9, 2.3), s=0.5)
TV.finish()

CL = Item('Wall_Clock', parent=G['Signage_Decor'])
CL.cyl(M['pblack'], (4.6, Y1, 2.4), 0.19, 0.045, seg=24, rot=(90, 0, 0), s=0.5)
CL.disc(M['clock'], (4.6, Y1 - 0.046, 2.4), (1, 0, 0), up, 0.17, seg=24)
CL.finish()

# =============================================================== KIOSK, WATER, SANITIZER, BIN
K = Item('Queue_Kiosk', (-3.3, -3.55, 0), 90, G['Entrance'])
K.bb(M['pwhite'], (-0.22, -0.18, 0.06), (0.22, 0.2, 1.05))
K.bb(M['pblack'], (-0.24, -0.2, 0), (0.24, 0.22, 0.06))
K.box(M['pwhite'], (0, -0.06, 1.38), (0.46, 0.12, 0.72), rot=(-20, 0, 0))
th = math.radians(20)
upv = Vector((0, math.sin(th), math.cos(th)))
K.quad(M['scr_kiosk'], Vector((0, -0.06, 1.38)) + Vector((0, -math.cos(th), math.sin(th))) * 0.0605, (1, 0, 0), upv, 0.36, 0.64)
K.bb(M['pblack'], (-0.08, -0.185, 0.9), (0.08, -0.17, 0.93))
K.bb(M['paper'], (-0.035, -0.19, 0.885), (0.035, -0.17, 0.91))
K.bb(M['led_teal'], (-0.2, -0.183, 1.0), (0.2, -0.18, 1.01))
K.finish()

WD = Item('Water_Dispenser', (5.65, -2.9, 0), -90, G['Waiting_Area'])
WD.bb(M['pwhite'], (-0.16, -0.16, 0.04), (0.16, 0.16, 1.02))
WD.bb(M['pblack'], (-0.17, -0.17, 0), (0.17, 0.17, 0.04))
WD.bb(M['pblack'], (-0.13, -0.165, 0.62), (0.13, -0.15, 0.85))
WD.bb(M['red'], (-0.07, -0.19, 0.76), (-0.03, -0.155, 0.8))
WD.bb(M['blue'], (0.03, -0.19, 0.76), (0.07, -0.155, 0.8))
WD.bb(M['metal'], (-0.12, -0.22, 0.6), (0.12, -0.15, 0.62), s=0.3)
WD.cyl(M['bottle'], (0, 0, 1.02), 0.13, 0.36, seg=14, s=0.5)
WD.cyl(M['bottle'], (0, 0, 1.38), 0.13, 0.05, seg=14, r2=0.04, s=0.5)
WD.cyl(M['blue'], (0, 0, 1.43), 0.035, 0.03, seg=10)
WD.cyl(M['pwhite'], (0.19, 0, 0.55), 0.035, 0.3, seg=10)
WD.finish()

SN = Item('Hand_Sanitizer_Stand', (2.8, -4.6, 0), 0, G['Entrance'])
SN.cyl(M['metal'], (0, 0, 0), 0.16, 0.02, seg=14, s=0.5)
SN.cyl(M['metal'], (0, 0, 0.02), 0.02, 1.05, seg=8, s=0.5)
SN.bb(M['pwhite'], (-0.08, -0.03, 0.95), (0.08, 0.08, 1.2))
SN.bb(M['b_teal'], (-0.06, 0.08, 1.05), (0.06, 0.085, 1.15))
SN.bb(M['pblack'], (-0.03, 0.04, 0.93), (0.03, 0.08, 0.95))
SN.finish()

for nm, loc in [('Trash_Bin_1', (-1.1, -4.6, 0)), ('Trash_Bin_2', (2.7, 3.9, 0))]:
    TB = Item(nm, loc, 0, G['Waiting_Area'])
    TB.cyl(M['metal'], (0, 0, 0), 0.14, 0.42, seg=14, r2=0.15, s=0.5)
    TB.cyl(M['pblack'], (0, 0, 0.42), 0.155, 0.04, seg=14)
    TB.finish()

step('signage, TV, kiosk, decor')
# =============================================================== CEILING FIXTURES
LP = Item('Ceiling_LightPanels', parent=G['Ceiling_Fixtures'])
panel_pos = []
for x in (-4.5, -2.1, 2.1, 4.5):
    for y in (-3.9, -1.5, 0.9):
        panel_pos.append((x, y, 0.6))
for y in (-3.9, -1.5, 0.9):
    panel_pos.append((0.0, y, 1.2))
for x in (-4.5, 4.5):
    panel_pos.append((x, 3.3, 0.6))
panel_pos += [(-2.1, 4.5, 0.6), (2.1, 4.5, 0.6), (0.0, 4.5, 1.2)]
for (x, y, w) in panel_pos:
    LP.bb(M['pwhite'], (x - w / 2 + 0.01, y - 0.29, HT - 0.025), (x + w / 2 - 0.01, y + 0.29, HT))
    LP.quad(M['panel'], (x, y, HT - 0.0255), (1, 0, 0), (0, -1, 0), w - 0.06, 0.52)
LP.finish(recenter=False)

AC = Item('Ceiling_AirDiffusers', parent=G['Ceiling_Fixtures'])
for (x, y) in [(-3.3, -2.7), (3.3, -2.7), (-3.3, 4.5), (3.3, 0.3)]:
    AC.bb(M['pwhite'], (x - 0.29, y - 0.29, HT - 0.02), (x + 0.29, y + 0.29, HT))
    for r in (0.22, 0.15, 0.08):
        AC.bb(M['pblack'], (x - r, y - r, HT - 0.022), (x + r, y + r, HT - 0.021))
        AC.bb(M['pwhite'], (x - r + 0.02, y - r + 0.02, HT - 0.024), (x + r - 0.02, y + r - 0.02, HT - 0.022))
for (x, y) in [(-0.9, -3.0), (0.9, 0.0), (-3.9, 2.7)]:
    AC.cyl(M['pwhite'], (x, y, HT - 0.04), 0.06, 0.04, seg=12)
    AC.cyl(M['red'], (x, y, HT - 0.042), 0.008, 0.002, seg=6)
AC.finish(recenter=False)



# ---- executed inside build_room.py namespace ----
# =============================================================== RENDER-ONLY LIGHTS & CAMERAS (not exported)
lc = bpy.data.collections.new('Render_Lights_Cameras'); scene.collection.children.link(lc)
def area(name, loc, size, power, color=(1, 0.97, 0.92), rot=(0, 0, 0), shape='RECTANGLE', size_y=None):
    ld = bpy.data.lights.new(name, 'AREA'); ld.energy = power; ld.color = color; ld.shape = shape
    ld.size = size; ld.size_y = size_y if size_y else size
    o = bpy.data.objects.new(name, ld); o.location = loc; o.rotation_euler = [math.radians(a) for a in rot]
    lc.objects.link(o); return o
for i, (x, y, w) in enumerate(panel_pos):
    area(f'L_Panel_{i:02d}', (x, y, HT - 0.04), w - 0.06, 70 * w / 0.6, size_y=0.52)
for x in (-2.25, -0.75, 0.75, 2.25):
    for y in (2.2, 3.2):
        sd = bpy.data.lights.new('L_Down', 'SPOT'); sd.energy = 60; sd.color = (1, 0.88, 0.72)
        sd.spot_size = math.radians(70); sd.spot_blend = 0.6; sd.shadow_soft_size = 0.05
        o = bpy.data.objects.new(f'L_Down_{x}_{y}', sd); o.location = (x, y, 2.78); lc.objects.link(o)
area('L_WindowPortal', (X0 + 0.02, (wy0 + wy1) / 2, (wz0 + wz1) / 2), wy1 - wy0, 500, color=(0.85, 0.92, 1.0), rot=(0, -90, 0), size_y=wz1 - wz0)
area('L_EntrancePortal', (0, Y0 + 0.05, 1.4), 4.6, 400, color=(0.88, 0.93, 1.0), rot=(-90, 0, 0), size_y=2.7)
area('L_SlatWallWash', (0, Y1 - 0.6, 3.1), 5.5, 120, color=(1, 0.85, 0.65), rot=(-35, 0, 0), size_y=0.2)

world = bpy.data.worlds.new('World'); scene.world = world; world.use_nodes = True
bg = world.node_tree.nodes['Background']; bg.inputs['Color'].default_value = (0.75, 0.82, 0.9, 1); bg.inputs['Strength'].default_value = 0.35

def camera(name, loc, target, lens=18):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.sensor_width = 36
    o = bpy.data.objects.new(name, cd); o.location = loc
    d = Vector(target) - Vector(loc); o.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler()
    lc.objects.link(o); return o
cam1 = camera('Cam_Entrance', (5.4, -4.7, 1.62), (-0.9, 3.4, 1.1), 17)
camera('Cam_BehindDesk', (-3.6, 4.75, 1.75), (2.2, -3.2, 0.95), 16)
camera('Cam_DeskCloseup', (2.2, 0.6, 1.5), (-0.4, 3.2, 1.0), 24)
camera('Cam_Overview', (5.6, -4.7, 2.95), (-1.5, 2.0, 0.2), 14)
scene.camera = cam1


step('ceiling fixtures + lights + cameras')
# ---- save .blend + export FBX (Unity friendly: -Z forward, Y up, scale 1)
os.makedirs(OUT, exist_ok=True)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "MedicalReception.blend"))
bpy.ops.export_scene.fbx(
    filepath=os.path.join(OUT, "MedicalReception.fbx"), use_selection=False, object_types={'EMPTY', 'MESH'},
    use_mesh_modifiers=True, mesh_smooth_type='FACE', use_tspace=True, apply_unit_scale=True,
    apply_scale_options='FBX_SCALE_ALL', axis_forward='-Z', axis_up='Y', bake_space_transform=False,
    path_mode='COPY', embed_textures=True, add_leaf_bones=False)
tris = 0
deps = bpy.context.evaluated_depsgraph_get()
for o in scene.objects:
    if o.type == 'MESH':
        me = o.evaluated_get(deps).data; me.calc_loop_triangles(); tris += len(me.loop_triangles)
step('DONE  - %d triangles, saved MedicalReception.blend + MedicalReception.fbx' % tris)
