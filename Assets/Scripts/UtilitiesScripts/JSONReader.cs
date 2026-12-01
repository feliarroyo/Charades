using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class JSONReader
{
    // obtains category data from a given JSON file
    public static Category GetCategory(TextAsset jsonFile){
        return JsonUtility.FromJson<Category>(jsonFile.text);
    }

    public static Category GetCategory(string jsonFile){
        return JsonUtility.FromJson<Category>(jsonFile);
    }
}
