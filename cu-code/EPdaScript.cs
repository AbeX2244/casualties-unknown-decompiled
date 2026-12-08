using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

[Saveable]
[JsonObject(MemberSerialization.OptIn)]
public class EPdaScript : MonoBehaviour
{
	private string text;

	private Sprite sprite;

	public Sprite onSprite;

	public Sprite offSprite;

	public SpriteRenderer light;

	private SpriteRenderer mySprite;

	private Item item;

	[JsonProperty]
	public int savedIndex = -1;

	[JsonProperty]
	public bool hasBeenRead;

	private void Start()
	{
		item = GetComponent<Item>();
		mySprite = GetComponent<SpriteRenderer>();
		int index = Random.Range(0, Locale.currentLang.pdaNotes.Count);
		if (savedIndex >= 0)
		{
			index = savedIndex;
		}
		else
		{
			savedIndex = index;
		}
		(string, string) pdaNote = Locale.GetPdaNote(index);
		(text, _) = pdaNote;
		if (!string.IsNullOrEmpty(pdaNote.Item2))
		{
			sprite = Resources.Load<Sprite>(pdaNote.Item2);
		}
	}

	private void Update()
	{
		if (item.condition <= 0f)
		{
			light.enabled = false;
			mySprite.sprite = offSprite;
		}
		else
		{
			light.enabled = true;
			mySprite.sprite = onSprite;
		}
	}

	public void Use()
	{
		if (!PlayerCamera.main.body.mindWipe)
		{
			bool flag = hasBeenRead;
			if (!hasBeenRead)
			{
				hasBeenRead = true;
				PlayerCamera.main.body.skills.AddExp(2, 35f);
			}
			PlayerCamera.main.SetTimeScale(PlayerCamera.SpeedType.Slowmo, switchSound: false);
			ScrollableText.CreateText(text, cover: false, sprite ? new List<Sprite> { sprite } : null);
			StartCoroutine(SurvivorNote.ChangeTimeScaleWhenFinishedReading(flag ? "" : "epdalearn"));
		}
	}
}
