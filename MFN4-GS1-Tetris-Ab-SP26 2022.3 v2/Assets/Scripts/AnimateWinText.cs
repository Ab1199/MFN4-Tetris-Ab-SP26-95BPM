using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimateWinText : MonoBehaviour
{
    Animator animator;
    // Start is called before the first frame update

    

    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        animator.Play("Static");
    }

    public void Unfurl()
    {
        animator.Play("UnFurl");
    }
}
