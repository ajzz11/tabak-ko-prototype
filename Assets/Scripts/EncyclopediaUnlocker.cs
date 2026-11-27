using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EncyclopediaUnlocker : MonoBehaviour
{
    [Header("Entry ID from EncyclopediaDatabase")]
    public string entryId = "npc_local_pagkamoot";

    [Header("Unlock Condition")]
    public bool requireEKey = true;

    private bool playerInRange;
    private bool unlocked;

    void Update()
    {
        if (unlocked || !playerInRange) return;

        if (requireEKey && Input.GetKeyDown(KeyCode.E))
        {
            UnlockNow();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;
        if (!requireEKey && !unlocked)
        {
            UnlockNow();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    public void UnlockNow()
    {
        if (unlocked) return;
        unlocked = true;

        if (EncyclopediaDatabase.Instance != null)
        {
            EncyclopediaDatabase.Instance.UnlockEntry(entryId);
        }
    }
}