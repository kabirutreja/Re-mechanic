using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ringclick : MonoBehaviour
{
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
       animator = GetComponent<Animator>(); 
    }

    // Update is called once per frame
    public void Ring()
    {
        animator.Play("ring", -1, 0f);
    }
}
