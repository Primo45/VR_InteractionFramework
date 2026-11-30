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

    readonly Dictionary<Transform, LobbyNpc> seatOwner = new Dictionary<Transform, LobbyNpc>();
    public Station water, kiosk;
    NavMeshDataInstance navInstance;

    void Awake()
    {
        if (navMesh != null) navInstance = NavMesh.AddNavMeshData(navMesh);
        water = new Station { stand = waterStand };
        kiosk = new Station { stand = kioskStand };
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
