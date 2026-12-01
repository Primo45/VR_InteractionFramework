// One person in the lobby crowd. Loops through: get water, take a queue ticket,
// sit on a bench, wander and look around. Walking uses the NavMeshAgent; the
// Animator states (Idle, Walk, Sit, SitDrink, PressHigh, PressLow, Drink) are
// cross-faded from code. Sitting moves the root so the hips land on the seat.
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class LobbyNpc : MonoBehaviour
{
    public LobbyCrowdManager manager;
    [Tooltip("Walk clip speed in m/s at WalkMul = 1")]
    public float walkClipSpeed = 1.0f;
    public bool startSeated;

    Animator anim;
    NavMeshAgent agent;
    Transform hips, rHand, rMiddle, head;
    GameObject cup, ticket;
    string state = "";
    bool locomotion;          // Idle/Walk chosen from agent speed
    float sitBlend;           // 0 standing, 1 hips on seat
    Transform seat;
    Vector3 standRoot;
    float cupTilt;

    void Awake()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        anim.applyRootMotion = false;
        agent.enabled = false; // turned on in Start, once the lobby navmesh is loaded
        hips = anim.GetBoneTransform(HumanBodyBones.Hips);
        rHand = anim.GetBoneTransform(HumanBodyBones.RightHand);
        rMiddle = anim.GetBoneTransform(HumanBodyBones.RightMiddleProximal);
        head = anim.GetBoneTransform(HumanBodyBones.Head);
        cup = MakeProp(PrimitiveType.Cylinder, new Vector3(0.065f, 0.05f, 0.065f), new Color(0.85f, 0.93f, 1f));
        ticket = MakeProp(PrimitiveType.Cube, new Vector3(0.055f, 0.004f, 0.09f), new Color(1f, 0.98f, 0.9f));
    }

    GameObject MakeProp(PrimitiveType t, Vector3 scale, Color c)
    {
        var go = GameObject.CreatePrimitive(t);
        go.name = name + "_" + t;
        go.transform.SetParent(transform.parent, false);
        Destroy(go.GetComponent<Collider>());
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        r.material = new Material(Shader.Find("Standard")) { color = c };
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        go.SetActive(false);
        return go;
    }

    IEnumerator Start()
    {
        agent.speed = Random.Range(0.7f, 0.95f);
        agent.angularSpeed = 360f;
        agent.acceleration = 3f;
        agent.stoppingDistance = 0.05f;
        agent.autoBraking = true;
        agent.avoidancePriority = Random.Range(30, 70);
        anim.SetFloat("WalkMul", 1f);
        anim.Update(Random.value);   // desync idle cycles
        if (manager == null) manager = FindObjectOfType<LobbyCrowdManager>();
        yield return null;

        if (startSeated && (seat = manager.ReserveRandomSeat(this)) != null)
        {
            standRoot = manager.SeatApproachPoint(seat);
            transform.position = standRoot;
            transform.rotation = Quaternion.LookRotation(Flat(seat.forward));
            Play("Sit", 0f);
            anim.Update(Random.value * 3f);
            sitBlend = 1f;
            yield return new WaitForSeconds(Random.Range(6f, 35f));
            yield return StandUp();
        }
        else
        {
            var w = manager.RandomWanderPoint();
            var p = w != null ? w.position : transform.position;
            if (NavMesh.SamplePosition(p, out var hit, 2f, NavMesh.AllAreas)) transform.position = hit.position;
            agent.enabled = true;
            agent.Warp(transform.position);
            locomotion = true;
            Play("Idle", 0f);
            yield return new WaitForSeconds(Random.Range(0.5f, 6f));
        }

        while (true)
        {
            float total = manager.weightWater + manager.weightTicket + manager.weightSit + manager.weightWander;
            float r = Random.value * total;
            if ((r -= manager.weightWater) < 0) yield return DoWater();
            else if ((r -= manager.weightTicket) < 0) yield return DoTicket();
            else if ((r -= manager.weightSit) < 0) yield return DoSit(Random.Range(15f, 35f), false);
            else yield return DoWander();
            yield return null;
        }
    }

    // ---------- activities ----------

    IEnumerator DoWater()
    {
        yield return UseStation(manager.water, "PressLow", 2.2f);
        cup.SetActive(true);
        yield return Wait("Drink", 3.2f);
        yield return DoSit(Random.Range(14f, 26f), true);
        if (manager.trashStand != null)
        {
            yield return GoTo(manager.trashStand.position);
            yield return Face(manager.trashStand.forward);
            yield return Wait("PressLow", 0.8f);
        }
        cup.SetActive(false);
    }

    IEnumerator DoTicket()
    {
        yield return UseStation(manager.kiosk, "PressHigh", 2.4f);
        ticket.SetActive(true);
        yield return Wait("Idle", 0.8f);
        yield return DoSit(Random.Range(15f, 30f), false);
        ticket.SetActive(false);
    }

    IEnumerator DoWander()
    {
        var w = manager.RandomWanderPoint();
        if (w == null) yield break;
        yield return GoTo(w.position + new Vector3(Random.Range(-0.3f, 0.3f), 0, Random.Range(-0.3f, 0.3f)));
        yield return Face(w.forward);
        yield return Wait("Idle", Random.Range(4f, 10f));
    }

    IEnumerator DoSit(float duration, bool drinking)
    {
        seat = manager.ReserveRandomSeat(this);
        if (seat == null) { yield return DoWander(); yield break; }
        yield return GoTo(manager.SeatApproachPoint(seat));
        yield return Face(seat.forward);
        standRoot = transform.position;
        agent.enabled = false;
        locomotion = false;
        ticket.SetActive(false);
        Play(drinking ? "SitDrink" : "Sit", 0.6f);
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.9f) { sitBlend = Smooth(t); yield return null; }
        sitBlend = 1f;
        float end = Time.time + duration;
        while (Time.time < end)
        {
            if (drinking) Play(Random.value < 0.6f ? "SitDrink" : "Sit", 0.5f);
            yield return new WaitForSeconds(Random.Range(4f, 7f));
        }
        yield return StandUp();
    }

    IEnumerator StandUp()
    {
        Play("Idle", 0.6f);
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.8f) { sitBlend = 1f - Smooth(t); yield return null; }
        sitBlend = 0f;
        transform.position = standRoot;
        agent.enabled = true;
        agent.Warp(standRoot);
        manager.ReleaseSeat(seat, this);
        seat = null;
        locomotion = true;
    }

    IEnumerator UseStation(LobbyCrowdManager.Station st, string pressState, float pressTime)
    {
        if (st == null || st.stand == null) yield break;
        if (st.user != null)
        {
            st.waiting.Add(this);
            while (st.user != null)
            {
                yield return GoTo(manager.QueuePoint(st, this), 6f);
                yield return Face(st.stand.position - transform.position);
                float until = Time.time + 1f;
                while (st.user != null && Time.time < until) yield return null;
            }
            st.waiting.Remove(this);
        }
        st.user = this;
        yield return GoTo(st.stand.position);
        yield return Face(st.stand.forward);
        yield return Wait(pressState, pressTime);
        st.user = null;
    }

    // ---------- primitives ----------

    IEnumerator GoTo(Vector3 dest, float timeout = 30f)
    {
        if (!agent.enabled) yield break;
        locomotion = true;
        agent.isStopped = false;
        agent.updateRotation = true;
        if (!agent.SetDestination(dest)) yield break;
        float end = Time.time + timeout;
        while (agent.pathPending) yield return null;
        while (Time.time < end && agent.remainingDistance > 0.12f) yield return null;
        agent.isStopped = true;
        agent.velocity = Vector3.zero;
    }

    IEnumerator Face(Vector3 dir)
    {
        dir = Flat(dir);
        if (dir.sqrMagnitude < 1e-4f) yield break;
        if (agent.enabled) agent.updateRotation = false;
        var target = Quaternion.LookRotation(dir);
        while (Quaternion.Angle(transform.rotation, target) > 2f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, 220f * Time.deltaTime);
            yield return null;
        }
        transform.rotation = target;
    }

    IEnumerator Wait(string st, float seconds)
    {
        locomotion = false;
        Play(st, 0.3f);
        yield return new WaitForSeconds(seconds);
        Play("Idle", 0.3f);
        locomotion = true;
    }

    void Play(string s, float fade)
    {
        if (state == s) return;
        state = s;
        anim.CrossFadeInFixedTime(s, fade);
    }

    void Update()
    {
        if (!locomotion || !agent.enabled) return;
        float v = agent.velocity.magnitude;
        if (v > 0.12f || (state == "Walk" && v > 0.05f))
        {
            Play("Walk", 0.25f);
            anim.SetFloat("WalkMul", Mathf.Clamp(v / walkClipSpeed, 0.5f, 1.5f));
        }
        else if (state == "Walk") Play("Idle", 0.3f);
    }

    void LateUpdate()
    {
        if (seat != null && sitBlend > 0f && hips != null)
        {
            var hipOffset = hips.position - transform.position;
            transform.position = Vector3.Lerp(standRoot, seat.position - hipOffset, sitBlend);
        }
        HoldProp(cup, true);
        HoldProp(ticket, false);
    }

    void HoldProp(GameObject prop, bool isCup)
    {
        if (!prop.activeSelf || rHand == null) return;
        var grip = rMiddle != null ? Vector3.Lerp(rHand.position, rMiddle.position, 0.6f) : rHand.position;
        if (isCup)
        {
            bool sipping = head != null && Vector3.Distance(rHand.position, head.position) < 0.22f;
            cupTilt = Mathf.MoveTowards(cupTilt, sipping ? 55f : 0f, 120f * Time.deltaTime);
            prop.transform.position = grip - transform.up * 0.01f;
            prop.transform.rotation = Quaternion.AngleAxis(-cupTilt, transform.right) * Quaternion.LookRotation(transform.forward);
        }
        else
        {
            prop.transform.position = grip;
            prop.transform.rotation = rHand.rotation;
        }
    }

    void OnDestroy()
    {
        if (cup) Destroy(cup);
        if (ticket) Destroy(ticket);
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    static float Smooth(float t) { t = Mathf.Clamp01(t); return t * t * (3f - 2f * t); }
}
