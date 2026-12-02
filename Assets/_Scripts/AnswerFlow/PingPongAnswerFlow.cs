using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Scene 05 ping-pong table: "ยืนยันคำตอบ" next to the jar → red warning → on confirm:
/// the jar is locked, the door of the 3อ. 3ส. room opens, then guide arrows lead the player there.
/// Once the player is inside that room the arrows are replaced by the room's instructions.
/// </summary>
public class PingPongAnswerFlow : MonoBehaviour
{
    public PingPongJarController jar;
    public Button confirmButton;
    public Button pickAgainButton;
    public ConfirmDialog dialog;
    public GameObject[] hideWhenLocked;

    [Header("After confirming")]
    public HealthRoomDoor door;
    public float guideDelay = 0.9f;
    public GameObject guideRoot;            // arrows + signs to the next room
    public Transform roomShell;             // HealthChoice room frame (door wall at z 3.25)
    public GameObject roomIntro;            // instructions shown once the player is inside

    public static bool Locked { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatic() => Locked = false;

    PingPongBallItem[] balls;
    readonly List<PingPongBallItem> waitingForRelease = new List<PingPongBallItem>();
    bool entered;

    public const string WarnTitle = "คำเตือน:";
    public const string WarnBody = "หากกดยืนยันแล้วจะไม่สามารถเปลี่ยนคำตอบได้";

    void Awake()
    {
        Locked = false;
        if (guideRoot) guideRoot.SetActive(false);
        if (roomIntro) roomIntro.SetActive(false);
        if (confirmButton) confirmButton.onClick.AddListener(OnConfirmPressed);
    }

    void Start()
    {
        balls = FindObjectsByType<PingPongBallItem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (!jar) jar = FindFirstObjectByType<PingPongJarController>();
    }

    public void OnConfirmPressed()
    {
        if (Locked || dialog == null || dialog.IsOpen) return;
        if (jar == null || jar.BallsInJar == 0)
        {
            dialog.ShowInfo("ยังไม่มีคำตอบ", "กรุณาใส่ลูกปิงปองสีที่เลือกลงในโหลก่อน");
            return;
        }
        dialog.Show(WarnTitle, WarnBody, "ยืนยันคำตอบ", "หยิบใหม่อีกครั้ง", LockAnswer, () => { if (jar) jar.ResetJar(); });
    }

    void LockAnswer()
    {
        Locked = true;
        if (jar) jar.enabled = false;
        foreach (var b in balls)
        {
            if (b == null || b.grabbable == null) continue;
            if (b.IsHeld) { b.grabbable.DropItem(true, true); waitingForRelease.Add(b); }
            b.grabbable.enabled = false;
        }
        if (confirmButton) confirmButton.interactable = false;
        if (pickAgainButton) pickAgainButton.interactable = false;
        if (hideWhenLocked != null) foreach (var g in hideWhenLocked) if (g) g.SetActive(false);
        StartCoroutine(OpenRoom());
    }

    IEnumerator OpenRoom()
    {
        if (door) door.Open();
        yield return new WaitForSeconds(guideDelay);
        if (guideRoot) guideRoot.SetActive(true);
    }

    void Update()
    {
        for (int i = waitingForRelease.Count - 1; i >= 0; i--)
        {
            var b = waitingForRelease[i];
            if (b == null) { waitingForRelease.RemoveAt(i); continue; }
            if (!b.IsHeld) { b.ReturnHome(); waitingForRelease.RemoveAt(i); }
        }

        if (Locked && !entered && roomShell && Camera.main)
        {
            var p = roomShell.InverseTransformPoint(Camera.main.transform.position);
            if (p.z > 3.7f && Mathf.Abs(p.x) < 3.3f)
            {
                entered = true;
                if (guideRoot) guideRoot.SetActive(false);
                if (roomIntro) roomIntro.SetActive(true);
            }
        }
    }
}
