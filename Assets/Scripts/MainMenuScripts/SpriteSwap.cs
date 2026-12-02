using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

/// <summary>
/// Swaps an Image's sprite according to the selected locale.
///
/// Replaces GameObjectLocalizer for sprites because that component releases the
/// handle of the sprite currently on screen before the new one has loaded, and lets
/// stale (superseded) loads still apply. When the old sprite's texture gets unloaded
/// in between, the image renders black for a frame or stays blank.
///
/// Here the displayed sprite's handle is kept alive until its replacement is
/// already assigned, superseded loads are ignored, and the sprite is never cleared.
/// </summary>
[RequireComponent(typeof(Image))]
public class SpriteSwap : MonoBehaviour
{
    public LocalizedSprite localizedSprite;

    private Image image;

    // Keeps the sprite currently shown loaded.
    private AsyncOperationHandle<Sprite> shownHandle;
    private Locale shownLocale;

    // In-flight load, if any.
    private AsyncOperationHandle<Sprite> pendingHandle;
    private Locale pendingLocale;
    private int requestVersion;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    void OnEnable()
    {
        if (localizedSprite == null || localizedSprite.IsEmpty)
            return;

        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        StartCoroutine(InitialRefresh());
    }

    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        CancelPending();
    }

    void OnDestroy()
    {
        CancelPending();
        ReleaseHandle(ref shownHandle);
        shownLocale = null;
    }

    IEnumerator InitialRefresh()
    {
        var localeOp = LocalizationSettings.SelectedLocaleAsync;
        if (!localeOp.IsDone)
            yield return localeOp;

        // Use the current value rather than localeOp.Result: the locale may have been
        // changed (e.g. restored from settings) while we were waiting.
        OnLocaleChanged(LocalizationSettings.SelectedLocale);
    }

    void OnLocaleChanged(Locale locale)
    {
        if (locale == null)
            return;

        // Already shown or already loading this locale.
        if (pendingHandle.IsValid())
        {
            if (pendingLocale == locale)
                return;
        }
        else if (shownLocale == locale)
        {
            return;
        }

        CancelPending();

        var handle = LocalizationSettings.AssetDatabase.GetLocalizedAssetAsync<Sprite>(
            localizedSprite.TableReference, localizedSprite.TableEntryReference, locale);
        Addressables.ResourceManager.Acquire(handle);

        pendingHandle = handle;
        pendingLocale = locale;
        int version = ++requestVersion;

        if (handle.IsDone)
            OnLoaded(handle, version);
        else
            handle.Completed += h => OnLoaded(h, version);
    }

    void OnLoaded(AsyncOperationHandle<Sprite> handle, int version)
    {
        // Superseded or cancelled: CancelPending already released it.
        if (version != requestVersion || this == null)
            return;

        if (handle.Status == AsyncOperationStatus.Succeeded && handle.Result != null)
        {
            // Assign the new sprite first, then let go of the old one.
            image.sprite = handle.Result;

            ReleaseHandle(ref shownHandle);
            shownHandle = handle;
            shownLocale = pendingLocale;
        }
        else
        {
            // Keep whatever is currently shown instead of leaving a blank spot.
            ReleaseHandle(ref handle);
        }

        pendingHandle = default;
        pendingLocale = null;
    }

    void CancelPending()
    {
        requestVersion++;
        ReleaseHandle(ref pendingHandle);
        pendingLocale = null;
    }

    static void ReleaseHandle(ref AsyncOperationHandle<Sprite> handle)
    {
        if (handle.IsValid())
            Addressables.Release(handle);
        handle = default;
    }
}
