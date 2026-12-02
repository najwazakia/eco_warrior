
using UnityEngine;
using UnityEditor;
using System;
using System.Linq;

public static class BulkMeshCollider
{
    [MenuItem("Tools/Eco Warrior/Add Colliders To Objects")]
    private static void AddCollidersToObjects()
    {
        GameObject environment = GameObject.Find("Environment");

        if (environment == null)
        {
            Debug.LogError("Environment GameObject tidak ditemukan!");
            return;
        }

        string[] keywords =
        {
            "Meadow",
            "Ground",
            "Rock",
            "Tree",
            "Mountain"
        };

        MeshFilter[] meshes =
            environment.GetComponentsInChildren<MeshFilter>(true);

        int added = 0;
        int skipped = 0;

        foreach (MeshFilter meshFilter in meshes)
        {
            string objectName = meshFilter.gameObject.name;

            bool matchesKeyword = keywords.Any(keyword =>
                objectName.IndexOf(
                    keyword,
                    StringComparison.OrdinalIgnoreCase
                ) >= 0
            );

            if (!matchesKeyword)
                continue;

            if (meshFilter.sharedMesh == null)
            {
                skipped++;
                continue;
            }

            if (meshFilter.GetComponent<Collider>() != null)
            {
                skipped++;
                continue;
            }

            MeshCollider collider =
                Undo.AddComponent<MeshCollider>(meshFilter.gameObject);

            collider.sharedMesh = meshFilter.sharedMesh;

            added++;

            Debug.Log("Collider added to: " + objectName);
        }

        Debug.Log(
            $"Collider setup complete! Added: {added}, Skipped: {skipped}"
        );
    }
}
