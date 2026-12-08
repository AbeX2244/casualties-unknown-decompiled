using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PreRunScript : MonoBehaviour
{
	public static PreRunScript instance;

	public List<Sprite> introImages;

	private static bool didIntro;

	public Button loadButton;

	public Image loadButtonImage;

	public TextMeshProUGUI saveTimeText;

	public List<AudioClip> menuSongs;

	public AudioSource menuSource;

	public TextMeshProUGUI versionText;

	public GameObject runSettingsScreen;

	public Image radioBeep;

	public GameObject contentWarning;

	public Image cover;

	public AudioSource windSource;

	public GameObject tutorialWarning;

	private bool customSettingsActive;

	public RectTransform presetsMenu;

	public RectTransform customSettingsMenu;

	public float customSettingMenuClosedX;

	public float customSettingMenuOpenX;

	public float presetMenuX;

	public float presetMenuScale;

	public float presetMenuXPushed;

	public float presetMenuScalePushed;

	private float customSettingActiveAnim;

	private bool quitting;

	public Dictionary<string, object> runSettings;

	public List<RunSettingDisplay> runSettingObjects;

	public RectTransform customSettingContent;

	public int currentPreset;

	public List<RectTransform> presetRects;

	public Image presetSelectImage;

	public RectTransform sidebarArrow;

	public Canvas mainCanvas;

	public GameObject creditsScreen;

	public void ToggleCustomSettings()
	{
		customSettingsActive = !customSettingsActive;
	}

	private void Awake()
	{
		instance = this;
		GlobalDark.CheckForDark();
		ConsoleScript.CheckForConsole();
		runSettings = new Dictionary<string, object>(RunSettings.GetPreset("normal").presetValues);
	}

	public void Quit()
	{
		if (!quitting)
		{
			StartCoroutine(QuitCoroutine());
		}
	}

	public IEnumerator QuitCoroutine()
	{
		quitting = true;
		GlobalDark.main.Darken();
		yield return new WaitUntil(() => !GlobalDark.main.IsDarkening());
		Application.Quit();
	}

	private void Start()
	{
		Settings.EnsureLoaded();
		if (didIntro)
		{
			contentWarning.SetActive(value: false);
		}
		menuSource.clip = menuSongs.PickRandom();
		menuSource.volume = Settings.Get<SettingFloat>("musicvolume").value * 0.6666f;
		menuSource.Play();
		Time.timeScale = 1f;
		loadButton.interactable = SaveSystem.HasSave();
		if (loadButton.interactable)
		{
			try
			{
				JObject jObject = JObject.Parse(SaveSystem.Unzip(File.ReadAllBytes(Application.persistentDataPath + "\\save.sv")));
				loadButtonImage.sprite = Resources.Load<Sprite>("BiomeIcon/" + ((int)jObject["biome"] + 1));
				loadButtonImage.enabled = true;
				TimeSpan timeSpan = TimeSpan.FromSeconds((float)jObject["runTime"]);
				saveTimeText.text = Locale.GetOther("savecontinue") + " (" + timeSpan.ToString("hh\\:mm\\:ss") + ")";
			}
			catch (Exception ex)
			{
				loadButtonImage.enabled = false;
				ConsoleScript.instance.Alert("A save file exists at \"" + Application.persistentDataPath + "\\save.sv\", but it could not be parsed. The save is invalid or corrupted.\n" + ex.Message + "\n" + ex.StackTrace);
			}
		}
		else
		{
			loadButtonImage.enabled = false;
		}
		runSettingObjects = new List<RunSettingDisplay>();
		float num = 0f;
		foreach (RunSetting settingType in RunSettings.settingTypes)
		{
			GameObject gameObject = null;
			if (settingType is RunSettingBool)
			{
				gameObject = Utils.Create("Special/RunSettingBool", customSettingContent);
			}
			if (settingType is RunSettingFloat)
			{
				gameObject = Utils.Create("Special/RunSettingFloat", customSettingContent);
			}
			if (settingType is RunSettingDropdown)
			{
				gameObject = Utils.Create("Special/RunSettingDropdown", customSettingContent);
			}
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(0f, 0f - (num + component.sizeDelta.y * 0.5f));
			RunSettingDisplay runSettingDisplay = gameObject.AddComponent<RunSettingDisplay>();
			runSettingDisplay.SetAssociated(settingType);
			runSettingDisplay.UpdateSettingDisplay(runSettings);
			runSettingObjects.Add(runSettingDisplay);
			num += component.sizeDelta.y - 3f;
			customSettingContent.sizeDelta = new Vector2(customSettingContent.sizeDelta.x, num);
		}
		versionText.text = "v" + Application.version;
		versionText.text += " (Demo)";
	}

	public void ApplyPreset(string presetName)
	{
		runSettings.Clear();
		foreach (KeyValuePair<string, object> presetValue in RunSettings.GetPreset("normal").presetValues)
		{
			runSettings.Add(presetValue.Key, presetValue.Value);
		}
		RunSettingsPreset preset = RunSettings.GetPreset(presetName);
		currentPreset = RunSettings.presets.IndexOf(preset);
		foreach (KeyValuePair<string, object> presetValue2 in preset.presetValues)
		{
			runSettings[presetValue2.Key] = presetValue2.Value;
		}
		UpdateAllSettingDisplays();
	}

	public void UpdateAllSettingDisplays()
	{
		foreach (RunSettingDisplay runSettingObject in runSettingObjects)
		{
			runSettingObject.UpdateSettingDisplay(runSettings);
		}
	}

	private void Update()
	{
		radioBeep.color = Color.Lerp(radioBeep.color, (Time.unscaledTime % 1f > 0.8f) ? Color.white : Color.clear, Time.deltaTime * 6f);
		windSource.volume = (1f - cover.color.a) * 0.3f;
		if (!ScrollableText.textExists && !contentWarning.activeSelf)
		{
			cover.color = new Color(0f, 0f, 0f, Mathf.MoveTowards(cover.color.a, 0f, Time.unscaledDeltaTime * 0.2f));
		}
		HandleRunScreen();
	}

	public void CopyToClipboard()
	{
		string input = JsonConvert.SerializeObject(SaveSystem.DicToTupleList(runSettings), Formatting.None, new JsonSerializerSettings
		{
			ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
			Formatting = Formatting.None
		});
		foreach (KeyValuePair<string, object> runSetting in runSettings)
		{
			MonoBehaviour.print(runSetting.Key + " " + runSetting.Value.ToString());
		}
		GUIUtility.systemCopyBuffer = CompressString(input);
	}

	public void PasteFromClipboard()
	{
		string systemCopyBuffer = GUIUtility.systemCopyBuffer;
		try
		{
			systemCopyBuffer = DecompressString(systemCopyBuffer);
			JArray jArray = JArray.Parse(systemCopyBuffer);
			foreach (var item in jArray.ToObject<List<(string, string)>>())
			{
				MonoBehaviour.print(item.Item1 + " " + item.Item2);
			}
			foreach (KeyValuePair<string, object> item2 in SaveSystem.TupleListToDic(jArray.ToObject<List<(string, string)>>()))
			{
				runSettings[item2.Key] = item2.Value;
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex.ToString());
		}
		currentPreset = 6;
		UpdateAllSettingDisplays();
	}

	private void HandleRunScreen()
	{
		if (runSettingsScreen.activeSelf)
		{
			customSettingActiveAnim = Mathf.MoveTowards(customSettingActiveAnim, customSettingsActive ? 1f : 0f, Time.unscaledDeltaTime * 2f);
			float num = Utils.InOutQuad(customSettingActiveAnim);
			customSettingsMenu.anchoredPosition = new Vector2(Mathf.Lerp(customSettingMenuClosedX, customSettingMenuOpenX, num), customSettingsMenu.anchoredPosition.y);
			presetsMenu.offsetMax = new Vector2(Mathf.Lerp(presetMenuX, presetMenuXPushed, num), presetsMenu.offsetMax.y);
			sidebarArrow.eulerAngles = new Vector3(0f, 0f, num * 180f);
			Vector2 zero = Vector2.zero;
			Vector2 zero2 = Vector2.zero;
			RectTransform rectTransform = presetRects[currentPreset];
			zero = rectTransform.position;
			Vector3[] array = new Vector3[4];
			rectTransform.GetWorldCorners(array);
			zero2.x = Mathf.Abs(array[2].x - array[0].x) + 35f + Mathf.PingPong(Time.unscaledTime * 24f, 24f);
			zero2.y = Mathf.Abs(array[2].y - array[0].y) + 35f + Mathf.PingPong(Time.unscaledTime * 24f, 24f);
			zero2 /= (Vector2)mainCanvas.transform.localScale;
			presetSelectImage.transform.position = Vector3.Lerp(presetSelectImage.transform.position, zero, Time.unscaledDeltaTime * 20f);
			presetSelectImage.rectTransform.sizeDelta = Vector3.Lerp(presetSelectImage.rectTransform.sizeDelta, zero2, Time.unscaledDeltaTime * 20f);
			presetSelectImage.color = new Color(1f, 0.765f, 0f);
		}
	}

	public void TryLore()
	{
		if (!didIntro && !Settings.Get<SettingBool>("skipintro").value)
		{
			didIntro = true;
			ScrollableText.CreateText(Locale.GetOther("startlorenote"), cover: true, introImages);
		}
	}

	public void OpenURL(string str)
	{
		Application.OpenURL(str);
	}

	public void OpenCustomMusicFolder()
	{
		OpenInFileBrowser(Application.dataPath + "/custommusic");
	}

	public void OpenLocaleFolder()
	{
		OpenInFileBrowser(Application.dataPath + "\\Lang");
	}

	public static void OpenInFileBrowser(string path)
	{
		Process.Start("explorer.exe", path.Replace("/", "\\"));
	}

	public IEnumerator WaitLoad()
	{
		GlobalDark.main.Darken();
		yield return new WaitUntil(() => !GlobalDark.main.IsDarkening());
		SceneManager.LoadScene("SampleScene");
	}

	public void StartRun()
	{
		if (PlayerPrefs.GetInt("didbasiccourse") == 0)
		{
			tutorialWarning.SetActive(value: true);
			runSettingsScreen.SetActive(value: false);
		}
		else
		{
			SaveSystem.loadedRun = false;
			WorldGeneration.runSettings = runSettings;
			StartCoroutine(WaitLoad());
		}
	}

	public void MarkTutorialCompleted()
	{
		PlayerPrefs.SetInt("didbasiccourse", 1);
		tutorialWarning.SetActive(value: false);
	}

	public void LoadRun()
	{
		if (PlayerPrefs.GetInt("didbasiccourse") == 0)
		{
			tutorialWarning.SetActive(value: true);
			runSettingsScreen.SetActive(value: false);
		}
		else
		{
			SaveSystem.loadedRun = true;
			StartCoroutine(WaitLoad());
		}
	}

	public void StartTutorial()
	{
		SaveSystem.loadedRun = false;
		PlayerPrefs.SetInt("tutorial", 1);
		PlayerPrefs.SetInt("radlinedisable", 0);
		WorldGeneration.runSettings = null;
		StartCoroutine(WaitLoad());
	}

	public static string CompressString(string input)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		using MemoryStream memoryStream = new MemoryStream();
		using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress))
		{
			gZipStream.Write(bytes, 0, bytes.Length);
		}
		return Convert.ToBase64String(memoryStream.ToArray());
	}

	public static string DecompressString(string compressedBase64)
	{
		using MemoryStream stream = new MemoryStream(Convert.FromBase64String(compressedBase64));
		using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
		using MemoryStream memoryStream = new MemoryStream();
		gZipStream.CopyTo(memoryStream);
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}
}
