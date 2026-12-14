using UnityEngine;

public class BasicRigidBodyPush : MonoBehaviour
{
	public LayerMask pushLayers;

	public bool canPush;

	[Range(0.5f, 5f)]
	public float strength = 1.1f;

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (canPush)
		{
			PushRigidBodies(hit);
		}
	}

	private void PushRigidBodies(ControllerColliderHit hit)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
		if (!((Object)(object)attachedRigidbody == (Object)null) && !attachedRigidbody.isKinematic && ((1 << ((Component)attachedRigidbody).gameObject.layer) & pushLayers.value) != 0 && !(hit.moveDirection.y < -0.3f))
		{
			Vector3 val = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
			attachedRigidbody.AddForce(val * strength, (ForceMode)1);
		}
	}
}
