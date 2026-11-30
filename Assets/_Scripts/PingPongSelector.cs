using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PingPongSelector : MonoBehaviour
{
    public enum PingPongColor
    {
        None,
        White,       // Normal
        LightGreen,  // At Risk
        DarkGreen,   // Stage 0 (Controlled)
        Yellow,      // Stage 1 (Mild)
        Orange,      // Stage 2 (Moderate / High)
        Red,         // Stage 3 (Critical)
        Black        // Complications
    }

    [Header("UI References")]
    [Tooltip("Text component for displaying color category title")]
    public TextMeshProUGUI titleText;

    [Tooltip("Text component for displaying detailed description")]
    public TextMeshProUGUI descriptionText;

    [Tooltip("Optional panel container for the description")]
    public GameObject descriptionPanel;

    [Header("Audio Settings")]
    public AudioSource clickAudioSource;
    public float soundDelay = 0.2f;

    [Header("Settings")]
    public PingPongColor correctColor = PingPongColor.LightGreen;
    public PingPongColor selectedColor = PingPongColor.None;

    private Dictionary<PingPongColor, (string title, string hexColor, string description)> colorData;

    private void Awake()
    {
        InitializeColorData();
    }

    private void Start()
    {
        ShowDefaultPrompt();
    }

    private void InitializeColorData()
    {
        colorData = new Dictionary<PingPongColor, (string, string, string)>()
        {
            {
                PingPongColor.White,
                (
                    "สีขาว : กลุ่มผู้ป่วยปกติ",
                    "#FFFFFF",
                    "<b>เกณฑ์:</b> FBS < 100 mg/dL | ความดันโลหิต < 120/80 mmHg\n" +
                    "<b>สถานะ:</b> ค่าทางสุขภาพอยู่ในเกณฑ์ปกติ ไม่มีความเสี่ยงต่อโรคเรื้อรัง\n" +
                    "<b>คำแนะนำ:</b> คงพฤติกรรมสุขภาพที่ดี รับประทานอาหารให้สมดุล ออกกำลังกายสม่ำเสมอ และตรวจสุขภาพประจำปี"
                )
            },
            {
                PingPongColor.LightGreen,
                (
                    "สีเขียวอ่อน : กลุ่มผู้ป่วยเสี่ยง",
                    "#88FF88",
                    "<b>เกณฑ์:</b> FBS 100 - 125 mg/dL | ความดันโลหิต 120-139 / 80-89 mmHg\n" +
                    "<b>สถานะ:</b> อยู่ในภาวะก่อนเบาหวานหรือก่อนความดันโลหิตสูง (เสี่ยงสูงต่อการเกิดโรคเรื้อรัง)\n" +
                    "<b>คำแนะนำ:</b> ปรับเปลี่ยนพฤติกรรมอย่างเข้มข้นตามหลัก 3อ. 3ลด (อาหาร ออกกำลังกาย อารมณ์ และลดหวาน ลดมัน ลดเค็ม)"
                )
            },
            {
                PingPongColor.DarkGreen,
                (
                    "สีเขียวเข้ม : กลุ่มผู้ป่วยคุมได้ดี (ระดับ 0)",
                    "#33DD55",
                    "<b>เกณฑ์:</b> FBS < 126 mg/dL | ความดันโลหิต < 140/90 mmHg (ขณะรับประทานยา)\n" +
                    "<b>สถานะ:</b> ผู้ป่วยโรคเรื้อรังที่ควบคุมระดับได้ดี และยังไม่มีภาวะแทรกซ้อนต่ออวัยวะ\n" +
                    "<b>คำแนะนำ:</b> รักษาและรับประทานยาตามแพทย์สั่งต่อเนื่อง คงพฤติกรรมสุขภาพที่ดี และตรวจติดตามตามนัด"
                )
            },
            {
                PingPongColor.Yellow,
                (
                    "สีเหลือง : กลุ่มผู้ป่วยเฝ้าระวัง (ระดับ 1)",
                    "#FFEE33",
                    "<b>เกณฑ์:</b> FBS 126 - 154 mg/dL | ความดันโลหิต 140-159 / 90-99 mmHg\n" +
                    "<b>สถานะ:</b> ควบคุมโรคเรื้อรังได้ปานกลาง เริ่มมีความเสี่ยงต่อการเกิดภาวะแทรกซ้อน\n" +
                    "<b>คำแนะนำ:</b> ทบทวนแผนการใช้ยา ควบคุมอาหารอย่างเคร่งครัด และนัดติดตามทุก 1-2 เดือน"
                )
            },
            {
                PingPongColor.Orange,
                (
                    "สีส้ม : กลุ่มผู้ป่วยอันตราย (ระดับ 2)",
                    "#FFAA22",
                    "<b>เกณฑ์:</b> FBS 155 - 182 mg/dL | ความดันโลหิต 160-179 / 100-109 mmHg\n" +
                    "<b>สถานะ:</b> ควบคุมโรคเรื้อรังไม่ได้ เสี่ยงสูงต่อการเกิดความเสียหายของอวัยวะเป้าหมาย\n" +
                    "<b>คำแนะนำ:</b> รับการรักษาทางการแพทย์อย่างเข้มงวด ปรับยา และติดตามอาการทางคลินิกอย่างใกล้ชิด"
                )
            },
            {
                PingPongColor.Red,
                (
                    "สีแดง : กลุ่มผู้ป่วยวิกฤต (ระดับ 3)",
                    "#FF4444",
                    "<b>เกณฑ์:</b> FBS >= 183 mg/dL | ความดันโลหิต >= 180/110 mmHg\n" +
                    "<b>สถานะ:</b> ระดับสูงจนเป็นอันตราย เสี่ยงต่อภาวะหัวใจและหลอดเลือดเฉียบพลันหรือโรคหลอดเลือดสมองได้ทุกเมื่อ\n" +
                    "<b>คำแนะนำ:</b> พบแพทย์ทันที รับการดูแลจากแพทย์เฉพาะทางอย่างเร่งด่วน และควบคุมอาการอย่างเข้มงวด"
                )
            },
            {
                PingPongColor.Black,
                (
                    "สีดำ : กลุ่มผู้ป่วยโรคแทรกซ้อน",
                    "#B0B0B0",
                    "<b>เกณฑ์:</b> มีภาวะแทรกซ้อนเรื้อรังแล้ว (เช่น โรคไต โรคจอประสาทตา โรคหลอดเลือดสมอง แผลที่เท้า)\n" +
                    "<b>สถานะ:</b> ผู้ป่วยที่มีความเสียหายของอวัยวะเรื้อรังหรือภาวะแทรกซ้อนทางหลอดเลือดแล้ว\n" +
                    "<b>คำแนะนำ:</b> ดูแลโดยทีมสหวิชาชีพเฉพาะทาง จัดการภาวะแทรกซ้อน และป้องกันความพิการ"
                )
            }
        };
    }

    public void ShowDefaultPrompt()
    {
        if (titleText != null)
        {
            titleText.text = "<color=#AAAAAA><b>[ เลือกลูกปิงปอง ]</b></color>";
        }

        if (descriptionText != null)
        {
            descriptionText.text = "แตะลูกปิงปองสีใดก็ได้ด้านบน เพื่อดูเกณฑ์ของกลุ่ม สถานะทางคลินิก และคำแนะนำด้านสุขภาพ";
        }
    }

    public void SelectColor(string colorName)
    {
        if (System.Enum.TryParse(colorName, out PingPongColor color))
        {
            SelectColor(color);
        }
        else
        {
            Debug.LogWarning("PingPongSelector: Unknown color name: " + colorName);
        }
    }

    public void SelectColor(PingPongColor color)
    {
        selectedColor = color;
        AssessmentSession.SetSelected(color);

        if (clickAudioSource != null)
        {
            clickAudioSource.Play();
        }

        if (colorData == null)
        {
            InitializeColorData();
        }

        if (colorData.TryGetValue(color, out var data))
        {
            if (titleText != null)
            {
                titleText.text = $"<color={data.hexColor}><b>{data.title}</b></color>";
            }

            if (descriptionText != null)
            {
                descriptionText.text = data.description;
            }

            if (descriptionPanel != null)
            {
                descriptionPanel.SetActive(true);
            }
        }
    }

    // Button click helper methods for Unity UI Button Inspector
    public void PickWhite() => SelectColor(PingPongColor.White);
    public void PickLightGreen() => SelectColor(PingPongColor.LightGreen);
    public void PickDarkGreen() => SelectColor(PingPongColor.DarkGreen);
    public void PickYellow() => SelectColor(PingPongColor.Yellow);
    public void PickOrange() => SelectColor(PingPongColor.Orange);
    public void PickRed() => SelectColor(PingPongColor.Red);
    public void PickBlack() => SelectColor(PingPongColor.Black);

    public void ConfirmSelection()
    {
        bool isCorrect = (selectedColor == correctColor);
        StartCoroutine(PlaySoundAndCheckResult(isCorrect));
    }

    private IEnumerator PlaySoundAndCheckResult(bool isCorrect)
    {
        if (clickAudioSource != null)
        {
            clickAudioSource.Play();
            yield return new WaitForSeconds(soundDelay);
        }

        if (isCorrect)
        {
            Debug.Log("Correct selection! Navigating to ResultSuccess.");
            SceneManager.LoadScene("Scene_06_Result");
        }
        else
        {
            Debug.Log("Incorrect selection! Navigating to ResultFail.");
            SceneManager.LoadScene("Scene_06_Result");
        }
    }
}
