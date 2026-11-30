using UnityEngine;

public class Dog : MonoBehaviour
{
    private Animator animator;

    public GameObject starEffect;

    public AudioClip petSound;

    private void Start()
    {
        animator = GetComponent<Animator>();    
    }
    public void BeHappy()
    {
        animator.CrossFade("peted",0); 
        GameManager.Instance.hasPetTheDog = true;
        GameManager.Instance.SetContentIndex();

        //≤•∑≈∏ß√˛“Ù–ß
        GameManager.Instance.PlaySound(petSound);

        Destroy(starEffect);
        Invoke("CanControlLuna", 1.25f);
    }

    private void CanControlLuna()
    {
        GameManager.Instance.canControlLuna = true;
    }
}
