using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemSpawnData
{
    public GameObject itemPrefab;
    [Range(0f, 1f)] public float spawnChance; // Tỉ lệ riêng trong pool
}

public class ItemManager : MonoBehaviour
{
    [Header("Tỉ lệ spawn item tổng thể")]
    [Range(0f, 1f)]
    public float overallSpawnChance = 0.5f; // ví dụ 0.5 = 50%

    [Header("Danh sách item")]
    public List<ItemSpawnData> items;

    public void TrySpawnItem(Vector3 position)
    {
        // 1. Random xem có spawn hay không
        if (Random.value > overallSpawnChance)
            return;

        // 2. Tính tổng trọng số
        float totalChance = 0f;
        foreach (var item in items)
            totalChance += item.spawnChance;

        if (totalChance <= 0f)
            return;

        // 3. Random trong pool
        float roll = Random.value * totalChance;
        float cumulative = 0f;

        foreach (var item in items)
        {
            cumulative += item.spawnChance;
            if (roll <= cumulative)
            {
                Instantiate(item.itemPrefab, position, Quaternion.identity);
                return;
            }
        }
    }
}