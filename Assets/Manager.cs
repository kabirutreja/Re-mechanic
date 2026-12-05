using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Manager : MonoBehaviour
{
    //Change the local point of totals
    public TMP_Text clicksTotal;
    float TotalClicks;
    bool Store = false;
    public GameObject storego;
    void Start()
    {
        // Loads the saved value, or defaults to 0 if it's the player's first time
        TotalClicks = PlayerPrefs.GetFloat("SavedCookies", 0f);
        clicksTotal.text = TotalClicks.ToString("0");
    }
    // Start is called before the first frame update
    public void AddClicks()
    {
        TotalClicks++;
        clicksTotal.text = TotalClicks.ToString("0");
        PlayerPrefs.SetFloat("SavedCookies", TotalClicks);
        PlayerPrefs.Save();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("s"))
        {
            if (Store)
            {
                storego.SetActive(true);
                Store = false;
            }
            else
            {
                storego.SetActive(false);
                Store = true;
            }

        }
    }
}
