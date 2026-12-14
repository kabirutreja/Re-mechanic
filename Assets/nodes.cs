using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;

public class nodes : MonoBehaviour
{
    public TMP_Text mainmenutotalcookies;
    public TMP_Text mainmenucps;
    public TMP_FontAsset PressStart2P;
    public TMP_FontAsset pixlifysans;
    public TMP_Text upgradecosttext;
    public TMP_Text COOKIES;
    public TMP_Text buy;
    public TMP_Text drag_tree;
    [SerializeField] private PostProcessVolume postProcessVolume;
    private Vignette vignette;
    public GameObject cross;
    public GameObject ring;
    void Start()
    {
        if (postProcessVolume != null)
        {
            postProcessVolume.profile.TryGetSettings(out vignette);
        }
    }

    // Start is called before the first frame update
    public void Font()
    {
        mainmenutotalcookies.font = PressStart2P;
        mainmenucps.font = pixlifysans;
        upgradecosttext.font = pixlifysans;
        COOKIES.font = pixlifysans;
        buy.font = pixlifysans;
        drag_tree.font = pixlifysans;
    }

    // Update is called once per frame
    public void CheckVignette()
    {
        vignette.active = true;  
        vignette.enabled.Override(true);
    }
    public void Cross()
    {
        cross.SetActive(true);
    }
    public void Ring()
    {
        ring.SetActive(true);
    }
}
