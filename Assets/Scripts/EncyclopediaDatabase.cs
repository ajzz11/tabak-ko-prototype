using System;
using System.Collections.Generic;
using UnityEngine;

public enum EncyclopediaCategory
{
    Characters,
    Locations,
    Artifacts,
    Legends,
    Items
}

[Serializable]
public class EncyclopediaEntry
{
    public string id;
    public string entryName;
    public EncyclopediaCategory category;
    [TextArea(3, 8)]
    public string fullDescription;
    public Sprite portraitSprite;      // Assign custom portrait/item art later
    public Sprite listIconSprite;      // Optional small thumbnail for the left list
    public bool startsUnlocked;

    [HideInInspector]
    public bool isUnlocked;
}

public class EncyclopediaDatabase : MonoBehaviour
{
    public static EncyclopediaDatabase Instance { get; private set; }

    [Header("Encyclopedia Entries (Pre-filled, Editable in Inspector)")]
    public List<EncyclopediaEntry> entries = new List<EncyclopediaEntry>();

    public event Action<EncyclopediaEntry> OnEntryUnlocked;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (entries.Count == 0)
        {
            PopulateDefaultEntries();
        }

        foreach (var entry in entries)
        {
            entry.isUnlocked = entry.startsUnlocked;
        }
    }

    void PopulateDefaultEntries()
    {
        entries.Add(new EncyclopediaEntry
        {
            id = "npc_local_pagkamoot",
            entryName = "Villager of Pagkamoot",
            category = EncyclopediaCategory.Characters,
            fullDescription = "A local resident of Pagkamoot who knows the old paths, whispered legends, and daily life of the settlement. Talking with townsfolk often reveals clues about sacred places and forgotten relics.",
            startsUnlocked = false
        });

        entries.Add(new EncyclopediaEntry
        {
            id = "daragang_magayon",
            entryName = "Daragang Magayon",
            category = EncyclopediaCategory.Characters,
            fullDescription = "A maiden from Albay celebrated in Bicolano folklore for her grace, kindness, and devotion to her people. Her story endures as a symbol of hope and the eternal beauty of Mayon.",
            startsUnlocked = false
        });

        entries.Add(new EncyclopediaEntry
        {
            id = "pagkamoot_settlement",
            entryName = "Pagkamoot",
            category = EncyclopediaCategory.Locations,
            fullDescription = "A quiet Bicolano settlement surrounded by lush hills and ancient stone paths, where traditions of craftsmanship and storytelling are passed from generation to generation.",
            startsUnlocked = true
        });

        entries.Add(new EncyclopediaEntry
        {
            id = "tabak_bolo",
            entryName = "Tabak (Bolo)",
            category = EncyclopediaCategory.Items,
            fullDescription = "A traditional hand-forged bolo crafted by the skilled bladesmiths of Tabaco, Albay. Balanced for both clearing dense foliage and defending against danger, the tabak is an emblem of resilience and Bicolano heritage.",
            startsUnlocked = false
        });

        entries.Add(new EncyclopediaEntry
        {
            id = "bicolano_pottery",
            entryName = "Bicolano Pottery",
            category = EncyclopediaCategory.Artifacts,
            fullDescription = "A traditional clay vessel shaped and etched with geometric patterns from Bicol, used for storing water, grains, and offerings in ancestral homes.",
            startsUnlocked = false
        });

        entries.Add(new EncyclopediaEntry
        {
            id = "legend_of_tabak_ko",
            entryName = "The Legend of Pagkamoot",
            category = EncyclopediaCategory.Legends,
            fullDescription = "An ancient tale passed down through Tabaco of courage, devotion, and a forged blade tied to the fate of the land.",
            startsUnlocked = false
        });
    }

    public void UnlockEntry(string id)
    {
        if (string.IsNullOrEmpty(id)) return;

        EncyclopediaEntry found = entries.Find(e => e.id == id);
        if (found != null && !found.isUnlocked)
        {
            found.isUnlocked = true;
            Debug.Log("Encyclopedia Unlocked: " + found.entryName);
            OnEntryUnlocked?.Invoke(found);
        }
    }

    public List<EncyclopediaEntry> GetEntriesByCategory(EncyclopediaCategory category)
    {
        return entries.FindAll(e => e.category == category);
    }
}