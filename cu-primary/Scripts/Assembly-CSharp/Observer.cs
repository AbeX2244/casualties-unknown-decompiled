using UnityEngine;

public class Observer : MonoBehaviour
{
	public static Observer main;

	private float distance = 60f;

	private Body body => PlayerCamera.main.body;

	private void Awake()
	{
		main = GetComponent<Observer>();
	}

	public void RolledLastStand()
	{
		distance = 1f;
	}

	public void GunSuicide()
	{
		distance = 5f;
	}

	public void Update()
	{
		Vector2 b = body.transform.position;
		Vector2 vector = (base.transform.position - body.transform.position).normalized;
		distance = Mathf.MoveTowards(distance, (WorldGeneration.world.biomeDepth == 7) ? 47.5f : 60f, Time.unscaledDeltaTime * 3f);
		b += vector * distance;
		base.transform.position = Vector2.Lerp(base.transform.position, b, Time.unscaledDeltaTime);
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		base.transform.rotation = Quaternion.Euler(0f, 0f, num + 180f);
	}
}
