using UnityEngine;
using TMPro;
using System.Collections;

#if !UNITY_WEBGL
using Firebase.Database;
#endif

public class MachineController : MonoBehaviour
{
    public static MachineController Instance;

    [Header("Defect Counter")]
    public int maxConsecutiveDefects = 3;
    private int consecutiveDefects = 0;

    [Header("Alarm Settings")]
    public AudioClip alarmClip;
    private AudioSource audioSource;
    public float alarmDelay = 1.5f;

    [Header("Alarm Message")]
    public GameObject alarmBackground;
    public TextMeshProUGUI alarmText;

    private const string REPORT_ID = "12";

#if !UNITY_WEBGL
    private DatabaseReference rootRef;
    private DatabaseReference controlRef;
#endif

    private bool machineStopped = false;
    private bool alarmTriggered = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    void Start()
    {
        if (alarmText != null)
            alarmText.gameObject.SetActive(false);

#if !UNITY_WEBGL
        rootRef = FirebaseDatabase.DefaultInstance.RootReference;
        controlRef = rootRef.Child(REPORT_ID).Child("session_info").Child("control");
#endif
    }

    public void RegisterDefect(bool isDefect)
    {
        if (machineStopped || alarmTriggered) return;

        if (isDefect)
            consecutiveDefects++;
        else
        {
            consecutiveDefects = 0;
            alarmTriggered = false;
        }

        if (consecutiveDefects >= maxConsecutiveDefects)
        {
            alarmTriggered = true;
            StartCoroutine(TriggerAlarmWithDelay());
        }
    }

    public void ResetDefects()
    {
        if (machineStopped) return;

        consecutiveDefects = 0;
        alarmTriggered = false;
    }

    private IEnumerator TriggerAlarmWithDelay()
    {
        yield return new WaitForSeconds(alarmDelay);
        TriggerAlarm();
    }

    private void TriggerAlarm()
    {
        machineStopped = true;

        if (alarmClip != null)
            audioSource.PlayOneShot(alarmClip);

        if (alarmBackground != null)
            alarmBackground.SetActive(true);

        if (alarmText != null)
        {
            alarmText.gameObject.SetActive(true);
            alarmText.text =
                "ALARM!\n" +
                consecutiveDefects + " Defective Boxes in a Row\n" +
                "System Stopped Automatically";
        }

        SendMachineStatus("off");

        Time.timeScale = 0f;
    }

    private void SendMachineStatus(string status)
    {
#if !UNITY_WEBGL
        if (controlRef == null)
        {
            controlRef = FirebaseDatabase.DefaultInstance
                .RootReference
                .Child(REPORT_ID)
                .Child("session_info")
                .Child("control");
        }

        controlRef.Child("machine_status").SetValueAsync(status);
#endif
    }

    public void ResetMachine()
    {
        consecutiveDefects = 0;
        machineStopped = false;
        alarmTriggered = false;

        Time.timeScale = 1f;

        if (alarmText != null)
            alarmText.gameObject.SetActive(false);

        SendMachineStatus("on");
    }
}