using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Collectables : MonoBehaviour
{
	public TMP_Text text;

	[Tooltip("How many collectables do you need to gather?")]
	public int collectablesToGather = 1;

	private int collectableCount;

	[Tooltip("What is the name of the level you want to load once you collect all the collectables")]
	public string levelToLoad;

	private void Start()
	{
		text.text = "Collectables: " + collectableCount;
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider collision)
	{
		if (((Component)collision).gameObject.tag == "Collectable")
		{
			collectableCount++;
			Object.Destroy((Object)(object)((Component)collision).gameObject);
			text.text = "Collectables: " + collectableCount;
			Debug.Log((object)(((Object)((Component)this).gameObject).name + " Gathered " + collectableCount + " and need " + collectablesToGather));
			if (collectableCount >= collectablesToGather)
			{
				SceneManager.LoadScene(levelToLoad);
			}
		}
	}
}
