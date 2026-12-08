using DiscordRPC;
using UnityEngine;

public class RPCManager : MonoBehaviour
{
	public static RPCManager instance;

	private DiscordRpcClient client;

	private float timer = 5f;

	public static void CheckInstance()
	{
		if (!instance)
		{
			new GameObject("RPCManager", typeof(RPCManager));
		}
	}

	private void Awake()
	{
		instance = this;
		Object.DontDestroyOnLoad(gameObject);
	}

	private void Update()
	{
		timer -= Time.unscaledDeltaTime;
		if (timer < 0f)
		{
			timer = 5f;
			client?.SetPresence(GetCurrentRichPresence());
			bool value = Settings.Get<SettingBool>("rpc").value;
			if (value && client == null)
			{
				Initialize();
			}
			if (!value && client != null)
			{
				DestroyClient();
			}
		}
	}

	public RichPresence GetCurrentRichPresence()
	{
		string state = "";
		string details = "";
		if ((bool)PreRunScript.instance)
		{
			details = "Preparing for an expedition";
		}
		else if ((bool)WorldGeneration.world)
		{
			if (PlayerCamera.main.body.alive)
			{
				details = ((WorldGeneration.world.biomeOverride != WorldGeneration.OverrideSceneType.None) ? "In the labs" : ("Descending layer " + (WorldGeneration.world.biomeDepth + 1)));
			}
			else
			{
				details = "Deceased";
			}
		}
		if ((bool)PlayerCamera.main)
		{
			Body body = PlayerCamera.main.body;
			if (body.alive)
			{
				float totalHappiness = body.totalHappiness;
				string text;
				if (body.brainDying)
				{
					text = "In cardiac arrest";
				}
				else if (body.isCriticallyDying)
				{
					text = "On death's door";
				}
				else if (body.isDying)
				{
					text = "Dying";
				}
				else if (totalHappiness > 90f)
				{
					text = "Ecstatic";
				}
				else if (totalHappiness > 70f)
				{
					text = "Overjoyed";
				}
				else if (totalHappiness > 50f)
				{
					text = "Happy";
				}
				else if (totalHappiness > 30f)
				{
					text = "Excited";
				}
				else if (totalHappiness > 10f)
				{
					text = "Satisfied";
				}
				else if (totalHappiness > -10f)
				{
					text = "Steady";
				}
				else if (totalHappiness > -30f)
				{
					text = "Uneasy";
				}
				else if (totalHappiness > -50f)
				{
					text = "Scared";
				}
				else if (totalHappiness > -70f)
				{
					text = "Depressed";
				}
				else
				{
					text = ((!(totalHappiness > -90f)) ? "Suicidal" : "Miserable");
				}
				state = ((!body.brainDying) ? (text + $" ({totalHappiness:0.0} mood)") : (text + " (" + WorldGeneration.world.TotalDepthString() + ")"));
			}
			else
			{
				state = WorldGeneration.world.TotalDepthString();
			}
		}
		return new RichPresence
		{
			Details = details,
			State = state,
			Assets = new Assets
			{
				LargeImageKey = "gameicon",
				LargeImageText = ""
			}
		};
	}

	public void Initialize()
	{
		client = new DiscordRpcClient("1506330530394804254");
		client.Initialize();
		client.SetPresence(GetCurrentRichPresence());
	}

	public void DestroyClient()
	{
		client?.Dispose();
		client = null;
	}

	private void OnDestroy()
	{
		DestroyClient();
	}
}
