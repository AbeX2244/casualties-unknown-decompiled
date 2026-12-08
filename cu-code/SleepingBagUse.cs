using UnityEngine;

public class SleepingBagUse : MonoBehaviour
{
	private Body body => PlayerCamera.main.body;

	private void Update()
	{
		if (body.usingSleepingBag)
		{
			transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, Time.unscaledDeltaTime * 5f);
			return;
		}
		transform.localScale = Vector3.Lerp(transform.localScale, new Vector3(0.1f, 1f, 1f), Time.unscaledDeltaTime * 5f);
		if (transform.localScale.x < 0.2f)
		{
			Object.Destroy(gameObject);
		}
	}
}
