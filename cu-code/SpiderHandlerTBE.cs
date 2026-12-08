using System.Linq;
using UnityEngine;

public class SpiderHandlerTBE : SpiderHandler
{
	public override void DamageLimb(Limb limb)
	{
		biteCooldown = 5f;
		Limb limb2 = null;
		bool flag = false;
		for (int i = 9; i < 15; i++)
		{
			if (limb.body.limbs[i].dismembered)
			{
				flag = true;
				break;
			}
		}
		for (int j = 0; j < 100; j++)
		{
			Limb limb3 = limb.body.limbs[Random.Range(3, limb.body.limbs.Length)];
			if (!limb3.dismembered && limb3.connectedLimbs.ToList().TrueForAll((Limb x) => !x.dismembered))
			{
				limb2 = limb3;
				break;
			}
		}
		if ((bool)limb2 && (!limb2.isLegLimb || !flag))
		{
			limb2.Dismember();
		}
		else if (!limb.body.disfigured)
		{
			if (WorldGeneration.GetRunSettingBool("disfigurement"))
			{
				limb.body.Disfigure();
				limb.body.RemoveEye();
				limb.body.RemoveEye();
			}
			else
			{
				limb.body.limbs[1].skinHealth = 0f;
				limb.body.limbs[1].bleedAmount = 100f;
				limb.body.limbs[1].pain = 100f;
			}
		}
		else
		{
			limb.body.brainHealth = 0f;
		}
	}
}
