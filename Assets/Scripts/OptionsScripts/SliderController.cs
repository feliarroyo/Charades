using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Connects an options slider to the setting it changes, showing its value in a label if there is one.
/// </summary>
public class SliderController : MonoBehaviour
{
    public enum Setting { MusicVolume, SoundVolume, RoundDuration, AnswerWaitDuration, MashUpRoundCount }

    public Setting setting;
    public Slider slider = null;
    public TextMeshProUGUI text = null; // TMPro that shows value, if needed

    void Start()
    {
        slider.value = GetSetting();
        RefreshLabel();
    }

    public void SetValue(){
        switch (setting){
            case Setting.MusicVolume: Settings.MusicVolume = slider.value; break;
            case Setting.SoundVolume: Settings.SoundVolume = slider.value; break;
            case Setting.RoundDuration: Settings.RoundDuration = (int) slider.value; break;
            case Setting.AnswerWaitDuration: Settings.AnswerWaitDuration = slider.value; break;
            case Setting.MashUpRoundCount: Settings.MashUpRoundCount = (int) slider.value; break;
        }
        RefreshLabel();
    }

    public void IncreaseValue(){
        slider.value++;
    }

    public void IncreaseValueFloat(){
        slider.value += 0.1f;
    }

    public void DecreaseValue(){
        slider.value--;
    }

    public void DecreaseValueFloat(){
        slider.value -= 0.1f;
    }

    private float GetSetting()
    {
        return setting switch
        {
            Setting.MusicVolume => Settings.MusicVolume,
            Setting.SoundVolume => Settings.SoundVolume,
            Setting.RoundDuration => Settings.RoundDuration,
            Setting.AnswerWaitDuration => Settings.AnswerWaitDuration,
            _ => Settings.MashUpRoundCount,
        };
    }

    private void RefreshLabel()
    {
        if (text != null)
            text.text = (Mathf.Round(slider.value * 10.0f) * 0.1f).ToString();
    }
}
