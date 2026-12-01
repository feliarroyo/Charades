using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Remembers the vertical scroll position of a scroll view between visits to its scene.
/// </summary>
public class ScrollViewController : MonoBehaviour
{
    public ScrollRect scrollRect;
    private float lastPosition;
    private string prefKey;

    void Awake()
    {
        // One key per scene and object, so different scroll views don't overwrite each other's position.
        prefKey = $"scroll_{SceneManager.GetActiveScene().name}_{gameObject.name}";
    }

    void OnEnable()
    {
        scrollRect.onValueChanged.AddListener(OnScroll);
    }

    void Start()
    {
        lastPosition = PlayerPrefs.GetFloat(prefKey, 1f); // 1 = top of the list
        scrollRect.verticalNormalizedPosition = lastPosition;
    }

    private void OnScroll(Vector2 value)
    {
        lastPosition = value.y; // only cached here; saved once when leaving, instead of on every scroll event
    }

    void OnDisable()
    {
        scrollRect.onValueChanged.RemoveListener(OnScroll);
        PlayerPrefs.SetFloat(prefKey, lastPosition);
    }
}
