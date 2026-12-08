using UnityEngine;
using UnityEngine.UI;

public class MenuExperimentBlink : MonoBehaviour
{
	public Sprite[] sprites;

	private Image image;

	private float blinkTime = 5f;

	private void Start()
	{
		image = GetComponent<Image>();
	}

	private void Update()
	{
		blinkTime -= Time.unscaledDeltaTime;
		if (blinkTime < 0f)
		{
			image.sprite = sprites[1];
		}
		if (blinkTime < -0.05f)
		{
			image.sprite = sprites[2];
		}
		if (blinkTime < -0.1f)
		{
			image.sprite = sprites[1];
		}
		if (blinkTime < -0.15f)
		{
			blinkTime = Random.Range(2f, 8f);
		}
		if (blinkTime >= 0f)
		{
			image.sprite = sprites[0];
		}
	}
}
