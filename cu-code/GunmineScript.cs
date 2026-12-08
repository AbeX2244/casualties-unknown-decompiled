using UnityEngine;

public class GunmineScript : MonoBehaviour
{
	public float cooldown;

	private bool didReload;

	private void OnWillRenderObject()
	{
		RaycastHit2D raycastHit2D = Physics2D.Raycast(transform.position, transform.up, 1f, LayerMask.GetMask("Body", "Limb"));
		if (!raycastHit2D)
		{
			cooldown -= Time.deltaTime;
		}
		if (cooldown < 1f && !didReload)
		{
			didReload = true;
			Sound.Play("reload", transform.position, twoDimensional: false, pitchShift: false);
		}
		if (!(cooldown > 0f) && (bool)raycastHit2D)
		{
			Sound.Play("rifleshot", transform.position, twoDimensional: true, pitchShift: false);
			TurretScript.Shoot(new FireInfo
			{
				pos = transform.position + transform.up * 0.25f,
				dir = transform.up,
				ignoreTrans = transform
			});
			GetComponentInChildren<ParticleSystem>().Play();
			didReload = false;
			cooldown = 6f;
		}
	}
}
