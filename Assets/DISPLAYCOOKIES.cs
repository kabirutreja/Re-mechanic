using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DISPLAYCOOKIES : MonoBehaviour
{
    private TMP_Text textComponent;
    void Start()
    {
        textComponent = GetComponent<TMP_Text>();
        
    }
    void Update()
    {
        float savedCookies = PlayerPrefs.GetFloat("SavedCookies", 0f);
        textComponent.text = "Cookies: " + savedCookies.ToString("F0"); 
    }
}
