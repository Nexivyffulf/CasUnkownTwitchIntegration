
using System.Linq;
using CUCoreLib.Helpers;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace TwitchIntegration.Patchers;

[HarmonyPatch(typeof(SettingsMenu), nameof(SettingsMenu.OpenMenu))]
class SettingsMenu_OpenMenu_Patcher
{
	static void Postfix()
	{
		Plugin.Logger.LogInfo("Adding menu button to settings...");
		GameObject TIButton = new();
		TIButton.transform.SetParent(SettingsMenu.instance.transform, false);
		GameObject panel = SettingsMenu.instance.transform.GetChild(0).gameObject;
		RectTransform rectt = panel.GetComponent<RectTransform>();
		TIButton.transform.position = rectt.TransformPoint(new Vector2(rectt.rect.xMin, rectt.rect.yMax));

		Image image = TIButton.AddComponent<Image>();
		image.sprite = AssetLoader.LoadUISprite("Assets.TIButton.png");
		image.rectTransform.pivot = new Vector2(1.15f, 1f);
		image.rectTransform.localScale = new Vector2(0.6f, 0.6f);

		Button button = TIButton.AddComponent<Button>();
		button.onClick.AddListener(Plugin.integrationMenu.Open);
		Plugin.Logger.LogInfo("Menu button Added!");
	}
}

[HarmonyPatch(typeof(Settings), nameof(Settings.LoadSettings))]
class Settings_LoadSettings_Patcher
{
	static void Postfix()   //To catch any mod keybinds as well
	{
		Integrations.keyBindnames.Clear();
		foreach (Setting setting in Settings.settings)
			if (setting is SettingKeybind)
				Integrations.keyBindnames.Add(setting.name);
	}
}

[HarmonyPatch(typeof(Locale), nameof(Locale.LoadLanguage))]
class Locale_LoadLanguage_Patcher
{
	[HarmonyPriority(500)]  //Other mods may be unaware of add being able to force exit all postfixes
	static void Postfix()
	{
		Plugin.Logger.LogInfo("Adding localization...");
		Plugin.Logger.LogInfo("Localization added!");
	}
}

[HarmonyPatch(typeof(ConsoleScript), nameof(ConsoleScript.RegisterAllCommands))]
class ConsoleScript_RegisterAllCommands_Patcher
{
	static void Postfix()
	{
		Plugin.Logger.LogInfo("Adding console commands.");

		ConsoleScript.Commands.Add(new Command("TI_TestRedeem", "Test a redeem via command.", delegate (string[] args)
		{
			Plugin.Logger.LogInfo(Plugin.Instance.TestingHook(string.Join(" ", args.Skip(1))));
		}, null, ("redeem", "redeem syntax")));
		ConsoleScript.Commands.Add(new Command("TI_ResetRedeems", "Clear out permanent effects.", delegate (string[] args)
		{
			Plugin.Instance.Revert();
		}, null));
	}
}

[HarmonyPatch(typeof(PreRunScript), nameof(PreRunScript.StartRun))]
[HarmonyPatch(typeof(PreRunScript), nameof(PreRunScript.StartTutorial))]
class PreRunScript_Startthing_Patcher   //Clean up redeems
{
	static void Prefix()
	{
		Plugin.Instance.Revert();
	}
}

[HarmonyPatch(typeof(Talker), nameof(Talker.brainDamaged), MethodType.Getter)]
class Talker_brainDamaged_Patcher
{
	static void Postfix(ref bool __result)
	{
		__result = __result || Integrations.integrations.Stutter;
	}
}