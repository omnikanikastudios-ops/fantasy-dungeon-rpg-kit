// LootSystem.cs - weighted loot tables + drop-on-death + walk-over pickups.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyDungeonPixelPack
{
    /// <summary>
    /// Drops loot from a LootTableSO as walk-over pickups when this object's Health dies.
    /// </summary>
    public class LootDropper : MonoBehaviour
    {
        public LootTableSO table;

        void Start()
        {
            var h = GetComponent<Health>();
            if (h != null) h.onDeath.AddListener(DropNow);
        }

        public void DropNow()
        {
            if (table == null) return;
            foreach (var kv in table.Roll()) SpawnPickup(kv.Key, kv.Value);
        }

        void SpawnPickup(ItemSO item, int amount)
        {
            var go = new GameObject("Pickup_" + item.itemName);
            go.transform.position = transform.position + (Vector3)(UnityEngine.Random.insideUnitCircle * 0.4f);
            go.transform.localScale = Vector3.one * 0.5f;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = item.icon; sr.sortingOrder = 8;
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true; col.radius = 0.6f;
            var p = go.AddComponent<Pickup>();
            p.item = item; p.amount = amount;
        }
    }

    /// <summary>
    /// Walk-over item pickup: adds its ItemSO to the Player's InventorySystem on trigger contact.
    /// </summary>
    public class Pickup : MonoBehaviour
    {
        public ItemSO item;
        public int amount = 1;

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            var inv = other.GetComponent<InventorySystem>();
            if (inv != null && inv.Add(item, amount)) Destroy(gameObject);
        }
    }
}
