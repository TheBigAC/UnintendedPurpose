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
		//totalTime = Mathf.RoundToInt(totalTime);
		text.text = "Time left:" + Mathf.RoundToInt(totalTime).ToString() + "/200";

		if (survivalTime < totalTime)
		{
			Debug.Log((object)"you win!");
			SceneManager.LoadScene(levelToLoad);
		}
	}
}
