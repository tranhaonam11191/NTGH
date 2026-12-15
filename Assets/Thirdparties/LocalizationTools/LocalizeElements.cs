using UnityEngine;

/// <summary>
/// Base for components that show localized content. Refreshes on enable and
/// whenever <see cref="Localizes.OnLanguageChanged"/> fires, so no scene scan is needed.
/// </summary>
public class LocalizeElements : MonoBehaviour
{
    protected virtual void OnEnable()
    {
        Localizes.OnLanguageChanged += Refresh;
        Refresh();
    }

    protected virtual void OnDisable()
    {
        Localizes.OnLanguageChanged -= Refresh;
    }

    public virtual void Refresh()
    {
    }

    /// <summary>
    /// Removes the localizers under a copy of a template whose texts code sets itself, so a language change
    /// does not write the template's text back over them.
    /// </summary>
    public static void StripFrom(GameObject root)
    {
        if (root == null) return;
        foreach (var localized in root.GetComponentsInChildren<LocalizeElements>(true)) DestroyImmediate(localized);
    }
}
