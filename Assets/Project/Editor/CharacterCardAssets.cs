using UnityEditor;
using UnityEngine;

namespace NTGH.EditorTools
{
    /// <summary>
    /// Finds or creates the CharacterData assets that carry a teammate card (the old TeammateCardSO assets
    /// were merged into CharacterData). Legacy card names such as "Card_ADung" map to the asset "ADung".
    /// </summary>
    public static class CharacterCardAssets
    {
        public const string DefaultFolder = "Assets/Project/Scenes/Data/Character/DauBu";
        const string LegacyPrefix = "Card_";

        public static string StripLegacyPrefix(string name)
        {
            if (string.IsNullOrEmpty(name)) return name;
            return name.StartsWith(LegacyPrefix) ? name.Substring(LegacyPrefix.Length) : name;
        }

        /// <summary>The card-carrying CharacterData with this card Id, or null.</summary>
        public static CharacterData FindById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (string guid in AssetDatabase.FindAssets("t:CharacterData"))
            {
                var data = AssetDatabase.LoadAssetAtPath<CharacterData>(AssetDatabase.GUIDToAssetPath(guid));
                if (data != null && data.IsTeammateCard && data.Id == id) return data;
            }
            return null;
        }

        /// <summary>The card-carrying CharacterData named like the card ("Card_ADung" or "ADung"), or null.</summary>
        public static CharacterData FindByName(string cardName)
        {
            string name = StripLegacyPrefix(cardName);
            if (string.IsNullOrEmpty(name)) return null;

            CharacterData fallback = null;
            foreach (string guid in AssetDatabase.FindAssets($"{name} t:CharacterData"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileNameWithoutExtension(path) != name) continue;
                var data = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
                if (data == null) continue;
                if (data.IsTeammateCard) return data;
                if (fallback == null) fallback = data;
            }
            return fallback;
        }

        /// <summary>Finds the card's CharacterData by Id, then by name; creates it in <see cref="DefaultFolder"/> when missing.</summary>
        public static CharacterData GetOrCreate(string cardName, string id, string displayName)
        {
            var data = FindById(id) ?? FindByName(cardName);
            if (data != null) return data;

            if (!AssetDatabase.IsValidFolder(DefaultFolder))
            {
                Debug.LogError($"[CharacterCardAssets] Missing folder {DefaultFolder}.");
                return null;
            }

            data = ScriptableObject.CreateInstance<CharacterData>();
            data.Character = new Character { Name = displayName, health = 100 };
            AssetDatabase.CreateAsset(data, $"{DefaultFolder}/{StripLegacyPrefix(cardName)}.asset");
            return data;
        }
    }
}
