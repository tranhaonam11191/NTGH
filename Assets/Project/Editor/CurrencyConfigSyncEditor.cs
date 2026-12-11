using System.Collections.Generic;
using NTGH.Boosters;
using NTGH.Economy;
using NTGH.Teammates;
using NTGH.UI;
using UnityEditor;
using UnityEngine;

namespace NTGH.Editor
{
    public static class CurrencyConfigSyncEditor
    {
        [MenuItem("NTGH/Economy/Reload CurrencyConfig.json")]
        public static void ReloadConfig()
        {
            CurrencyConfig.Reload();
            CurrencyConfigData data = CurrencyConfig.Data;
            if (data == null)
            {
                Debug.LogWarning("[CurrencyConfigSyncEditor] CurrencyConfig.json could not be loaded.");
                return;
            }

            Debug.Log($"[CurrencyConfigSyncEditor] Reloaded CurrencyConfig.json (v{data.version}): {data.rules?.Count ?? 0} rules, {data.items?.Count ?? 0} items.");
        }

        [MenuItem("NTGH/Economy/Sync ScriptableObjects From CurrencyConfig.json")]
        public static void SyncScriptableObjects()
        {
            CurrencyConfig.Reload();
            CurrencyConfigData data = CurrencyConfig.Data;
            if (data == null)
            {
                Debug.LogError("[CurrencyConfigSyncEditor] CurrencyConfig.json not found or invalid.");
                return;
            }

            int updatedAssets = 0;

            // 1. Boosters
            string[] boosterGuids = AssetDatabase.FindAssets("t:BoosterDatabaseSO");
            foreach (string guid in boosterGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                BoosterDatabaseSO db = AssetDatabase.LoadAssetAtPath<BoosterDatabaseSO>(path);
                if (db == null || db.Boosters == null) continue;

                bool changed = false;
                foreach (BoosterConfig b in db.Boosters)
                {
                    if (b == null) continue;
                    if (CurrencyConfig.TryGetItem(b.id, out CurrencyItemEntry entry))
                    {
                        if (entry.priceGold > 0 && b.pricePack1 != entry.priceGold)
                        {
                            b.pricePack1 = entry.priceGold;
                            changed = true;
                        }
                        if (entry.pack3Gold > 0 && b.pricePack3 != entry.pack3Gold)
                        {
                            b.pricePack3 = entry.pack3Gold;
                            changed = true;
                        }
                    }
                }

                if (changed)
                {
                    EditorUtility.SetDirty(db);
                    updatedAssets++;
                }
            }

            // 2. Shop teammate cards (story cards are never sold)
            string[] cardGuids = AssetDatabase.FindAssets("t:CharacterData");
            foreach (string guid in cardGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                CharacterData card = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                if (card == null || !card.IsShopCard) continue;
                if (!CurrencyConfig.TryGetItem(card.Id, out CurrencyItemEntry entry)) continue;

                SerializedObject so = new SerializedObject(card);
                bool changed = false;

                SerializedProperty priceProp = so.FindProperty("m_priceGold");
                if (priceProp != null && priceProp.intValue != entry.priceGold)
                {
                    priceProp.intValue = entry.priceGold;
                    changed = true;
                }

                SerializedProperty adsProp = so.FindProperty("m_adsRequired");
                if (adsProp != null && adsProp.intValue != Mathf.Max(1, entry.adsRequired))
                {
                    adsProp.intValue = Mathf.Max(1, entry.adsRequired);
                    changed = true;
                }

                if (System.Enum.TryParse(entry.unlockMethod, true, out CustomizeUnlockMethod method))
                {
                    SerializedProperty methodProp = so.FindProperty("m_unlockMethod");
                    if (methodProp != null && methodProp.enumValueIndex != (int)method)
                    {
                        methodProp.enumValueIndex = (int)method;
                        changed = true;
                    }
                }

                if (changed)
                {
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(card);
                    updatedAssets++;
                }
            }

            // 3. Outfits
            string[] outfitGuids = AssetDatabase.FindAssets("t:OutfitData");
            foreach (string guid in outfitGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                OutfitData outfit = AssetDatabase.LoadAssetAtPath<OutfitData>(path);
                if (outfit == null) continue;

                if (CurrencyConfig.TryGetItem(outfit.OutfitId, out CurrencyItemEntry entry))
                {
                    SerializedObject so = new SerializedObject(outfit);
                    bool changed = false;

                    SerializedProperty priceProp = so.FindProperty("m_priceGold");
                    if (priceProp != null && priceProp.intValue != entry.priceGold)
                    {
                        priceProp.intValue = entry.priceGold;
                        changed = true;
                    }

                    SerializedProperty adsProp = so.FindProperty("m_adsRequired");
                    if (adsProp != null && adsProp.intValue != Mathf.Max(1, entry.adsRequired))
                    {
                        adsProp.intValue = Mathf.Max(1, entry.adsRequired);
                        changed = true;
                    }

                    if (System.Enum.TryParse(entry.unlockMethod, true, out CustomizeUnlockMethod method))
                    {
                        SerializedProperty methodProp = so.FindProperty("m_unlockMethod");
                        if (methodProp != null && methodProp.enumValueIndex != (int)method)
                        {
                            methodProp.enumValueIndex = (int)method;
                            changed = true;
                        }
                    }

                    if (!string.IsNullOrEmpty(entry.subtitle))
                    {
                        SerializedProperty rankProp = so.FindProperty("m_rankTitle");
                        if (rankProp != null && rankProp.stringValue != entry.subtitle)
                        {
                            rankProp.stringValue = entry.subtitle;
                            changed = true;
                        }
                    }

                    if (changed)
                    {
                        so.ApplyModifiedPropertiesWithoutUndo();
                        EditorUtility.SetDirty(outfit);
                        updatedAssets++;
                    }
                }
            }

            // 4. ItemCatalogSO
            string[] catalogGuids = AssetDatabase.FindAssets("t:ItemCatalogSO");
            foreach (string guid in catalogGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                ItemCatalogSO catalog = AssetDatabase.LoadAssetAtPath<ItemCatalogSO>(path);
                if (catalog == null) continue;

                SerializedObject so = new SerializedObject(catalog);
                SerializedProperty itemsProp = so.FindProperty("m_items");
                if (itemsProp == null || !itemsProp.isArray) continue;

                bool changed = false;
                for (int i = 0; i < itemsProp.arraySize; i++)
                {
                    SerializedProperty elem = itemsProp.GetArrayElementAtIndex(i);
                    string id = elem.FindPropertyRelative("m_id")?.stringValue;
                    if (string.IsNullOrEmpty(id) || !CurrencyConfig.TryGetItem(id, out CurrencyItemEntry entry))
                        continue;

                    SerializedProperty priceProp = elem.FindPropertyRelative("m_priceGold");
                    if (priceProp != null && priceProp.intValue != entry.priceGold)
                    {
                        priceProp.intValue = entry.priceGold;
                        changed = true;
                    }

                    SerializedProperty adsProp = elem.FindPropertyRelative("m_adsRequired");
                    if (adsProp != null && adsProp.intValue != Mathf.Max(1, entry.adsRequired))
                    {
                        adsProp.intValue = Mathf.Max(1, entry.adsRequired);
                        changed = true;
                    }

                    if (System.Enum.TryParse(entry.unlockMethod, true, out CustomizeUnlockMethod method))
                    {
                        SerializedProperty methodProp = elem.FindPropertyRelative("m_unlockMethod");
                        if (methodProp != null && methodProp.enumValueIndex != (int)method)
                        {
                            methodProp.enumValueIndex = (int)method;
                            changed = true;
                        }
                    }
                }

                if (changed)
                {
                    so.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(catalog);
                    updatedAssets++;
                }
            }

            // 5. Weapons (CreateItemReward)
            string[] rewardGuids = AssetDatabase.FindAssets("t:CreateItemReward");
            foreach (string guid in rewardGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                CreateItemReward reward = AssetDatabase.LoadAssetAtPath<CreateItemReward>(path);
                if (reward == null || reward.ItemReward == null) continue;

                if (CurrencyConfig.TryGetItem(reward.ItemReward.ID, out CurrencyItemEntry entry))
                {
                    if (reward.ItemReward.Price != entry.priceGold)
                    {
                        reward.ItemReward.Price = entry.priceGold;
                        EditorUtility.SetDirty(reward);
                        updatedAssets++;
                    }
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[CurrencyConfigSyncEditor] Synced {updatedAssets} ScriptableObject assets from CurrencyConfig.json.");
        }
    }
}
