using System;

public abstract class Setting
{
	public enum SettingCategory
	{
		Video,
		Audio,
		Game,
		Input,
		Language
	}

	public string name;

	public Action apply;

	public SettingCategory category;

	public abstract object GetValue();

	public abstract void SetValue(object val);

	public virtual void Apply()
	{
		apply?.Invoke();
	}
}
