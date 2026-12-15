using UnityEngine;

public class flashlighttoggle : MonoBehaviour
{
    private Light onoroff;
    private float lightval;
    void OnFlash()
    {
        Debug.Log("pressed");
        onoroff = GetComponent<Light>();
        lightval = onoroff.intensity;
        if (lightval == 25)
        {
            Debug.Log("off");
            onoroff.intensity = 0;
        } else
        {
            Debug.Log("on");
            onoroff.intensity = 25;

        }
    }
    
}
