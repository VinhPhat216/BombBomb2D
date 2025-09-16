using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destructible : MonoBehaviour
{
    [SerializeField] private float destructionTime = 2f;
    [SerializeField] private ItemManager itemManager;

    private void Awake()
    {
        if (itemManager == null)
            itemManager = FindObjectOfType<ItemManager>();
    }

    private void Start()
    {
        Destroy(gameObject, destructionTime);
    }

    private void OnDestroy()
    {
        if (itemManager != null)
            itemManager.TrySpawnItem(transform.position);
    }
}
