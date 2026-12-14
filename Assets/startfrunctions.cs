using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class startfrunctions : MonoBehaviour
{
    [SerializeField] private PostProcessVolume postProcessVolume;
    private Vignette vignette;
    public GameObject cross;
    public GameObject ring;
    // Start is called before the first frame update
    void Start()
    {
       if (PlayerPrefs.GetInt("Node_" + "Skill_2", 0) == 1)
            {
                if (postProcessVolume != null)
        {
            postProcessVolume.profile.TryGetSettings(out vignette);
        }
               //post proceessing vignette
               vignette.active = true;  
        vignette.enabled.Override(true);
            }
            if (PlayerPrefs.GetInt("Node_" + "Skill_3", 0) == 1)
            {
                cross.SetActive(true);
            }
            if (PlayerPrefs.GetInt("Node_" + "Skill_4", 0) == 1)
            {
                ring.SetActive(true);
            }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
