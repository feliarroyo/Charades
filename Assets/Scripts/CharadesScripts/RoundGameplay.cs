using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Localization.Settings;

/// <summary>
/// This class manages elements related to gameplay within a single round.
/// </summary>
public class RoundGameplay : MonoBehaviour
{
    private enum RoundState
    {
        Prompt,   // a prompt is on screen, waiting for an answer
        Feedback, // the result of the last answer is on screen
        Over      // time is up
    }

    // Tilt (device acceleration) values used by motion controls
    private const float
        ANSWER_TILT = 0.7f,       // tilting further than this answers (forward) or skips (backward)
        MAX_ANSWER_TILT = 0.9f,   // tilting further than this is ignored, as the device is likely lying flat
        MAX_SIDEWAYS_TILT = 0.3f, // tilting sideways further than this is ignored
        NEUTRAL_TILT = 0.5f;      // after an answer, the device must go back under this before answering again (avoids flickering)

    private const float CORRECT_TEXT_HIGHLIGHT_DURATION = 0.5f, TIME_UP_DURATION = 3f;

    public static RoundGameplay round;
    public SoundEffectPlayer correctSound, skipSound, timeUpSound;

    private Camera cam; // Camera's background color is changed depending on game status
    private TextMeshProUGUI mainText; // contains text used for prompts and game changes
    private TextMeshProUGUI hitsText; // contains text showing points obtained
    private Timer timer;
    private PromptPool prompts;
    private RoundState state;
    private bool waitingForNeutralTilt = false;
    private string correctString, skipString, timeOverString;

    public bool IsOver => state == RoundState.Over;

    void Start()
    {
        round = this;
        Config.GameplayConfig();
        Pause.isPaused = false;
        Score.ClearScore();
        cam = FindObjectOfType<Camera>();
        mainText = GameObject.Find("Prompt").GetComponent<TextMeshProUGUI>();
        hitsText = GameObject.Find("Points").GetComponent<TextMeshProUGUI>();
        timer = GameObject.Find("Time").GetComponent<Timer>();
        timer.SetTime(Settings.RoundDuration);
        prompts = Competition.GetPromptPool();
        InitializeLocalizeStrings();
        ShowNewPrompt();
    }

    private void InitializeLocalizeStrings()
    {
        switch (LocalizationSettings.SelectedLocale.Identifier.Code)
        {
            case "es":
                correctString = Const.CORRECT;
                skipString = Const.SKIP;
                timeOverString = Const.TIME_OVER;
                break;
            case "en":
            default:
                correctString = Const.CORRECT_EN;
                skipString = Const.SKIP_EN;
                timeOverString = Const.TIME_OVER_EN;
                break;
        }
    }

    void Update()
    {
        if (Pause.isPaused || state == RoundState.Over)
            return;
        if (timer.TimeIsUp())
        {
            StartCoroutine(EndRound());
            return;
        }

        // Windows/Editor controls
#if UNITY_EDITOR || UNITY_STANDALONE_WIN
        if (Input.GetButtonDown("Pass"))
            AnswerPrompt(true);
        else if (Input.GetButtonDown("Fail"))
            AnswerPrompt(false);
#endif

        // Android controls
#if UNITY_ANDROID
        if (Settings.UseMotionControls)
            CheckInclination();
#endif
    }

    /// <summary>
    /// Checks how tilted is the device, and answers/skips the prompt at certain values.
    /// </summary>
    private void CheckInclination()
    {
        Vector3 tilting = Input.acceleration;
        if (waitingForNeutralTilt)
        {
            if (Mathf.Abs(tilting.z) < NEUTRAL_TILT)
                waitingForNeutralTilt = false;
            return;
        }
        if (Mathf.Abs(tilting.x) > MAX_SIDEWAYS_TILT || Mathf.Abs(tilting.z) > MAX_ANSWER_TILT)
            return;
        if (tilting.z > ANSWER_TILT)
            AnswerPrompt(true);
        else if (tilting.z < -ANSWER_TILT)
            AnswerPrompt(false);
    }

    /// <summary>
    /// Answers the prompt on screen, giving a point if needed. Does nothing if there's no prompt to answer.
    /// </summary>
    /// <param name="givePoint">Determines if a point should be assigned to the score or not.</param>
    public void AnswerPrompt(bool givePoint)
    {
        if (state != RoundState.Prompt || Pause.isPaused)
            return;
        state = RoundState.Feedback;
        waitingForNeutralTilt = true;
        if (givePoint)
            IncreaseScore();
        StartCoroutine(ShowFeedback(givePoint));
    }

    /// <summary>
    /// Shows the result of the answer, and then a new prompt.
    /// </summary>
    private IEnumerator ShowFeedback(bool givePoint)
    {
        RecordAnswer(givePoint);
        if (givePoint)
            SetScreen(Color.green, correctString, correctSound);
        else
            SetScreen(Color.red, skipString, skipSound);
        yield return new WaitForSeconds(CORRECT_TEXT_HIGHLIGHT_DURATION);
        hitsText.color = Color.white;
        yield return new WaitForSeconds(Settings.AnswerWaitDuration - CORRECT_TEXT_HIGHLIGHT_DURATION);
        ShowNewPrompt();
    }

    /// <summary>
    /// Defines what to show on screen, including background color, main text, and sound to play if any.
    /// </summary>
    /// <param name="bgColor">Color to set on the background of the camera.</param>
    /// <param name="text">Text to display in the center of the screen.</param>
    /// <param name="sound">Sound to play, can be omitted if no sound will play.</param>
    private void SetScreen(Color bgColor, string text, SoundEffectPlayer sound = null)
    {
        cam.backgroundColor = bgColor;
        mainText.text = text;
        if (sound != null)
            sound.PlayClip();
    }

    /// <summary>
    /// Registers the prompt on screen to show in results, and removes it from the prompt pool, to avoid repeating prompts whenever possible.
    /// </summary>
    /// <param name="wasAnswered">Indicates if the answer is registered as answered or skipped.</param>
    private void RecordAnswer(bool wasAnswered)
    {
        Score.answers.Add((prompts.Current, wasAnswered));
        prompts.ConsumeCurrent();
    }

    private void ShowNewPrompt()
    {
        if (state == RoundState.Over)
            return;
        state = RoundState.Prompt;
        SetScreen(Const.DefaultBGColor, prompts.Next());
    }

    /// <summary>
    /// Increases round score by 1, showing it in the screen counter.
    /// </summary>
    private void IncreaseScore()
    {
        Score.score++;
        hitsText.color = Const.CorrectTextColor;
        hitsText.text = Score.GetScoreText();
    }

    private IEnumerator EndRound()
    {
        HideButtons();
        if (state == RoundState.Prompt)
            RecordAnswer(false);
        state = RoundState.Over;
        SetScreen(Color.magenta, timeOverString, timeUpSound);
        yield return new WaitForSeconds(TIME_UP_DURATION);
        SceneManager.LoadScene(Const.SCENE_ROUNDRESULTS);
    }

    /// <summary>
    /// Disables buttons shown on-screen.
    /// </summary>
    private void HideButtons()
    {
        foreach (GameObject go in GameObject.FindGameObjectsWithTag("Button"))
        {
            go.SetActive(false);
        }
    }
}
