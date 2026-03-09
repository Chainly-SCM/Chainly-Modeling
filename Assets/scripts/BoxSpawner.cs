using UnityEngine;
using Firebase.Database;

public class BoxSpawner : MonoBehaviour
{
    public GameObject boxPrefab;
    public Transform spawnPoint;

    private const string REPORT_ID = "12";
    private DatabaseReference reportsRef;

    private bool skipFirst = true;

    void Start()
    {
        reportsRef = FirebaseDatabase.DefaultInstance
            .RootReference
            .Child("reports")
            .Child(REPORT_ID);

        reportsRef
            .LimitToLast(1)
            .ChildAdded += HandleRecordAdded;
    }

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

    private void SpawnBox(bool isDefect)
    {
        GameObject box = Instantiate(boxPrefab, spawnPoint.position, spawnPoint.rotation);
        box.tag = isDefect ? "BoxDefect" : "Box";
    }
}