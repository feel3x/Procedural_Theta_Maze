using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class turnscript : MonoBehaviour
{

    public float secondsForFullRotation = 60;

    private float timeStarted = 0;
    // Start is called before the first frame update
    void Start()
    {
        timeStarted = Time.time;    
        
    }

    // Update is called once per frame
    void Update()
    {
        float lerp = (Time.time - timeStarted) / secondsForFullRotation;
        if (lerp >= 1)
            Start();
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, Mathf.Lerp(0, 360, lerp), transform.eulerAngles.z);
    }
}
