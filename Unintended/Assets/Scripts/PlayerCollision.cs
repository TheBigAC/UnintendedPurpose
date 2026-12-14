using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerCollision : MonoBehaviour
{
	public float health = 100f;

	public int lives = 3;

	private int maxLives;

	public TextMeshProUGUI healthText;

	public Image healthBar;

	private float maxHealth;

	private void Start()
	{
		maxLives = lives;
		((TMP_Text)healthText).text = "Health: " + health;
		lives = PlayerPrefs.GetInt("lives");
		maxHealth = health;
	}

	private void Update()
	{
	}

	private void ShouldIDie()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (health <= 0f)
		{
			lives--;
			if (lives > 0)
			{
				PlayerPrefs.SetInt("lives", lives);
				Scene activeScene = SceneManager.GetActiveScene();
				SceneManager.LoadScene(activeScene.name);
			}
			else
			{
				PlayerPrefs.SetInt("lives", maxLives);
				SceneManager.LoadScene("Lose");
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		Debug.Log((object)((Object)collision.gameObject).name);
		if (collision.gameObject.tag == "Enemy")
		{
			health -= 100f;
			healthBar.fillAmount = health / maxHealth;
			((TMP_Text)healthText).text = "Health: " + health;
			ShouldIDie();
		}
	}

	private void OnTriggerEnter(Collider collision)
	{
		if (((Component)collision).gameObject.tag == "BOSS")
		{
			health -= 100f;
			healthBar.fillAmount = health / maxHealth;
			((TMP_Text)healthText).text = "Health: " + health;
			ShouldIDie();
		}
		if (((Component)collision).gameObject.tag == "EnemyBullet")
		{
			health--;
			((TMP_Text)healthText).text = "Health: " + health;
			Object.Destroy((Object)(object)((Component)collision).gameObject);
			ShouldIDie();
		}
	}

	private void OnTriggerStay(Collider collision)
	{
		if (((Component)collision).gameObject.tag == "Enemy")
		{
			health--;
			healthBar.fillAmount = health / maxHealth;
			((TMP_Text)healthText).text = "Health: " + health;
			ShouldIDie();
		}
	}
}
