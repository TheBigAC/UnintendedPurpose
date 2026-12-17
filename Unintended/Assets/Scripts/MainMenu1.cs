using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu1 : MonoBehaviour
{
	public string LevelToLoads;

	public void StartLevel()
	{
		SceneManager.LoadScene(LevelToLoads);
	}
}
