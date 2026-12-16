using TMPro;
using UnityEngine;

public class collectscriptNewMonoBehaviourScript : MonoBehaviour
{
    public TMP_Text text;
    private int pieces = 0;
    private int maxpieces = 4;

    public void Start()
    {
        text.text = "Pieces: " + pieces + "/" + maxpieces;
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("trigger");
        if (other.CompareTag("Player")) 
        {
            pieces += 1;
            text.text = "Pieces: " + pieces + "/" + maxpieces;
            Destroy(gameObject);
        }
    }
   
}
