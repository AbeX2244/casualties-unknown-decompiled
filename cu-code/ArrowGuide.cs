using UnityEngine;

public class ArrowGuide : MonoBehaviour
{
	private Vector3 origPos;

	private void Awake()
	{
		origPos = transform.position;
	}

	private void Update()
	{
		transform.position = origPos + Vector3.up * Mathf.Sin(Time.time);
	}
}
