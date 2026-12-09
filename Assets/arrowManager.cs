using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class arrowManager : MonoBehaviour
{
    private Animator anim;
    bool play = true;
    public MainMenuManager mainMenuManager;
    private RectTransform rectTransform;
    // Start is called before the first frame update
    void Start()
    {
       rectTransform = GetComponent<RectTransform>();
       anim = GetComponent<Animator>();
    }
    
    void Update()
    {
        // on pressing w,d or left arrow or right arrow, play will turn !play and the arrow will move
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            anim.SetBool("blink", false);
            //after pressing the key, the arrow will blink for 1 seconds
            StartCoroutine(BlinkArrow());
            play = !play;
            if (play)
            {
                // position x of arrow will be -434.16
               rectTransform.anchoredPosition = new Vector2(-434.16f, rectTransform.anchoredPosition.y);
            }
            else
            {
                // position x of arrow will be 433.23
                rectTransform.anchoredPosition = new Vector2(433.23f, rectTransform.anchoredPosition.y);
            }
        }
        //on pressing enter, if play is true, play() and if play not true, stop()
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (play)
            {
                mainMenuManager.Play();
            }
            else
            {
                mainMenuManager.QUIT();
            }
        }
        

    }
    IEnumerator BlinkArrow()
    {
        anim.SetBool("blink", true);
        yield return new WaitForSeconds(1f);
        anim.SetBool("blink", false);
    }
}
