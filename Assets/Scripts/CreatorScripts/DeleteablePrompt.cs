using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DeleteablePrompt : MonoBehaviour
{
    public TextMeshProUGUI prompt;
    public GameObject cross;

    public void SetValue(string value){
        prompt.text = value;
    }
    public void RemovePrompt(){
        CategoryCreator.creator.RemoveQuestion(prompt.text);
        Destroy(gameObject);
    }

    public void EnableDeleting(bool canDelete){
        cross.SetActive(canDelete);
    }
}
