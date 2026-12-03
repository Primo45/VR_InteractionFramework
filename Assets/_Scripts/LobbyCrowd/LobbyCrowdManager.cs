// Shared state for the lobby crowd in Scene_00: navmesh, seats, the water dispenser,
// the queue-ticket kiosk, the trash bin and places to wander to.
// Every point's forward axis is the direction the NPC should face when it is there.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(-50)]
public class LobbyCrowdManager : MonoBehaviour
{
    public class Station
    {
        public Transform stand;
        public LobbyNpc user;
        public readonly List<LobbyNpc> waiting = new List<LobbyNpc>();
    }

    public NavMeshData navMesh;

    [Header("Seats: position = hip target, forward = facing direction")]
    public List<Transform> seats = new List<Transform>();
    [Tooltip("How far in front of the seat the NPC stands before sitting down")]
    public float seatApproach = 0.5f;

    [Header("Stations: forward = facing the machine")]
    public Transform waterStand;
    public Transform kioskStand;
    public Transform trashStand;
    public List<Transform> wanderPoints = new List<Transform>();

    [Header("Behaviour weights")]
    public float weightWater = 0.2f;
    public float weightTicket = 0.15f;
    public float weightSit = 0.45f;
    public float weightWander = 0.2f;

    [Header("Keep the walkers out of the player's menu / title sign")]
    [Tooltip("At start, the floor between the player and each menu canvas in front of them is cut out of the navmesh, so nobody walks through the sign")]
    public bool keepClearOfMenu = true;
    public float keepClearPadding = 0.7f;
    [System.NonSerialized] public readonly List<NavMeshObstacle> keepOut = new List<NavMeshObstacle>();

    readonly Dictionary<Transform, LobbyNpc> seatOwner = new Dictionary<Transform, LobbyNpc>();
    public Station water, kiosk;
    NavMeshDataInstance navInstance;

    void Awake()
    {
        if (navMesh != null) navInstance = NavMesh.AddNavMeshData(navMesh);
        water = new Station { stand = waterStand };
        kiosk = new Station { stand = kioskStand };
    }

    void Start()
    {
        if (keepClearOfMenu) BuildKeepOut();
    }

    /// Cuts the floor out of the navmesh around every menu canvas (world-space canvas with buttons) up to 4 m in
    /// front of the player's start position: one box along the sign itself and one corridor between the player and
    /// the sign. Seats, their approach points and the stations always stay reachable (the boxes shrink around them).
    void BuildKeepOut()
    {
        var cam = Camera.main;
        if (cam == null) return;
        Vector3 eye = cam.transform.position;
        Vector3 fwd = cam.transform.forward; fwd.y = 0;
        if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
        fwd.Normalize();
        float floorY = eye.y - 1.6f;
        if (NavMesh.SamplePosition(new Vector3(eye.x, eye.y - 1.7f, eye.z), out var fh, 2.5f, NavMesh.AllAreas)) floorY = fh.position.y;

        var keepFree = new List<Vector3>();
        foreach (var st in seats) if (st != null) { keepFree.Add(st.position); keepFree.Add(st.position + st.forward * seatApproach); }
        foreach (var st in new[] { waterStand, kioskStand, trashStand }) if (st != null) keepFree.Add(st.position);

        var corners = new Vector3[4];
        foreach (var c in FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (!c.isRootCanvas || c.renderMode != RenderMode.WorldSpace) continue;
            if (c.GetComponentInChildren<UnityEngine.UI.Button>(true) == null) continue;
            if (c.GetComponentInParent<LobbyNpc>() != null) continue;
            Vector3 d = c.transform.position - eye; d.y = 0;
            if (d.magnitude > 4f || d.magnitude < 0.2f || Vector3.Dot(d.normalized, fwd) < 0.3f) continue;
            var rot = Quaternion.LookRotation(d.normalized);
            var inv = Quaternion.Inverse(rot);
            // the visible part of the sign (its graphics), in a frame looking from the player to the sign
            Vector3 smn = Vector3.one * 1e9f, smx = -Vector3.one * 1e9f;
            void Add(Vector3 p) { var l = inv * (p - eye); smn = Vector3.Min(smn, l); smx = Vector3.Max(smx, l); }
            bool any = false;
            foreach (var g in c.GetComponentsInChildren<UnityEngine.UI.Graphic>(false))
            {
                if (g.color.a < 0.05f) continue;
                g.rectTransform.GetWorldCorners(corners);
                foreach (var k in corners) Add(k);
                any = true;
            }
            if (!any) { ((RectTransform)c.transform).GetWorldCorners(corners); foreach (var k in corners) Add(k); }
            float pad = keepClearPadding;
            // 1) along the sign
            MakeBox("CrowdKeepOut_Sign_" + c.name, eye, rot, floorY,
                    new Vector2(smn.x - pad, smn.z - pad), new Vector2(smx.x + pad, smx.z + pad), keepFree, inv);
            // 2) corridor from the player to the sign (as wide as the sign, at most 3.2 m)
            float half = Mathf.Min(1.6f, Mathf.Max(Mathf.Abs(smn.x), Mathf.Abs(smx.x)) + pad);
            MakeBox("CrowdKeepOut_View_" + c.name, eye, rot, floorY,
                    new Vector2(-half, -pad), new Vector2(half, smn.z - pad + 0.05f), keepFree, inv);
        }
    }

    void MakeBox(string name, Vector3 eye, Quaternion rot, float floorY, Vector2 mn, Vector2 mx, List<Vector3> keepFree, Quaternion inv)
    {
        const float clear = 0.35f;
        // shrink the box around every point that must stay reachable (the cut that loses the least area)
        for (int iter = 0; iter < 64; iter++)
        {
            bool changed = false;
            foreach (var kp in keepFree)
            {
                var l3 = inv * (kp - eye); var l = new Vector2(l3.x, l3.z);
                if (l.x <= mn.x - clear || l.x >= mx.x + clear || l.y <= mn.y - clear || l.y >= mx.y + clear) continue;
                float w = mx.x - mn.x, h = mx.y - mn.y;
                float aR = (l.x - clear - mn.x) * h, aL = (mx.x - (l.x + clear)) * h;
                float aF = (l.y - clear - mn.y) * w, aB = (mx.y - (l.y + clear)) * w;
                float best = Mathf.Max(Mathf.Max(aR, aL), Mathf.Max(aF, aB));
                if (best <= 0f) return;                      // nothing left
                if (best == aR) mx.x = l.x - clear; else if (best == aL) mn.x = l.x + clear;
                else if (best == aF) mx.y = l.y - clear; else mn.y = l.y + clear;
                changed = true;
            }
            if (!changed) break;
        }
        if (mx.x - mn.x < 0.3f || mx.y - mn.y < 0.3f) return;
        var go = new GameObject(name);
        go.transform.SetParent(transform, true);
        var mid = (mn + mx) / 2f;
        var centre = eye + rot * new Vector3(mid.x, 0, mid.y);
        go.transform.SetPositionAndRotation(new Vector3(centre.x, floorY + 1.2f, centre.z), rot);
        var ob = go.AddComponent<NavMeshObstacle>();
        ob.shape = NavMeshObstacleShape.Box;
        ob.center = Vector3.zero;
        ob.size = new Vector3(mx.x - mn.x, 2.4f, mx.y - mn.y);
        ob.carving = true;
        ob.carveOnlyStationary = true;
        keepOut.Add(ob);
    }

    /// True when a point is inside one of the keep-out boxes (used by the play test).
    public bool InKeepOut(Vector3 p)
    {
        foreach (var o in keepOut)
        {
            if (o == null) continue;
            var l = o.transform.InverseTransformPoint(p);
            if (Mathf.Abs(l.x) < o.size.x / 2f && Mathf.Abs(l.z) < o.size.z / 2f) return true;
        }
        return false;
    }

    void OnDestroy()
    {
        if (navInstance.valid) navInstance.Remove();
    }

    public Transform ReserveRandomSeat(LobbyNpc npc)
    {
        var free = new List<Transform>();
        foreach (var s in seats)
            if (s != null && !seatOwner.ContainsKey(s)) free.Add(s);
        if (free.Count == 0) return null;
        var seat = free[Random.Range(0, free.Count)];
        seatOwner[seat] = npc;
        return seat;
    }

    public void ReleaseSeat(Transform seat, LobbyNpc npc)
    {
        if (seat != null && seatOwner.TryGetValue(seat, out var o) && o == npc) seatOwner.Remove(seat);
    }

    public Vector3 SeatApproachPoint(Transform seat)
    {
        var p = seat.position + seat.forward * seatApproach;
        if (NavMesh.SamplePosition(p, out var hit, 1.0f, NavMesh.AllAreas)) return hit.position;
        return p;
    }

    public Transform RandomWanderPoint()
    {
        if (wanderPoints.Count == 0) return null;
        return wanderPoints[Random.Range(0, wanderPoints.Count)];
    }

    /// Spot to wait in while somebody else is using a station.
    public Vector3 QueuePoint(Station st, LobbyNpc npc)
    {
        int i = st.waiting.IndexOf(npc);
        if (i < 0) i = st.waiting.Count;
        var back = -st.stand.forward;
        var side = st.stand.right * ((i % 2 == 0) ? 0.25f : -0.25f);
        var p = st.stand.position + back * (0.9f + 0.6f * i) + side;
        if (NavMesh.SamplePosition(p, out var hit, 1.5f, NavMesh.AllAreas)) return hit.position;
        return p;
    }
}
