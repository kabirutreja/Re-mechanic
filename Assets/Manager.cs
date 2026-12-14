using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Manager : MonoBehaviour
{
    
    
    public static Manager instance;
    bool changing = false;
    public TMP_Text clicksTotal;
    public TMP_Text cpsText;
    public GameObject storego;
    public GameObject gamego;
    public Button upgradeButton;
    public TMP_Text upgradeCostText;
    [Header("Upgrade Settings")]
    public float baseCost = 10f;
    public float costMultiplier = 1.15f;
    public float baseCPSGain = 1f;
    public float diminishingFactor = 0.1f; 
    public Animator shorttrans;

    float totalClicks;
    float clickspersecond = 0f;
    int upgradeLevel = 0;
    float upgradeCost;
    bool Store = false;
    public ringclick ringclickScript; 
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    void Start()
    {
        totalClicks = PlayerPrefs.GetFloat("SavedCookies", 0f);
        clickspersecond = PlayerPrefs.GetFloat("CPS", 0f);
        upgradeLevel = PlayerPrefs.GetInt("UpgradeLevel", 0);
        //upgradeCost = PlayerPrefs.GetFloat("UpgradeCost", 10f);
        CalculateCost();
        storego.SetActive(false);
        gamego.SetActive(true);
        UI();
        //Reset();
    }
    void Reset()
    {
        
            PlayerPrefs.DeleteAll();
            totalClicks = 0f;
            clickspersecond = 0f;
            upgradeLevel = 0;
            CalculateCost();
            UI();
        
    }
    //skills node
    public bool CanAfford(float amount)
    {
        return totalClicks >= amount;
    }
    public void SpendClicks(float amount)
    {
        
            totalClicks -= amount;
            PlayerPrefs.SetFloat("SavedCookies", totalClicks);
            UI();
            SaveGame();
        
    }
    public void AddClicks()
    {
        ringclickScript.Ring(); 
        totalClicks++;
        //clicksTotal.text = totalClicks.ToString("0");
        UI();
        SaveGame();
        PlayerPrefs.SetFloat("SavedCookies", totalClicks);
    }

    // Update is called once per frame
    public void UpgradeClickAuto()
    {
        if (totalClicks >= upgradeCost)
        {
            totalClicks -= upgradeCost;
            PlayerPrefs.SetFloat("SavedCookies", totalClicks);

            float cpsToAdd = baseCPSGain/(1f + upgradeLevel * diminishingFactor);
            clickspersecond += cpsToAdd;
            upgradeLevel++;
            CalculateCost();
            UI();
            SaveGame();
        }
    }
    private void CalculateCost()
    {
        upgradeCost = Mathf.Round(baseCost * Mathf.Pow(costMultiplier, upgradeLevel));
    }
    void Update()
    {
        if(clickspersecond > 0f)
        {
            totalClicks += clickspersecond * Time.deltaTime;
            PlayerPrefs.SetFloat("SavedCookies", totalClicks);
            UI();
        }
        if(Input.GetKeyDown(KeyCode.S))
        {
            if(!changing)
            {
                StartCoroutine(LoadLevel());
            }
        }
    }
    public void Juiceify()
    {
        if(!changing)
        {
            StartCoroutine(LoadLevel());
        }
        
    }
    IEnumerator LoadLevel()
    {
        changing = true;
        shorttrans.SetTrigger("end");
        yield return new WaitForSeconds(1f);
        
        Store = !Store;
            storego.SetActive(Store);
            gamego.SetActive(!Store);
            yield return new WaitForSeconds(1f);
            changing = false;
        
    }
    private void UI()
    {
        clicksTotal.text = Mathf.FloorToInt(totalClicks).ToString();
        cpsText.text = clickspersecond.ToString("0.0") + " C/S";
        float nextCPSGain = baseCPSGain / (1f + upgradeLevel * diminishingFactor);
        upgradeCostText.text = $"Cost: {upgradeCost:0}\n (+{nextCPSGain:0.00} C/S)";
        upgradeButton.interactable = (totalClicks >= upgradeCost);
    }
    private void SaveGame()
    {
        PlayerPrefs.SetFloat("SavedCookies", totalClicks);
        PlayerPrefs.SetFloat("CPS", clickspersecond);
        PlayerPrefs.SetInt("UpgradeLevel", upgradeLevel);
        //PlayerPrefs.SetFloat("UpgradeCost", upgradeCost);
        PlayerPrefs.Save();
    }
    private void OnApplicationQuit()
    {
        SaveGame();
    }
}
