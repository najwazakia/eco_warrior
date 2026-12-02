using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Inventory")]
    public int maxCapacity = 5;

    private List<InventoryItemData> items =
        new List<InventoryItemData>();

    public IReadOnlyList<InventoryItemData> Items => items;

    public int CurrentCount => items.Count;

    private void Awake()
    {
        Instance = this;
    }

    public bool AddItem(TrashItem trashItem)
    {
        if (trashItem == null)
        {
            Debug.LogError("TrashItem kosong!");
            return false;
        }

        if (items.Count >= maxCapacity)
        {
            Debug.Log("Inventory penuh!");
            return false;
        }

        InventoryItemData data =
            new InventoryItemData();

        data.trashType =
            trashItem.trashType;

        data.trashSprite =
            trashItem.trashSprite;

        items.Add(data);

        Debug.Log(
            $"Sampah masuk inventory: {data.trashType}"
        );

        return true;
    }

    public InventoryItemData GetItem(int index)
    {
        if (index < 0 ||
            index >= items.Count)
        {
            return null;
        }

        return items[index];
    }

    public void RemoveItem(int index)
    {
        if (index < 0 ||
            index >= items.Count)
        {
            return;
        }

        items.RemoveAt(index);

        Debug.Log(
            $"Item inventory dihapus dari slot {index + 1}"
        );
    }
}