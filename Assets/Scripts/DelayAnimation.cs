using UnityEngine;

[RequireComponent (typeof(Animation))]
public class DelayAnimation : MonoBehaviour
{
    public float amount = 1f;

    public bool randomize = false;

    public float randomizeAmount = 1f;

    private Animation anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        anim = GetComponent<Animation>();
        anim.enabled = false;
    }

    private void startAnimation()
    {
        anim.enabled = true;
        anim.Play();
    }

    private void OnEnable()
    {
        Invoke("startAnimation", amount + Random.Range(randomize?-randomizeAmount:0, randomize?randomizeAmount:0));
        
    }
}
