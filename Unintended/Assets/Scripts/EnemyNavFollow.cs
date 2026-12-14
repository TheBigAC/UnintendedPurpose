using UnityEngine;
using UnityEngine.AI;

public class EnemyNavFollow : MonoBehaviour
{
	public Transform player;

	public float chaseTriggerDistance = 10f;

	public Vector3 paceDestination1;

	public Vector3 paceDestination2;

	private Vector3 dest;

	private NavMeshAgent agent;

	private void Start()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		agent = ((Component)this).GetComponent<NavMeshAgent>();
		dest = paceDestination1;
		paceDestination1 += ((Component)this).transform.position;
		paceDestination2 += ((Component)this).transform.position;
		player = GameObject.FindGameObjectWithTag("Player").transform;
	}

	private void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)this).transform.position - player.position;
		if (val.magnitude < chaseTriggerDistance)
		{
			dest = player.position;
		}
		else
		{
			if (dest != paceDestination1 && dest != paceDestination2)
			{
				val = ((Component)this).transform.position - player.position;
				if (!(val.magnitude < chaseTriggerDistance))
				{
					dest = paceDestination1;
					goto IL_012d;
				}
			}
			if (dest == paceDestination1)
			{
				val = ((Component)this).transform.position - dest;
				if (val.magnitude < 2f)
				{
					dest = paceDestination2;
				}
			}
			else if (dest == paceDestination2)
			{
				val = ((Component)this).transform.position - dest;
				if (val.magnitude < 2f)
				{
					dest = paceDestination1;
				}
			}
		}
		goto IL_012d;
		IL_012d:
		agent.destination = dest;
	}
}
