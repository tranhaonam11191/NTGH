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
}
