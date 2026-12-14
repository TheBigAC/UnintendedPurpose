using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
	private void Start()
	{
		((Behaviour)((Component)this).GetComponent<Canvas>()).enabled = false;
	}

	private void Update()
	{
		if (Input.GetKeyDown((KeyCode)27) && Time.timeScale == 1f)
		{
			Time.timeScale = 0f;
			((Behaviour)((Component)this).GetComponent<Canvas>()).enabled = true;
			Cursor.lockState = (CursorLockMode)0;
			Cursor.visible = true;
		}
		else if (Input.GetKeyDown((KeyCode)27) && Time.timeScale == 0f)
		{
			Resume();
		}
	}

	public void Resume()
	{
		Time.timeScale = 1f;
		((Behaviour)((Component)this).GetComponent<Canvas>()).enabled = false;
		Cursor.lockState = (CursorLockMode)1;
		Cursor.visible = false;
	}

	public void ExitGame()
	{
		Application.Quit();
	}

	public void ReloadLevel()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Time.timeScale = 1f;
		Scene activeScene = SceneManager.GetActiveScene();
		SceneManager.LoadScene(activeScene.name);
		Cursor.lockState = (CursorLockMode)1;
		Cursor.visible = false;
	}
}
