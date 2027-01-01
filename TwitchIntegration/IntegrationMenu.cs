using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CUCoreLib.Helpers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TwitchIntegration;

public sealed class IntegrationMenu
{
	private CUCoreUIScreen screen;
	public bool IsOpen => screen != null && screen.IsOpen;
	private int Index;
	private int Additionals = 1;
	private readonly List<int> dropdowns = [];
	private readonly List<int> sliders = [];
	private readonly List<CUCoreUIItem> sliderObjects = [];
	private readonly List<string> sliderFormats = [];
	private readonly List<int> toggles = [];
	private readonly List<int> textFields = [];

	public void Open()
	{
		if (IsOpen) screen.Close();
		screen = CUCoreUI.Open(CUCoreUI.LoadEmbedded("IntegrationMenu.cclui.json"), this);
		SettingsMenu.instance.gameObject.SetActive(false);
		Connect.isOn = Plugin.IsConnected;
		Savekey.isOn = Plugin.SaveOAuthToken;

		Language.SetValueWithoutNotify(Plugin.CurrentLang.Value);

		NewRedeem.ClearOptions();
		NewRedeem.options.Add(new TMP_Dropdown.OptionData(Plugin.pseudonyms["select"]));
		NewRedeem.AddOptions(Integrations.Registry.Select(redeems => Plugin.pseudonyms[redeems.Key]).ToList());
		NewRedeem.RefreshShownValue();

		RefreshRedeems();

		RedeemFileText.text = Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value];
		Rename.SetTextWithoutNotify(Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value]);
		Select.AddOptions(Plugin.RedeemsFiles);
		Select.SetValueWithoutNotify(Plugin.CurrentRedeems.Value);
	}
	public void Close()
	{
		SettingsMenu.instance.gameObject.SetActive(true);
		screen?.Close();
	}

	internal Toggle Connect => screen.Get<Toggle>("connect");
	private Toggle Savekey => screen.Get<Toggle>("savekey");
	private TMP_Dropdown NewRedeem => screen.Get<TMP_Dropdown>("newRedeem");
	private ScrollRect SettingsScroll => screen.Get<ScrollRect>("settingsScroll");
	private TMP_Text RedeemFileText => screen.Get<Button>("redeemFile").GetComponentInChildren<TMP_Text>();
	private TMP_InputField Name => screen.Get<TMP_InputField>("name");
	private TMP_InputField Description => screen.Get<TMP_InputField>("description");
	private TMP_InputField Cost => screen.Get<TMP_InputField>("cost");
	private TMP_InputField Delay => screen.Get<TMP_InputField>("delay");
	private TMP_InputField Colour => screen.Get<TMP_InputField>("colour");
	private TMP_InputField Rename => screen.Get<TMP_InputField>("rename");
	private TMP_Dropdown Select => screen.Get<TMP_Dropdown>("select");
	private Image LangDimmer => screen.Get<Image>("langDimmer");
	private TMP_Dropdown Language => screen.Get<TMP_Dropdown>("language");

	private void RefreshRedeems()
	{
		Plugin.Logger.LogInfo("Refreshing redeems...");
		screen.ClearSpawned("redeem");
		foreach (var redeem in Integrations.Redeems)
		{
			var item = screen.Spawn("redeem");
			item.SetText("redeem", redeem.Name + "  <size=75%><alpha=#50>" + Plugin.pseudonyms[redeem.Id]);
		}
		Plugin.Logger.LogInfo("Redeems refreshed!");
	}

	// connect
	private void OnConnect(bool isOn)
	{
		if (!Plugin.SaveOAuthToken)
			PlayerPrefs.DeleteKey($"{Plugin.GUID}.OAuthToken");
		if (isOn)
			Plugin.Instance.Connect();
		else
			Plugin.Instance.Disconnect();
	}

	// savekey
	private void OnStayLoggedIn(bool isOn)
	{
		Plugin.SaveOAuthToken = isOn;
	}

	// update
	private void OnUpdateRedeems()
	{
		Plugin.Instance.Refresh();
	}

	// newRedeem
	private void OnNewRedeem(int index)
	{
		NewRedeem.SetValueWithoutNotify(0);
		string name = Plugin.NameCheck([.. Integrations.Redeems.Select(p => p.Name)], Integrations.Registry[index - 1].Value.Name);
		Integrations.Redeems.Add(Integrations.Registry[index - 1].Value);
		Integrations.Redeems.Last().Name = name;
		var item = screen.Spawn("redeem");
		item.SetText("redeem", Integrations.Registry[index - 1].Value.Name + "  <size=75%><alpha=#50>" + Plugin.pseudonyms[Integrations.Registry[index - 1].Value.Id]);
	}

	// redeem
	private void OnEdit(CUCoreUIItem item)
	{
		SettingsScroll.gameObject.SetActive(true);
		Index = item.Index;
		Name.text = Integrations.Redeems[Index].Name;
		Description.text = Integrations.Redeems[Index].Description;
		Cost.text = Integrations.Redeems[Index].Cost.ToString();
		Delay.text = Integrations.Redeems[Index].Delay.ToString();
		Colour.text = Integrations.Redeems[Index].Colour;

		screen.ClearSpawned("dropdownPanel");
		screen.ClearSpawned("sliderPanel");
		screen.ClearSpawned("toggle");
		screen.ClearSpawned("inputPanel");
		Additionals = 0;
		dropdowns.Clear();
		sliders.Clear();
		sliderObjects.Clear();
		toggles.Clear();
		textFields.Clear();

		foreach (var custom in Integrations.Redeems[Index].CustomValues)
			switch (custom)
			{
				case Integrations.Dropdown Dropdown:
					var dropdownitem = screen.Spawn("dropdownPanel");
					dropdownitem.SetText("dropdownText", Dropdown.Label);

					var dropdown = dropdownitem.Get<TMP_Dropdown>("dropdown");
					dropdown.AddOptions(Dropdown.Options.ToList());
					dropdown.SetValueWithoutNotify(Dropdown.Value);
					dropdown.RefreshShownValue();
					dropdowns.Add(Additionals++);
					break;
				case Integrations.Slider Slider:
					var slideritem = screen.Spawn("sliderPanel");
					sliderObjects.Add(slideritem);
					sliderFormats.Add(Slider.Format);
					slideritem.SetText("sliderText", Slider.Label);
					slideritem.SetText("sliderValue", Slider.Value.ToString(Slider.Format));

					var slider = slideritem.Get<Slider>("slider");
					slider.minValue = Slider.Min;
					slider.maxValue = Slider.Max;
					slider.SetValueWithoutNotify(Slider.Value);
					sliders.Add(Additionals++);
					break;
				case Integrations.Toggle Toggle:
					var toggleitem = screen.Spawn("toggle");
					toggleitem.SetText("toggle", Toggle.Label);

					var toggle = toggleitem.Get<Toggle>("toggle");
					toggle.SetIsOnWithoutNotify(Toggle.Value);
					toggles.Add(Additionals++);
					break;
				case Integrations.InputField TextField:
					var textFielditem = screen.Spawn("inputPanel");
					textFielditem.SetText("inputText", TextField.Label);

					var inputfield = textFielditem.Get<TMP_InputField>("inputField");   //need to find this
					inputfield.text = TextField.Value;
					textFields.Add(Additionals++);
					break;
			}
	}

	// remove
	private void OnRemove(CUCoreUIItem item)
	{
		Integrations.Redeems.RemoveAt(item.Index);
		item.Destroy();
	}

	// save
	private void OnSave()
	{
		Plugin.SaveRedeems(Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value]);
	}

	// name
	private void OnInputName(string text)
	{
		if (text == Integrations.Redeems[Index].Name)
			return;
		text = Plugin.NameCheck([.. Integrations.Redeems.Select(p => p.Name)], Integrations.Redeems[Index].Name);
		Integrations.Redeems[Index].Name = text;
		if (text != Name.text)
			Name.SetTextWithoutNotify(text);
	}

	// description
	private void OnInputDescrcription(string text)
	{
		Integrations.Redeems[Index].Description = text;
	}

	// cost
	private void OnInputPoints(string text)
	{
		Integrations.Redeems[Index].Cost = Convert.ToInt32(text);
	}

	// delay
	private void OnInputDelay(string text)
	{
		Integrations.Redeems[Index].Delay = Convert.ToInt32(text);
	}

	// colour
	private void OnInputColour(string text)
	{
		Integrations.Redeems[Index].Colour = text;
	}

	// dropdown
	private void OnDropdown(int index, CUCoreUIItem item)
	{
		Integrations.Redeems[Index].CustomValues[dropdowns[item.Index]].Value = index;
	}

	// slider
	private void OnSlider(float value, CUCoreUIItem item)
	{
		Integrations.Redeems[Index].CustomValues[sliders[item.Index]].Value = value;
		sliderObjects[item.Index].SetText("sliderValue", ((float)Integrations.Redeems[Index].CustomValues[sliders[item.Index]].Value).ToString(sliderFormats[item.Index]));
	}
	// toggle
	private void OnToggle(bool isOn, CUCoreUIItem item)
	{
		Integrations.Redeems[Index].CustomValues[toggles[item.Index]].Value = isOn;
	}

	// input
	private void OnTextInput(string text, CUCoreUIItem item)
	{
		Integrations.Redeems[Index].CustomValues[textFields[item.Index]].Value = text;
	}

	// rename
	private void OnRenameSubmit(string text)
	{
		if (text == Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value])
			return;
		text = Plugin.NameCheck(Plugin.RedeemsFiles, text);
		File.Move(Path.Combine(Plugin.Redeemspath.Value, Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value] + ".txt"), Path.Combine(Plugin.Redeemspath.Value, text + ".txt"));
		Select.options[Plugin.CurrentRedeems.Value] = new TMP_Dropdown.OptionData(text);
		Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value] = text;
		RedeemFileText.text = text;
		Select.RefreshShownValue();
	}
	// select
	private void OnSelect(int index)
	{
		Plugin.Logger.LogInfo("Changing current Redeems file...");
		Plugin.CurrentRedeems.Value = index;
		RedeemFileText.text = Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value];
		Rename.SetTextWithoutNotify(Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value]);
		Plugin.LoadRedeems(Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value]);
		Plugin.Logger.LogInfo("File changed!");

		RefreshRedeems();
	}

	// new
	private void OnNew()
	{
		Plugin.Logger.LogInfo("Making a new Redeems file...");
		string name = Plugin.NameCheck(Plugin.RedeemsFiles, "new redeems");

		File.Create(Path.Combine(Plugin.Redeemspath.Value, name + ".txt")).Dispose();

		Plugin.CurrentRedeems.Value = Plugin.RedeemsFiles.Count;
		Plugin.RedeemsFiles.Add(name);

		RedeemFileText.text = name;
		Select.options.Add(new TMP_Dropdown.OptionData(name));
		Select.SetValueWithoutNotify(Select.options.Count - 1);
		Select.RefreshShownValue();
		Rename.SetTextWithoutNotify("new redeems");
		Plugin.Logger.LogInfo($"Current Redeems set to \"{name}.txt\"!");

		Plugin.LoadRedeems(name);
		RefreshRedeems();
	}

	// delete
	private void OnDelete()
	{
		if (Select.options.Count == 1)  //deny so nothing breaks
			return;
		File.Delete(Path.Combine(Plugin.Redeemspath.Value, Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value] + ".txt"));

		Plugin.RedeemsFiles.RemoveAt(Plugin.CurrentRedeems.Value);
		Select.options.RemoveAt(Plugin.CurrentRedeems.Value);
		Plugin.CurrentRedeems.Value -= 1;

		Select.SetValueWithoutNotify(Plugin.CurrentRedeems.Value);
		RedeemFileText.text = Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value];
		Rename.SetTextWithoutNotify(Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value]);
		Plugin.LoadRedeems(Plugin.RedeemsFiles[Plugin.CurrentRedeems.Value]);

		RefreshRedeems();
	}
	// language
	private void OnLanguage(int index)
	{
		Plugin.LoadLanguage(index);
		Open();
		LangDimmer.gameObject.SetActive(true);
	}
}