using System.Collections.Generic;
using UnityEngine;
using JarColor = PingPongJarTrigger.JarColor;

/// <summary>
/// Low-poly seated patient built from a PatientRecord: size from age, girth from BMI, clothes/hair from sex & age,
/// facial expression and posture from the case severity (pain / worry / fatigue, cane after stroke).
/// Idle life: breathing, blinking, looking at the player, small gestures.
/// The root sits on the floor under the chair seat and faces +Z (toward the player).
/// </summary>
public class PatientAvatar : MonoBehaviour
{
    public Material baseMaterial;           // any Standard material; tinted copies are made from it
    public float seatHeight = 0.46f;        // top of the chair seat above the root (m)
    public Transform lookTarget;            // player eyes (auto: CenterEyeAnchor / Camera.main)

    enum Mood { Happy, Calm, Concerned, Worried, Pain, Tired }
    enum Gesture { Lap, Temple, Forehead, Chest, Cane }

    // build state
    float s = 1f, girth = 1f, headR = 0.105f, lean;
    Mood mood; Gesture rightHand = Gesture.Lap, leftHand = Gesture.Lap;
    bool limpLeft, limpRight, female, child, elder;
    Color skin, shirt, pants, hairC, shoes;
    Transform rig, head, eyeL, eyeR;
    readonly Dictionary<string, Transform> parts = new Dictionary<string, Transform>();
    readonly List<Material> mats = new List<Material>();
    static Mesh mCapsule, mSphere, mCube, mCylinder;
    float blinkAt, blinkT, seed;

    // ---------------------------------------------------------------- build
    public void Build(PatientRecordDatabase.PatientRecord p)
    {
        Clear();
        if (p == null) return;
        EnsureMeshes();
        seed = Mathf.Abs(p.Code.GetHashCode() % 997) / 997f;
        int age = CaseResultData.Age(p);
        female = CaseResultData.IsFemale(p);
        child = age < 15;
        elder = age >= 60;
        float bmi = CaseResultData.Bmi(p);
        s = child ? Mathf.Lerp(0.70f, 0.80f, Mathf.InverseLerp(9, 13, age)) : female ? 0.94f : 1f;
        girth = Mathf.Clamp(0.92f + (bmi - (child ? 18f : 22f)) * 0.035f, 0.85f, 1.38f);
        headR = (child ? 0.100f : 0.105f) * (child ? 1f : s);

        // look
        var rnd = new System.Random(p.Code.GetHashCode());
        Color[] skins = { new Color(0.93f, 0.78f, 0.64f), new Color(0.87f, 0.70f, 0.55f), new Color(0.80f, 0.62f, 0.47f), new Color(0.90f, 0.74f, 0.60f) };
        skin = skins[rnd.Next(skins.Length)];
        hairC = elder ? new Color(0.72f, 0.72f, 0.72f) : new Color(0.08f, 0.07f, 0.07f);
        shoes = new Color(0.12f, 0.12f, 0.13f);
        if (child) { shirt = new Color(0.96f, 0.96f, 0.97f); pants = new Color(0.12f, 0.17f, 0.36f); }
        else
        {
            Color[] tops = female
                ? new[] { new Color(0.85f, 0.45f, 0.55f), new Color(0.55f, 0.70f, 0.88f), new Color(0.95f, 0.80f, 0.45f), new Color(0.60f, 0.78f, 0.62f), new Color(0.78f, 0.62f, 0.85f) }
                : new[] { new Color(0.25f, 0.42f, 0.66f), new Color(0.35f, 0.55f, 0.40f), new Color(0.62f, 0.30f, 0.28f), new Color(0.45f, 0.45f, 0.50f), new Color(0.88f, 0.86f, 0.80f) };
            shirt = tops[rnd.Next(tops.Length)];
            if (elder) shirt = Color.Lerp(shirt, new Color(0.6f, 0.58f, 0.55f), 0.45f);
            pants = female ? new Color(0.22f, 0.22f, 0.28f) : new Color(0.18f, 0.20f, 0.26f);
        }

        // mood & posture from severity / history
        string hist = (p.MedicalHistory ?? "") + " " + (p.PresentIllness ?? "") + " " + (p.ChiefComplaint ?? "");
        bool stroke = hist.Contains("หลอดเลือดสมอง");
        switch (p.CorrectColor)
        {
            case JarColor.White: mood = Mood.Happy; lean = 2; break;
            case JarColor.LightGreen: mood = Mood.Calm; lean = 4; break;
            case JarColor.DarkGreen: mood = Mood.Happy; lean = 3; break;
            case JarColor.Yellow: mood = Mood.Concerned; lean = 7; rightHand = hist.Contains("ปวด") ? Gesture.Temple : Gesture.Lap; break;
            case JarColor.Orange: mood = Mood.Worried; lean = 10; rightHand = Gesture.Temple; break;
            case JarColor.Red: mood = Mood.Pain; lean = 14; rightHand = Gesture.Forehead; break;
            case JarColor.Black: mood = Mood.Tired; lean = 16; break;
        }
        if (stroke)
        {
            bool rightWeak = hist.Contains("ขวา");
            limpRight = rightWeak; limpLeft = !rightWeak;
            if (rightWeak) leftHand = Gesture.Cane; else rightHand = Gesture.Cane;
        }

        // parts
        rig = new GameObject("Body").transform; rig.SetParent(transform, false);
        var mSkin = Mat(skin, 0.25f); var mShirt = Mat(shirt, 0.1f); var mPants = Mat(pants, 0.1f);
        var mHair = Mat(hairC, 0.35f); var mShoe = Mat(shoes, 0.4f); var mDark = Mat(new Color(0.06f, 0.05f, 0.05f), 0.6f);
        var mWhite = Mat(Color.white, 0.5f); var mLip = Mat(Color.Lerp(skin, new Color(0.65f, 0.25f, 0.25f), 0.55f), 0.3f);
        bool skirt = female && (child || rnd.Next(2) == 0);
        bool shortSleeve = !elder && (child || rnd.Next(3) > 0);

        foreach (var side in new[] { "L", "R" })
        {
            Part("Thigh" + side, mCapsule, skirt ? mSkin : mPants);
            Part("Shin" + side, mCapsule, skirt || child ? mSkin : mPants);
            Part("Sock" + side, mCylinder, child ? mWhite : mPants);
            Part("Shoe" + side, mCube, mShoe);
            Part("Upper" + side, mCapsule, mShirt);
            Part("Fore" + side, mCapsule, shortSleeve ? mSkin : mShirt);
            Part("Hand" + side, mSphere, mSkin);
        }
        if (skirt) Part("Skirt", mCylinder, mPants);
        Part("Pelvis", mSphere, skirt ? mPants : mPants);
        Part("Torso", mCapsule, mShirt);
        Part("Belly", mSphere, mShirt);
        Part("Collar", mCylinder, mShirt);
        Part("Neck", mCylinder, mSkin);
        if (rightHand == Gesture.Cane || leftHand == Gesture.Cane) Part("Cane", mCylinder, Mat(new Color(0.35f, 0.24f, 0.15f), 0.3f));

        // head with face (local to head pivot, +z = face)
        head = new GameObject("Head").transform; head.SetParent(rig, false);
        Child(head, "Skull", mSphere, mSkin, Vector3.zero, new Vector3(1.0f, 1.08f, 1.0f) * headR * 2f);
        Child(head, "EarL", mSphere, mSkin, new Vector3(-headR * 0.98f, 0, 0), new Vector3(0.25f, 0.5f, 0.35f) * headR);
        Child(head, "EarR", mSphere, mSkin, new Vector3(headR * 0.98f, 0, 0), new Vector3(0.25f, 0.5f, 0.35f) * headR);
        Child(head, "Nose", mSphere, mSkin, new Vector3(0, -0.12f, 0.98f) * headR, new Vector3(0.22f, 0.28f, 0.25f) * headR);
        // hair
        Child(head, "Hair", mSphere, mHair, new Vector3(0, 0.22f, -0.10f) * headR, new Vector3(2.12f, 1.85f, 2.10f) * headR);
        if (female)
        {
            Child(head, "HairBack", mSphere, mHair, new Vector3(0, -0.35f, -0.55f) * headR, new Vector3(2.0f, 2.1f, 1.3f) * headR);
            if (child) Child(head, "Ponytail", mSphere, mHair, new Vector3(0, 0.25f, -1.25f) * headR, new Vector3(0.6f, 1.2f, 0.6f) * headR);
        }
        // fringe so the face reads well
        Child(head, "Fringe", mCube, mHair, new Vector3(0, 0.62f, 0.72f) * headR, new Vector3(1.55f, 0.32f, 0.5f) * headR, Quaternion.Euler(-25, 0, 0));
        // eyes
        eyeL = Child(head, "EyeL", mSphere, mDark, new Vector3(-0.36f, 0.12f, 0.90f) * headR, new Vector3(0.20f, 0.24f, 0.12f) * headR);
        eyeR = Child(head, "EyeR", mSphere, mDark, new Vector3(0.36f, 0.12f, 0.90f) * headR, new Vector3(0.20f, 0.24f, 0.12f) * headR);
        Child(eyeL, "Glint", mSphere, mWhite, new Vector3(0.25f, 0.25f, 0.45f), Vector3.one * 0.35f);
        Child(eyeR, "Glint", mSphere, mWhite, new Vector3(0.25f, 0.25f, 0.45f), Vector3.one * 0.35f);
        // brows by mood (inner end raised = worried / pain)
        float browTilt = mood == Mood.Pain ? 22f : mood == Mood.Worried ? 16f : mood == Mood.Concerned ? 9f : mood == Mood.Tired ? 6f : -4f;
        float browY = mood == Mood.Happy ? 0.40f : 0.36f;
        Child(head, "BrowL", mCube, mHair, new Vector3(-0.36f, browY, 0.90f) * headR, new Vector3(0.36f, 0.07f, 0.08f) * headR, Quaternion.Euler(0, 0, -browTilt));
        Child(head, "BrowR", mCube, mHair, new Vector3(0.36f, browY, 0.90f) * headR, new Vector3(0.36f, 0.07f, 0.08f) * headR, Quaternion.Euler(0, 0, browTilt));
        // mouth: 3 segments, curve by mood
        float curve = mood == Mood.Happy ? 0.10f : mood == Mood.Calm ? 0.04f : mood == Mood.Concerned ? -0.02f : mood == Mood.Worried ? -0.07f : mood == Mood.Tired ? -0.05f : -0.09f;
        float my = -0.45f;
        Child(head, "MouthC", mCube, mLip, new Vector3(0, my, 0.90f) * headR, new Vector3(0.22f, 0.07f, 0.06f) * headR);
        Child(head, "MouthL", mCube, mLip, new Vector3(-0.18f, my + curve * 0.6f, 0.86f) * headR, new Vector3(0.18f, 0.07f, 0.06f) * headR, Quaternion.Euler(0, 20, -curve * 220f));
        Child(head, "MouthR", mCube, mLip, new Vector3(0.18f, my + curve * 0.6f, 0.86f) * headR, new Vector3(0.18f, 0.07f, 0.06f) * headR, Quaternion.Euler(0, -20, curve * 220f));
        if (mood == Mood.Pain) Child(head, "MouthOpen", mSphere, mDark, new Vector3(0, my - 0.02f, 0.9f) * headR, new Vector3(0.16f, 0.12f, 0.06f) * headR);
        if (child && (mood == Mood.Happy || mood == Mood.Calm))
        {
            var blush = Mat(new Color(0.98f, 0.62f, 0.62f), 0.2f);
            Child(head, "CheekL", mSphere, blush, new Vector3(-0.55f, -0.22f, 0.80f) * headR, new Vector3(0.28f, 0.16f, 0.08f) * headR);
            Child(head, "CheekR", mSphere, blush, new Vector3(0.55f, -0.22f, 0.80f) * headR, new Vector3(0.28f, 0.16f, 0.08f) * headR);
        }
        if (mood == Mood.Pain || mood == Mood.Worried)
            Child(head, "Sweat", mSphere, Mat(new Color(0.65f, 0.85f, 1f), 0.9f), new Vector3(0.75f, 0.45f, 0.65f) * headR, new Vector3(0.12f, 0.2f, 0.1f) * headR);
        if (mood == Mood.Tired)
        {
            var bag = Mat(Color.Lerp(skin, new Color(0.45f, 0.35f, 0.45f), 0.35f), 0.2f);
            Child(head, "BagL", mSphere, bag, new Vector3(-0.36f, -0.05f, 0.86f) * headR, new Vector3(0.26f, 0.08f, 0.06f) * headR);
            Child(head, "BagR", mSphere, bag, new Vector3(0.36f, -0.05f, 0.86f) * headR, new Vector3(0.26f, 0.08f, 0.06f) * headR);
        }
        if (elder)
        {
            var frame = Mat(new Color(0.25f, 0.2f, 0.15f), 0.5f);
            Child(head, "GlassL", mCylinder, frame, new Vector3(-0.36f, 0.12f, 1.0f) * headR, new Vector3(0.46f, 0.02f, 0.46f) * headR, Quaternion.Euler(90, 0, 0));
            Child(head, "GlassR", mCylinder, frame, new Vector3(0.36f, 0.12f, 1.0f) * headR, new Vector3(0.46f, 0.02f, 0.46f) * headR, Quaternion.Euler(90, 0, 0));
            Child(head, "Bridge", mCube, frame, new Vector3(0, 0.14f, 1.0f) * headR, new Vector3(0.25f, 0.04f, 0.04f) * headR);
        }

        blinkAt = 1.5f + seed * 2f;
        Pose(0f);
    }

    // ---------------------------------------------------------------- pose (recomputed every frame for idle life)
    void Pose(float t)
    {
        if (rig == null) return;
        float breath = Mathf.Sin(t * (mood == Mood.Pain ? 3.2f : 2.0f)) * 0.5f + 0.5f;
        float l = (lean + Mathf.Sin(t * 0.7f + seed * 6f) * 1.2f) * Mathf.Deg2Rad;
        Vector3 up = Vector3.up, fwd = Vector3.forward, right = Vector3.right;

        Vector3 hip = new Vector3(0, seatHeight + 0.07f * s, -0.06f * s);
        Vector3 spine = new Vector3(0, Mathf.Cos(l), Mathf.Sin(l));
        Vector3 chest = hip + spine * (0.48f * s + breath * 0.006f);
        float sw = 0.19f * s * Mathf.Lerp(1f, girth, 0.6f);
        Vector3 shL = chest - right * sw - spine * 0.04f * s, shR = chest + right * sw - spine * 0.04f * s;

        // legs
        for (int i = 0; i < 2; i++)
        {
            string side = i == 0 ? "L" : "R"; float sx = i == 0 ? -1 : 1;
            Vector3 h = hip + right * sx * 0.095f * s * girth;
            Vector3 knee = new Vector3(h.x + sx * 0.02f, seatHeight + 0.05f * s, h.z + 0.42f * s);
            Vector3 ankle = new Vector3(knee.x, Mathf.Max(0.07f, knee.y - 0.42f * s), knee.z + 0.04f * s);
            Limb("Thigh" + side, h, knee, 0.075f * s * girth);
            Limb("Shin" + side, knee, ankle, 0.055f * s);
            Limb("Sock" + side, ankle + up * 0.05f, ankle - up * 0.01f, 0.05f * s);
            Place("Shoe" + side, ankle + new Vector3(0, -0.035f * s, 0.06f * s), Quaternion.identity, new Vector3(0.09f, 0.07f, 0.22f) * s);
        }
        if (parts.ContainsKey("Skirt"))
        {
            Vector3 a = hip + fwd * 0.05f * s, b = hip + fwd * 0.36f * s;
            Limb("Skirt", a, b, 0.17f * s * girth);
        }
        Place("Pelvis", hip + up * 0.02f, Quaternion.identity, new Vector3(0.34f * girth, 0.20f, 0.30f * girth) * s);
        Limb("Torso", hip + spine * 0.06f * s, chest - spine * 0.02f * s, 0.155f * s * girth);
        Place("Belly", hip + spine * 0.16f * s + fwd * (0.05f + (girth - 1f) * 0.11f) * s, Quaternion.Euler(-l * Mathf.Rad2Deg, 0, 0),
              new Vector3(0.30f * girth, 0.30f, 0.24f * girth * girth) * s * (1f + breath * 0.012f));
        Limb("Collar", chest - spine * 0.02f * s, chest + spine * 0.035f * s, 0.075f * s);
        Vector3 neckTop = chest + spine * 0.085f * s;
        Limb("Neck", chest, neckTop, 0.045f * s);

        // head: look at the player, droop when tired
        Vector3 headPos = neckTop + spine * headR * 0.95f;
        Quaternion baseRot = Quaternion.Euler(-l * Mathf.Rad2Deg * 0.4f, 0, 0);
        Quaternion look = baseRot;
        var tgt = GetLook();
        if (tgt != null)
        {
            Vector3 d = transform.InverseTransformPoint(tgt.position) - headPos;
            float yaw = Mathf.Clamp(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, -40f, 40f);
            float pitch = Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -25f, 25f);
            look = Quaternion.Euler(pitch, yaw, 0);
        }
        float droop = mood == Mood.Tired ? 12f + Mathf.Sin(t * 0.5f) * 3f : mood == Mood.Pain ? 8f : 0f;
        float tilt = mood == Mood.Pain ? 8f : mood == Mood.Worried ? 4f : Mathf.Sin(t * 0.4f + seed * 3f) * 2f;
        head.localPosition = headPos;
        head.localRotation = look * Quaternion.Euler(droop, 0, tilt);

        // blink
        blinkT -= Time.deltaTime;
        if (Application.isPlaying && t > blinkAt) { blinkT = 0.12f; blinkAt = t + 2.5f + (Mathf.Sin(t * 13.7f) * 0.5f + 0.5f) * 3f; }
        float open = blinkT > 0 ? 0.12f : mood == Mood.Tired ? 0.55f : mood == Mood.Pain ? 0.7f : 1f;
        if (eyeL) eyeL.localScale = new Vector3(0.20f, 0.24f * open, 0.12f) * headR;
        if (eyeR) eyeR.localScale = new Vector3(0.20f, 0.24f * open, 0.12f) * headR;

        // arms
        Arm("L", shL, leftHand, limpLeft, -1, t, headPos);
        Arm("R", shR, rightHand, limpRight, 1, t, headPos);

        if (parts.ContainsKey("Cane"))
        {
            float sx = rightHand == Gesture.Cane ? 1 : -1;
            Vector3 top = new Vector3(sx * 0.30f * s, seatHeight + 0.30f * s, 0.34f * s);
            Limb("Cane", top, new Vector3(top.x + sx * 0.03f, 0.0f, top.z + 0.08f), 0.012f);
        }
    }

    void Arm(string side, Vector3 sh, Gesture g, bool limp, float sx, float t, Vector3 headPos)
    {
        float l1 = 0.28f * s, l2 = 0.26f * s;
        Vector3 right = Vector3.right * sx;
        Vector3 hand; Vector3 pole;
        if (limp)
        {
            hand = sh + new Vector3(sx * 0.06f, -0.50f * s, 0.12f * s);
            pole = Vector3.back;
        }
        else switch (g)
        {
            case Gesture.Forehead:
                hand = headPos + new Vector3(sx * 0.02f, headR * 0.55f, headR * 1.05f) + Vector3.up * Mathf.Sin(t * 2.4f) * 0.006f;
                pole = right * 0.7f + Vector3.down * 0.6f + Vector3.forward * 0.3f; break;
            case Gesture.Temple:
                hand = headPos + right * headR * 1.05f + new Vector3(0, headR * 0.15f, headR * 0.25f) + Vector3.forward * Mathf.Sin(t * 3f) * 0.008f;
                pole = right + Vector3.down * 0.8f; break;
            case Gesture.Chest:
                hand = sh + new Vector3(-sx * 0.12f, -0.12f * s, 0.16f * s); pole = right + Vector3.down; break;
            case Gesture.Cane:
                hand = new Vector3(sx * 0.30f * s, seatHeight + 0.30f * s, 0.34f * s); pole = right * 0.6f + Vector3.back; break;
            default:
                hand = new Vector3(sx * 0.12f * s * girth, seatHeight + 0.13f * s + 0.04f * (girth - 1f), 0.24f * s) + Vector3.up * Mathf.Sin(t * 2f + sx) * 0.003f;
                pole = right * 0.6f + Vector3.back; break;
        }
        Vector3 elbow = Ik(sh, hand, l1, l2, pole);
        Limb("Upper" + side, sh, elbow, 0.052f * s * Mathf.Lerp(1f, girth, 0.5f));
        Limb("Fore" + side, elbow, hand, 0.043f * s);
        Place("Hand" + side, hand, Quaternion.identity, new Vector3(0.085f, 0.075f, 0.10f) * s);
    }

    static Vector3 Ik(Vector3 a, Vector3 t, float l1, float l2, Vector3 pole)
    {
        Vector3 d = t - a; float dist = Mathf.Clamp(d.magnitude, 0.01f, (l1 + l2) * 0.999f);
        Vector3 dir = d.normalized;
        float cosA = Mathf.Clamp((l1 * l1 + dist * dist - l2 * l2) / (2 * l1 * dist), -1f, 1f);
        Vector3 perp = Vector3.ProjectOnPlane(pole, dir);
        if (perp.sqrMagnitude < 1e-6f) perp = Vector3.ProjectOnPlane(Vector3.down, dir);
        perp.Normalize();
        return a + dir * (l1 * cosA) + perp * (l1 * Mathf.Sqrt(1 - cosA * cosA));
    }

    void LateUpdate()
    {
        if (Application.isPlaying) Pose(Time.time);
    }

    Transform GetLook()
    {
        if (lookTarget != null) return lookTarget;
        if (!Application.isPlaying) return null;
        var ce = GameObject.Find("CenterEyeAnchor");
        if (ce != null && ce.activeInHierarchy) lookTarget = ce.transform;
        else if (Camera.main != null) lookTarget = Camera.main.transform;
        return lookTarget;
    }

    // ---------------------------------------------------------------- helpers
    public void Clear()
    {
        for (int i = transform.childCount - 1; i >= 0; i--) Kill(transform.GetChild(i).gameObject);
        foreach (var m in mats) if (m) Kill(m);
        mats.Clear(); parts.Clear(); rig = head = eyeL = eyeR = null;
        rightHand = leftHand = Gesture.Lap; limpLeft = limpRight = false;
    }

    static void Kill(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }

    static void EnsureMeshes()
    {
        if (mCapsule && mSphere && mCube && mCylinder) return;
        Mesh Get(PrimitiveType t)
        {
            var g = GameObject.CreatePrimitive(t);
            var m = g.GetComponent<MeshFilter>().sharedMesh;
            Kill(g);
            return m;
        }
        mCapsule = Get(PrimitiveType.Capsule); mSphere = Get(PrimitiveType.Sphere);
        mCube = Get(PrimitiveType.Cube); mCylinder = Get(PrimitiveType.Cylinder);
    }

    Material Mat(Color c, float gloss)
    {
        var m = baseMaterial ? new Material(baseMaterial) : new Material(Shader.Find("Standard"));
        m.name = "PatientMat";
        m.mainTexture = null;
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", gloss);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0f);
        if (m.HasProperty("_BumpMap")) m.SetTexture("_BumpMap", null);
        m.DisableKeyword("_NORMALMAP"); m.DisableKeyword("_EMISSION");
        mats.Add(m);
        return m;
    }

    Transform Part(string name, Mesh mesh, Material mat)
    {
        var t = NewMesh(name, mesh, mat, rig);
        parts[name] = t;
        return t;
    }

    Transform Child(Transform parent, string name, Mesh mesh, Material mat, Vector3 pos, Vector3 scale, Quaternion? rot = null)
    {
        var t = NewMesh(name, mesh, mat, parent);
        t.localPosition = pos; t.localScale = scale; t.localRotation = rot ?? Quaternion.identity;
        return t;
    }

    static Transform NewMesh(string name, Mesh mesh, Material mat, Transform parent)
    {
        var g = new GameObject(name);
        g.transform.SetParent(parent, false);
        g.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        return g.transform;
    }

    void Limb(string name, Vector3 a, Vector3 b, float radius)
    {
        if (!parts.TryGetValue(name, out var t)) return;
        Vector3 d = b - a; float len = d.magnitude;
        t.localPosition = (a + b) * 0.5f;
        t.localRotation = Quaternion.FromToRotation(Vector3.up, len > 1e-5f ? d / len : Vector3.up);
        bool cyl = t.GetComponent<MeshFilter>().sharedMesh == mCylinder;
        t.localScale = new Vector3(radius * 2f, cyl ? len * 0.5f : (len + radius * 2f) * 0.5f, radius * 2f);
    }

    void Place(string name, Vector3 pos, Quaternion rot, Vector3 scale)
    {
        if (!parts.TryGetValue(name, out var t)) return;
        t.localPosition = pos; t.localRotation = rot; t.localScale = scale;
    }
}
