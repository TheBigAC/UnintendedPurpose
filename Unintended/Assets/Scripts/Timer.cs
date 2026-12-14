using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
	private float totalTime;

	public float survivalTime = 30f;

	public string levelToLoad = "Level2";

	public TMP_Text text;

	private void Start()
	{
	}

	private void Update()
	{
		totalTime += Time.deltaTime;
		text.text = totalTime.ToString();
		if (survivalTime < totalTime)
		{
			Debug.Log((object)"you win!");
			SceneManager.LoadScene(levelToLoad);
		}
	}
}
