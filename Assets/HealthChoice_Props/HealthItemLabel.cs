// ใส่สคริปต์นี้ที่โมเดล/โพสต์อิทแต่ละชิ้น (หรือใช้ AddToAll ด้านล่าง) — ป้ายชื่อไทย (<ชื่อ>_Label) จะซ่อนไว้ก่อน
// แล้วโผล่เมื่อ "ชี้" หรือ "หยิบ" : ผูก ShowLabel/HideLabel กับ event ของ VRIF
//   - Grabbable Unity Events : onGrab -> ShowLabel , onRelease -> HideLabel
//   - Pointer Events         : OnPointerEnter -> ShowLabel , OnPointerExit -> HideLabel
using UnityEngine;

public class HealthItemLabel : MonoBehaviour
{
    public Transform label;              // หาเองอัตโนมัติจากลูกที่ชื่อลงท้าย _Label
    public bool faceCamera = true;       // หันป้ายเข้าหาผู้เล่นเสมอ
    public float showSeconds = 0f;       // >0 = ซ่อนเองหลังแสดงครบเวลา
    int holders; float hideAt = -1f;

    void Awake()
    {
        if (label == null)
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
                if (t != transform && t.name.EndsWith("_Label")) { label = t; break; }
        if (label != null) label.gameObject.SetActive(false);
    }
    public void ShowLabel() { holders++; if (label) label.gameObject.SetActive(true); hideAt = showSeconds > 0 ? Time.time + showSeconds : -1f; }
    public void HideLabel() { holders = Mathf.Max(0, holders - 1); if (holders == 0 && label) label.gameObject.SetActive(false); }
    void LateUpdate()
    {
        if (label == null || !label.gameObject.activeSelf) return;
        if (hideAt > 0 && Time.time > hideAt) { holders = 0; label.gameObject.SetActive(false); return; }
        if (faceCamera && Camera.main)
        {
            Vector3 d = label.position - Camera.main.transform.position; d.y = 0;
            if (d.sqrMagnitude > 1e-4f) label.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
        }
    }
#if UNITY_EDITOR
    [UnityEditor.MenuItem("Tools/Claude/Add HealthItemLabel to selected props")]
    static void AddToAll()
    {
        foreach (var go in UnityEditor.Selection.gameObjects)
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
                if (t.name.EndsWith("_Label") && t.parent && t.parent.GetComponent<HealthItemLabel>() == null)
                    UnityEditor.Undo.AddComponent<HealthItemLabel>(t.parent.gameObject);
    }
#endif
}
