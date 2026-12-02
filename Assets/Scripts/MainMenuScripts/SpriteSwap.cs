using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

/// <summary>
/// Swaps an Image's sprite according to the selected locale.
///
/// Why not GameObjectLocalizer / LocalizedSprite: Unity Localization owns the assets it
/// loads and releases ALL of them on every locale change (LocalizedDatabase.OnLocaleChanged
/// -> AssetTable.ReleaseAssets), before the new locale's asset has loaded. The sprite on
/// screen gets destroyed for a moment (black frame), or for good (blank/white image).
///
/// Here we only use Localization to look up which asset each locale uses (its GUID), and
/// load it ourselves through Addressables so we own the reference. Every locale's variant
/// is preloaded and kept until this object is destroyed, so a language change is just a
/// sprite assignment in the same frame. The image is never cleared.
/// </summary>
[RequireComponent(typeof(Image))]
public class SpriteSwap : MonoBehaviour
{
    public LocalizedSprite localizedSprite;

    private Image image;
    private readonly Dictionary<Locale, AsyncOperationHandle<Sprite>> variants =
        new Dictionary<Locale, AsyncOperationHandle<Sprite>>();
    private bool destroyed;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    void OnEnable()
    {
        if (localizedSprite == null || localizedSprite.IsEmpty)
            return;

        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        StartCoroutine(Initialize());
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    void OnDestroy()
    {
        destroyed = true;
        foreach (var handle in variants.Values)
        {
            if (handle.IsValid())
                Addressables.Release(handle);
        }
        variants.Clear();
    }

    IEnumerator Initialize()
    {
        var init = LocalizationSettings.InitializationOperation;
        if (!init.IsDone)
            yield return init;

        // Preload every language so later swaps are instant.
        foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
        {
            if (!variants.ContainsKey(locale))
                yield return LoadVariant(locale);
        }

        // Use the current value: the locale may have changed while we waited.
        OnLocaleChanged(LocalizationSettings.SelectedLocale);
    }

    /// <summary>
    /// Looks up the asset GUID for the locale and loads it with our own Addressables handle.
    /// </summary>
    IEnumerator LoadVariant(Locale locale)
    {
        var entryOp = LocalizationSettings.AssetDatabase.GetTableEntryAsync(
            localizedSprite.TableReference, localizedSprite.TableEntryReference, locale);
        Addressables.ResourceManager.Acquire(entryOp);
        if (!entryOp.IsDone)
            yield return entryOp;

        string guid = null;
        if (entryOp.Status == AsyncOperationStatus.Succeeded && entryOp.Result.Entry != null)
            guid = entryOp.Result.Entry.Guid;
        Addressables.Release(entryOp);

        if (destroyed || variants.ContainsKey(locale) || string.IsNullOrEmpty(guid))
            yield break;

        var handle = Addressables.LoadAssetAsync<Sprite>(guid);
        variants[locale] = handle;
        if (!handle.IsDone)
            yield return handle;
    }

    void OnLocaleChanged(Locale locale)
    {
        if (locale == null || destroyed)
            return;

        if (variants.TryGetValue(locale, out var handle))
        {
            if (handle.IsDone)
                Apply(handle);
            else
                handle.Completed += h => ApplyIfCurrent(h, locale);
            return;
        }

        // Not loaded yet (e.g. change while preloading): load it, then apply if still selected.
        if (isActiveAndEnabled)
            StartCoroutine(LoadAndApply(locale));
    }

    IEnumerator LoadAndApply(Locale locale)
    {
        yield return LoadVariant(locale);
        if (variants.TryGetValue(locale, out var handle))
            ApplyIfCurrent(handle, locale);
    }

    void ApplyIfCurrent(AsyncOperationHandle<Sprite> handle, Locale locale)
    {
        if (!destroyed && LocalizationSettings.SelectedLocale == locale)
            Apply(handle);
    }

    void Apply(AsyncOperationHandle<Sprite> handle)
    {
        if (handle.Status == AsyncOperationStatus.Succeeded && handle.Result != null && image.sprite != handle.Result)
            image.sprite = handle.Result;
    }
}
