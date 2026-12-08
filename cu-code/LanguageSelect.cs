using TMPro;
using UnityEngine;

public class LanguageSelect : MonoBehaviour
{
	public static void LoadLanguageError()
	{
		GameObject gameObject = GameObject.Find("LANGWARNING");
		if ((bool)gameObject)
		{
			gameObject.GetComponent<TextMeshProUGUI>().enabled = true;
		}
	}
}
