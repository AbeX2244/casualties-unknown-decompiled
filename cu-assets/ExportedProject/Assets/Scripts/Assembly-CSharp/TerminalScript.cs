using UnityEngine;

public class TerminalScript : MonoBehaviour
{
	public void OnUse()
	{
		if (!ConsoleScript.instance.active)
		{
			ConsoleScript.instance.ToggleActiveState();
			ConsoleScript.instance.ExecuteCommand("log Welcome to the console! Press (~) to exit.");
		}
	}
}
