using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
	public int health = 5;

	public AudioClip hurtSound;

	public AudioClip deathSound;

	public GameObject coinDrop;

	public int dropChance = 50;

	public void TakeDamage(int damage)
	{
		health -= damage;
		if (health <= 0)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	public void PlayMySound()
	{
		if ((Object)(object)hurtSound != (Object)null)
		{
			((Component)Camera.main).GetComponent<AudioSource>().PlayOneShot(hurtSound);
		}
	}

	public void PlayMySound2()
	{
		if ((Object)(object)deathSound != (Object)null)
		{
			((Component)Camera.main).GetComponent<AudioSource>().PlayOneShot(deathSound);
		}
	}

	private void OnTriggerEnter(Collider collision)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!(((Component)collision).gameObject.tag == "PlayerBullet"))
		{
			return;
		}
		health--;
		PlayMySound();
		Object.Destroy((Object)(object)((Component)collision).gameObject);
		if (health <= 0)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			PlayMySound2();
			if ((Object)(object)coinDrop != (Object)null && Random.Range(0, 101) <= dropChance)
			{
				Object.Instantiate<GameObject>(coinDrop, ((Component)this).transform.position, Quaternion.identity);
			}
		}
	}
}
