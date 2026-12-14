using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
	public GameObject prefab;

	public float bulletLifetime = 1f;

	public float shootDelay = 1f;

	private float timer;

	private void Start()
	{
		timer = shootDelay;
	}

	private void Update()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		timer += Time.deltaTime;
		if (timer >= shootDelay)
		{
			Vector3 position = ((Component)this).transform.position;
			Object.Instantiate<GameObject>(prefab, position, Quaternion.identity);
			timer = 0f;
		}
	}
}
