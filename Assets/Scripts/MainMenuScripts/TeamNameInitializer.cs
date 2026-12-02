using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_InputField))]
public class TeamNameInitializer : MonoBehaviour
{
    [SerializeField] private int teamIndex; // starting at 1

    // Start is called before the first frame update
    void Start()
    {
        string teamName = Settings.GetTeamName(teamIndex - 1);
        if (!string.IsNullOrEmpty(teamName))
        {
            GetComponent<TMP_InputField>().text = teamName;
        }
    }
}
