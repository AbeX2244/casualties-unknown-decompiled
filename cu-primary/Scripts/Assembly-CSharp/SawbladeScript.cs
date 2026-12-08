using UnityEngine;

public class SawbladeScript : MonoBehaviour
{
	public Sprite sawBloody;

	private BuildingEntity bld;

	private void Start()
	{
		bld = GetComponent<BuildingEntity>();
	}

	private void OnWillRenderObject()
	{
		base.transform.eulerAngles += Vector3.forward * Time.deltaTime * 1800f;
	}

	private void OnCollisionStay2D(Collision2D collision)
	{
		if (collision.gameObject.TryGetComponent<Item>(out var component))
		{
			component.SetCondition(component.condition - Time.deltaTime);
		}
		if (collision.gameObject.TryGetComponent<BuildingEntity>(out var component2))
		{
			component2.health -= Time.deltaTime * 50f;
		}
	}

	private void OnCollisionEnter2D(Collision2D collision)
	{
		Limb limb = Body.LimbFromObject(collision.gameObject, collision.GetContact(0).point);
		if ((bool)limb)
		{
			limb.body.SetVelocity((limb.body.transform.position - base.transform.position).normalized * 50f);
			limb.body.Ragdoll();
			limb.body.shock += 6f;
			limb.rb.velocity *= 1.7f;
			limb.skinHealth -= 80f / limb.GetArmorReduction();
			limb.muscleHealth -= 30f / limb.GetArmorReduction();
			limb.bleedAmount += Random.Range(20f, 25f) / limb.GetArmorReduction();
			limb.body.adrenaline += 80f;
			limb.pain += 85f / limb.GetArmorReduction();
			limb.body.DoFurTuft();
			limb.body.DoGoreSound();
			limb.DamageWearables(1f);
			bld.health -= 10f;
			bld.health *= 0.5f;
			GetComponent<SpriteRenderer>().sprite = sawBloody;
			Sound.Play("Saw", base.transform.position, twoDimensional: true);
		}
	}
}
