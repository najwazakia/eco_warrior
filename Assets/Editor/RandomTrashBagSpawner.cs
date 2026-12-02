
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class RandomTrashBagSpawner : EditorWindow
{
    private string sourceObjectName = "TrashBag";
    private string targetKeyword = "Meadow";

    private int spawnCount = 20;
    private float minDistance = 1.5f;
    private float raycastHeight = 100f;

    private bool randomRotation = true;
    private bool randomScale = false;

    private Vector2 scrollPosition;

    [MenuItem("Tools/Random TrashBag Spawner")]
    public static void ShowWindow()
    {
        GetWindow<RandomTrashBagSpawner>(
            "TrashBag Spawner"
        );
    }

    private void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(
            scrollPosition
        );

        GUILayout.Label(
            "Random TrashBag Spawner",
            EditorStyles.boldLabel
        );

        EditorGUILayout.Space(10);

        sourceObjectName = EditorGUILayout.TextField(
            "Source Object Name",
            sourceObjectName
        );

        targetKeyword = EditorGUILayout.TextField(
            "Target Keyword",
            targetKeyword
        );

        EditorGUILayout.Space(10);

        spawnCount = EditorGUILayout.IntField(
            "Spawn Count",
            spawnCount
        );

        minDistance = EditorGUILayout.FloatField(
            "Minimum Distance",
            minDistance
        );

        raycastHeight = EditorGUILayout.FloatField(
            "Raycast Height",
            raycastHeight
        );

        EditorGUILayout.Space(10);

        randomRotation = EditorGUILayout.Toggle(
            "Random Rotation",
            randomRotation
        );

        randomScale = EditorGUILayout.Toggle(
            "Random Scale",
            randomScale
        );

        EditorGUILayout.Space(15);

        if (GUILayout.Button("GENERATE TRASHBAGS",
            GUILayout.Height(35)))
        {
            GenerateTrashBags();
        }

        if (GUILayout.Button("CLEAR GENERATED TRASHBAGS"))
        {
            ClearTrashBags();
        }

        EditorGUILayout.EndScrollView();
    }

    private void GenerateTrashBags()
    {
        GameObject source = GameObject.Find(sourceObjectName);

        if (source == null)
        {
            EditorUtility.DisplayDialog(
                "Error",
                "TrashBag tidak ditemukan di Hierarchy!",
                "OK"
            );

            return;
        }

        GameObject[] allObjects =
            FindObjectsByType<GameObject>(
                FindObjectsSortMode.None
            );

        List<GameObject> targets =
            new List<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            if (obj == source)
                continue;

            if (obj.name.Contains(
                targetKeyword,
                System.StringComparison.OrdinalIgnoreCase))
            {
                Collider col = obj.GetComponent<Collider>();

                if (col != null)
                    targets.Add(obj);
            }
        }

        if (targets.Count == 0)
        {
            EditorUtility.DisplayDialog(
                "Error",
                "Tidak ditemukan objek target dengan Collider!",
                "OK"
            );

            return;
        }

        int generated = 0;
        int attempts = 0;
        int maxAttempts = spawnCount * 30;

        List<Vector3> spawnedPositions =
            new List<Vector3>();

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();

        Undo.SetCurrentGroupName(
            "Generate TrashBags"
        );

        while (generated < spawnCount &&
               attempts < maxAttempts)
        {
            attempts++;

            GameObject target = targets[
                Random.Range(0, targets.Count)
            ];

            Collider col = target.GetComponent<Collider>();

            Bounds bounds = col.bounds;

            float randomX = Random.Range(
                bounds.min.x,
                bounds.max.x
            );

            float randomZ = Random.Range(
                bounds.min.z,
                bounds.max.z
            );

            Vector3 rayOrigin = new Vector3(
                randomX,
                bounds.max.y + raycastHeight,
                randomZ
            );

            Ray ray = new Ray(
                rayOrigin,
                Vector3.down
            );

            RaycastHit hit;

            if (!col.Raycast(
                ray,
                out hit,
                raycastHeight * 2f + bounds.size.y))
                continue;

            Vector3 spawnPosition = hit.point;

            bool tooClose = false;

            foreach (Vector3 pos in spawnedPositions)
            {
                if (Vector3.Distance(
                    spawnPosition,
                    pos
                ) < minDistance)
                {
                    tooClose = true;
                    break;
                }
            }

            if (tooClose)
                continue;

            GameObject clone = Instantiate(
                source,
                spawnPosition,
                source.transform.rotation
            );

            Undo.RegisterCreatedObjectUndo(
                clone,
                "Spawn TrashBag"
            );

            clone.name = sourceObjectName + "_Generated";

            if (randomRotation)
            {
                Vector3 rotation = clone.transform.eulerAngles;

                rotation.y = Random.Range(0f, 360f);

                clone.transform.eulerAngles = rotation;
            }

            if (randomScale)
            {
                float scale = Random.Range(0.8f, 1.2f);

                clone.transform.localScale =
                    source.transform.localScale * scale;
            }

            spawnedPositions.Add(spawnPosition);

            generated++;
        }

        Undo.CollapseUndoOperations(undoGroup);

        EditorUtility.DisplayDialog(
            "Generation Complete",
            "Berhasil membuat " + generated +
            " dari " + spawnCount + " TrashBag.",
            "OK"
        );
    }

    private void ClearTrashBags()
    {
        GameObject[] allObjects =
            FindObjectsByType<GameObject>(
                FindObjectsSortMode.None
            );

        int deleted = 0;

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();

        Undo.SetCurrentGroupName(
            "Clear Generated TrashBags"
        );

        foreach (GameObject obj in allObjects)
        {
            if (obj.name == sourceObjectName + "_Generated")
            {
                Undo.DestroyObjectImmediate(obj);
                deleted++;
            }
        }

        Undo.CollapseUndoOperations(undoGroup);

        EditorUtility.DisplayDialog(
            "Clear Complete",
            "Berhasil menghapus " + deleted +
            " TrashBag hasil generate.",
            "OK"
        );
    }
}
