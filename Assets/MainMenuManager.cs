using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public Animator transitionanim;
    public Animator playbutton;
    public Animator quitbutton;
    // Start is called before the first frame update
    public void Play()
    {
        playbutton.SetTrigger("down");
        StartCoroutine(LoadLevel());
    }
    IEnumerator LoadLevel()
    {
        yield return new WaitForSeconds(0.2f);
        transitionanim.SetTrigger("end");
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(1);
    }

    // Update is called once per frame
    public void QUIT()
    {
        quitbutton.SetTrigger("down");
        Application.Quit();
    }
    public void MainMenu()
    {

        SceneManager.LoadScene(0);
    }
}
