using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections;

public class TeamSelector : MonoBehaviour
{
    private static readonly string[] labels = { "Sí", "No", "Enabled", "Disabled" };

    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI textSpace;
    [SerializeField] private Image buttonImage;
    [SerializeField] private Sprite[] buttonSprites;
    [SerializeField] private GameObject[] teamSpaces;

    [Header("Localization")]
    [SerializeField] private LocalizedString localizedLabel;

    private void OnEnable()
    {
        // Subscribe
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        localizedLabel.StringChanged += UpdateText;

        // Force update
        StartCoroutine(DelayedRefresh());
    }

    private IEnumerator DelayedRefresh()
    {
        yield return null; // wait 1 frame

        localizedLabel.RefreshString();
        ShowTeamsUI(Settings.TeamsEnabled);
    }

    private void OnDisable()
    {
        // Unsubscribe
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        localizedLabel.StringChanged -= UpdateText;
    }

    private void Start()
    {
        ShowTeamsUI(Settings.TeamsEnabled);
    }

    private void UpdateText(string value)
    {
        textSpace.text = value;
    }

    private void OnLocaleChanged(Locale _)
    {
        ShowTeamsUI(Settings.TeamsEnabled);
    }

    private void UpdateLabel(string label)
    {
        localizedLabel.Arguments = new object[] { label };
        localizedLabel.RefreshString();
    }

    public void ChangeTeams()
    {
        Settings.TeamCount = Settings.TeamsEnabled ? 1 : 2;
        ShowTeamsUI(Settings.TeamsEnabled);
    }

    private void ShowTeamsUI(bool enabled)
    {
        if (Const.EnglishLocaleActive())
            UpdateLabel(enabled ? labels[2] : labels[3]);
        else
            UpdateLabel(enabled ? labels[0] : labels[1]);

        buttonImage.sprite = buttonSprites[enabled ? 0 : 1];

        foreach (var go in teamSpaces)
            go.SetActive(enabled);

        ChangeTextColor();
    }

    public void ChangeTextColor()
    {
        textSpace.color = (Settings.TeamsEnabled)
            ? Const.TeamsEnabledTextColor
            : Const.TeamsDisabledTextColor;
    }
}