using System.Collections;
using UnityEngine;

public class LifepodPump : MonoBehaviour
{
	public Vector2Int pumpMin;

	public Vector2Int pumpMax;

	public Vector2Int pumpOut;

	private void Awake()
	{
		if (Random.value < 0.2f)
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		pumpMin = WorldGeneration.world.WorldToBlockPos(new Vector2(base.transform.position.x - 8.5f, base.transform.position.y - 0.5f));
		pumpMax = WorldGeneration.world.WorldToBlockPos(new Vector2(base.transform.position.x + 0.5f, base.transform.position.y - 0.5f));
		pumpOut = WorldGeneration.world.WorldToBlockPos(new Vector2(base.transform.position.x + 2.5f, base.transform.position.y - 2.5f));
		StartCoroutine(PumpLoop());
	}

	private void OnDestroy()
	{
		StopCoroutine(PumpLoop());
	}

	public IEnumerator PumpLoop()
	{
		int index = pumpMin.x;
		while (true)
		{
			byte b = FluidManager.main.fluid[index, pumpMax.y];
			if (b > 0)
			{
				FluidManager.main.fluid[index, pumpMax.y] = 0;
				FluidManager.main.fluid[pumpOut.x, pumpOut.y] = b;
			}
			index++;
			if (index > pumpMax.x)
			{
				index = pumpMin.x;
			}
			yield return new WaitForSeconds(0.2f);
		}
	}
}
