using UnityEngine;

internal class CrystalElectric : CrystalEffect
{
	private Transform ring;

	private SpriteRenderer ringSprite;

	private float cooldown;

	public override void Start()
	{
		crystal.SetColor(Color.yellow);
		GameObject gameObject = Utils.Create("Special/crystalring", crystal.transform);
		gameObject.GetComponent<SpriteRenderer>().color = crystal.sprite.color;
		gameObject.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Sprites/crystalringelectric");
		gameObject.transform.localScale = Vector3.one * 7f * crystal.crystalSize;
		ring = gameObject.transform;
		ringSprite = gameObject.GetComponent<SpriteRenderer>();
	}

	public override void Update()
	{
		cooldown -= Time.deltaTime;
		ring.transform.eulerAngles = new Vector3(0f, 0f, Random.value * 360f);
		ring.transform.localScale = new Vector2(Random.Range(0.95f, 1.05f), Random.Range(0.95f, 1.05f)) * 8f * crystal.crystalSize;
		ringSprite.color = crystal.sprite.color.WithAlpha(0.5f);
	}

	public override void Hit(AttackInfo atk)
	{
		if (atk.unarmed && cooldown <= 0f)
		{
			Shock(PlayerCamera.main.body);
		}
	}

	public void Shock(Body body)
	{
		body.Ragdoll();
		Limb[] limbs = body.limbs;
		foreach (Limb limb in limbs)
		{
			limb.muscleHealth -= Random.Range(0f, 25f);
			limb.skinHealth -= Random.Range(0f, 15f);
			limb.pain = 100f;
			limb.rb.velocity = (limb.transform.position - crystal.transform.position).normalized * 30f;
		}
		body.temperature += 4f;
		body.consciousness -= 70f;
		body.shock += 40f;
		body.respiratoryRate = 0f;
		body.adrenaline = 50f;
		body.fibrillationProgress = 0f;
		cooldown = 30f;
		Sound.Play("zap", crystal.transform.position);
		PlayerCamera.main.shaker.Shake();
	}

	public override void Touched(GameObject touched)
	{
		if (!(cooldown > 0f) && Utils.GetBody(touched, out var body))
		{
			Shock(body);
		}
	}
}
