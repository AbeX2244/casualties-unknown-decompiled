using UnityEngine;

public class ArrowGuide : MonoBehaviour
{
	private Vector3 origPos;

	private void Awake()
	{
		origPos = base.transform.position;
	}

	private void Update()
	{
		base.transform.position = origPos + Vector3.up * Mathf.Sin(Time.time);
	}
}
