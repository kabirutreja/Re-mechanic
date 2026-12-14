using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;

public class SkillNode : MonoBehaviour
{
    [Header("Node details")]
    public string nodeID = "Skill_1";
    public float unlockCost = 50f;
    [Header("Dot sprites")]
    public Sprite dotSprite;
    public Sprite unlockedSprite;
    public Image dotImage;
    public GameObject[] objectsToActivate;
    public TMP_Text costText;//to be implemented for show
    private bool isUnlocked = false;
    private Button nodeButton;
    public UnityEvent onNodeUnlocked;


    // Start is called before the first frame update
    void Start()
    {
        nodeButton = GetComponent<Button>();
        foreach(GameObject obj in objectsToActivate)
        {
            if (obj!=null)
            {
                obj.SetActive(false);
            }
        }
            if (PlayerPrefs.GetInt("Node_" + nodeID, 0) == 1)
            {
               //Already purchased
               ApplyUnlocked();
            }
            else
            {
                ApplyLocked();
            }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!isUnlocked)
        {
            if (Manager.instance.CanAfford(unlockCost))
            {
                nodeButton.interactable = true;
            }
            else
            {
                nodeButton.interactable = false;
            }
        }
    }
    public void UnlockNode()
    {
        if (!isUnlocked && Manager.instance.CanAfford(unlockCost))
        {
            Manager.instance.SpendClicks(unlockCost);
            isUnlocked = true;
            ApplyUnlocked();
            //onNodeUnlocked.Invoke();
            PlayerPrefs.SetInt("Node_" + nodeID, 1);
            PlayerPrefs.Save();
        }
    }
    private void ApplyUnlocked()
    {
        isUnlocked = true;
        dotImage.sprite = unlockedSprite;
        foreach (GameObject obj in objectsToActivate)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }
        nodeButton.interactable = false;
        costText.gameObject.SetActive(false);
        onNodeUnlocked.Invoke();
    }
    private void ApplyLocked()
    {
        isUnlocked = false;
        dotImage.sprite = dotSprite;
        
        nodeButton.interactable = Manager.instance.CanAfford(unlockCost);
        costText.gameObject.SetActive(true);
        costText.text = "Cost: " + unlockCost.ToString("0");
    }
}
