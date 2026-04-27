using UnityEngine;

#if !UNITY_WEBGL
using Firebase.Database;
#endif

public class BoxSpawner : MonoBehaviour
{
    [Header("Prefabs")] public GameObject normalBoxPrefab;
    public GameObject defectBoxPrefab;

    [Header("Spawn")] public Transform spawnPoint;

#if !UNITY_WEBGL
    private const string REPORT_ID = "chainly";
    private DatabaseReference reportsRef;
#endif

    private bool skipFirst = true;

    void Start()
    {
#if !UNITY_WEBGL
        reportsRef = FirebaseDatabase.DefaultInstance
            .RootReference
            .Child(REPORT_ID)
            .Child("detections");

        reportsRef
            .LimitToLast(1)
            .ChildAdded += HandleRecordAdded;
#endif
    }

#if !UNITY_WEBGL
    private void HandleRecordAdded(object sender, ChildChangedEventArgs args)
    {
        if (skipFirst)
        {
            skipFirst = false;
            return;
        }

        bool isDefect = false;

        if (args.Snapshot.Child("defect").Exists)
        {
            bool.TryParse(args.Snapshot.Child("defect").Value?.ToString(), out isDefect);
        }

        SpawnBox(isDefect);
    }
#endif

    private void SpawnBox(bool isDefect)
    {
        GameObject prefabToSpawn = isDefect ? defectBoxPrefab : normalBoxPrefab;

        Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);
    }

    public void ReceiveBox(string defectValue)
    {
        bool isDefect = defectValue == "true";
        SpawnBox(isDefect);
    }
}