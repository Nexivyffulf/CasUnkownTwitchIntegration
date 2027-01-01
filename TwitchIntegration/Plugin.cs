using System;
using System.IO;
using System.Collections;
using System.Collections.Immutable;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Configuration;
using HarmonyLib;
using TwitchIntegration.Twitch;
using UnityEngine;
using UnityEngine.Networking;

namespace TwitchIntegration;

[BepInDependency("CasualtiesMP")]
[BepInPlugin(GUID, MODNAME, VERSION)]
public class Plugin : BaseUnityPlugin
{
	public const string GUID = "Nexivyffulf.TwitchIntegration";
	public const string MODNAME = "TwitchIntegration";
	public const string VERSION = "0.4.1";
	internal static new ManualLogSource Logger;
	private readonly Harmony _harmony = new(GUID);
	internal static ConfigEntry<int> CurrentLang;
	internal static ConfigEntry<bool> AutomaticRedeemHandling;
	internal static ConfigEntry<bool> HideRedeemsOnQuit;
	internal static ConfigEntry<int> CurrentRedeems;
	internal static ConfigEntry<string> Redeemspath;

	public static Plugin Instance { get; private set; } = null;
	private static TwitchClient Client;
	private static OAuthLogin _login;
	public static bool IsConnected => Client?.Connected ?? false;
	public static IntegrationMenu integrationMenu;
	public static bool SaveOAuthToken = PlayerPrefs.HasKey($"{GUID}.OAuthToken");
	public static readonly List<string> RedeemsFiles = [];
	public static string[] Languages = ["English - Nexivyffluf", "Françias - Nexivyffluf"];
	public static Dictionary<string, string> pseudonyms = [];
	private static bool tryingToQuit = false;

	private static List<Integrations.Integration> Redeems => Integrations.Redeems;   //For readablility
	public void Awake()
	{
		Logger = base.Logger;
		Instance = this;
		Integrations.integrations = new();
		integrationMenu = new();

		CurrentLang = Config.Bind("Settings",
			"Current Language:",
			0,
			"Index of the language currently active.");

		AutomaticRedeemHandling = Config.Bind("Settings",
			"Automatically Handle Redeems:",
			true,
			"Will create and dispose of the redeems for you.");

		HideRedeemsOnQuit = Config.Bind("Settings",
			"Should redeems be hidden instead of killed:",
			false,
			"Lets you keep modified reward settings, like a picture, max per stream, max per person...");

		CurrentRedeems = Config.Bind("Settings",
			"Current Redeems file:",
			0,
			"Index of the redeems file you were last using, in alphabetical order.");

		Redeemspath = Config.Bind("File paths",
			"Redeems",
			"",
			"The path to Redeems to not waste time looking for it on startup.");

		if (!Directory.Exists(Redeemspath.Value))
		{
			Logger.LogInfo("Finding Companion files.");
			string[] directories = Directory.GetDirectories(Path.Combine(AppContext.BaseDirectory, "BepInEx"), "*", SearchOption.AllDirectories);
			bool found = false;
			foreach (string path in directories)
				if (path.Contains("Redeems"))
				{
					Redeemspath.Value = path.Remove(0, AppContext.BaseDirectory.Length + 1);
					Logger.LogInfo("Found Redeems!");
					found = true;
					break;
				}
			if (!found)
			{
				Logger.LogError("Missing Redeems Directory!");
				Logger.LogInfo("Making a new one... -w-");
				string[] files = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "BepInEx"), "*.txt");
				foreach (string path in files)
					if (path.Contains("TwitchIntegration.dll"))
					{
						Directory.CreateDirectory(path);
						Logger.LogInfo("Placed Redeems next to TwitchIntegration.dll!");
						break;
					}
			}
		}
		foreach (string redeems in Directory.EnumerateFiles(Redeemspath.Value, "*.txt"))
			RedeemsFiles.Add(Path.GetFileName(redeems).Remove(Path.GetFileName(redeems).Length - 4));

		if (RedeemsFiles.Count <= CurrentRedeems.Value)
			CurrentRedeems.Value = 0;

		LoadRedeems(RedeemsFiles[CurrentRedeems.Value]);

		StartCoroutine(LoadAllMusic());

		Application.wantsToQuit += OnWantsToQuit;

		_harmony.PatchAll();
		Logger.LogInfo($"Plugin {MODNAME} is loaded!");
	}
	private IEnumerator LoadAllMusic()
	{
		string[] files = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "CasualtiesUnknown_Data", "custommusic"), "*.*");
		string[] array = files;
		foreach (string file in array)
		{
			if (!file.EndsWith(".mp3") && !file.EndsWith(".wav") && !file.EndsWith(".ogg"))
			{
				continue;
			}
			string uri = "file://" + file;
			using UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.UNKNOWN);
			yield return www.SendWebRequest();
			if (www.result == UnityWebRequest.Result.Success)
			{
				AudioClip content = DownloadHandlerAudioClip.GetContent(www);
				Integrations.integrations.clips.Add(content);
			}
			else
				Logger.LogError("Failed to load: " + file);
		}
	}
	public static void LoadRedeems(string file)
	{
		Logger.LogInfo($"Loading {file}...");
		file += ".txt";
		Redeems.Clear();
		if (!File.Exists(Path.Combine(Redeemspath.Value, file)))
		{
			Logger.LogError($"\"{file}\" does not exist.");
			return;
		}
		string[] tpcdhr;
		string[] redeem;

		var comparer = Comparer<KeyValuePair<string, Integrations.Integration>>.Create((x, y) => StringComparer.Ordinal.Compare(x.Key, y.Key));

		Integrations.Registry.Sort(comparer);   //Sorted for speed
		foreach (string line in File.ReadLines(Path.Combine(Redeemspath.Value, file)))
		{
			try
			{
				tpcdhr = line.Split(':');
				redeem = tpcdhr[5].Split(' ');

				Redeems.Add(new(Integrations.Registry[Integrations.Registry.BinarySearch(new KeyValuePair<string, Integrations.Integration>(redeem[0], null!), comparer)].Value));
				Redeems.Last().Name = tpcdhr[0];
				Redeems.Last().Description = tpcdhr[1];
				Redeems.Last().Cost = Convert.ToInt32(tpcdhr[2]);
				Redeems.Last().Delay = Convert.ToInt32(tpcdhr[3]);
				Redeems.Last().Colour = tpcdhr[4];
				Logger.LogInfo(Redeems.Last().Name);
				for (int i = 0; i < Redeems.Last().CustomValues.Length; i++)
				{
					switch (Redeems.Last().CustomValues[i])
					{
						case Integrations.Dropdown:
							Redeems.Last().CustomValues[i].Value = (i < redeem.Length) ? Convert.ToInt32(redeem[i + 1]) : Redeems.Last().CustomValues[i].Value;
							break;
						case Integrations.Slider:
							Redeems.Last().CustomValues[i].Value = (i < redeem.Length) ? Convert.ToSingle(redeem[i + 1]) : Redeems.Last().CustomValues[i].Value;
							break;
						case Integrations.Toggle:
							Redeems.Last().CustomValues[i].Value = (i < redeem.Length) ? Convert.ToBoolean(redeem[i + 1]) : Redeems.Last().CustomValues[i].Value;
							break;
						case Integrations.InputField:
							Redeems.Last().CustomValues[i].Value = (i < redeem.Length) ? redeem[i + 1] : Redeems.Last().CustomValues[i].Value;
							break;
					}
				}
			}
			catch (Exception e)
			{
				Logger.LogError($"Redeem failed to load: {e.Message}");
			}
		}
		Logger.LogInfo($"Finished Loading {file}!");
	}
	public static void SaveRedeems(string file)
	{
		file += ".txt";
		Logger.LogInfo($"Saving current redeems to {file}...");

		List<string> redeemstring = new List<string>(Redeems.Count);
		foreach (var redeem in Redeems)
		{
			redeemstring.Add(string.Join(":",
				redeem.Name,
				redeem.Description,
				redeem.Cost.ToString(),
				redeem.Delay.ToString(),
				redeem.Colour,
				redeem.Id));
			Logger.LogInfo(redeemstring.Last());
			foreach (var custom in redeem.CustomValues)
				switch (custom)
				{
					case Integrations.Dropdown:
						redeemstring[redeemstring.Count - 1] += " " + custom.Value;
						break;
					case Integrations.Slider:
						redeemstring[redeemstring.Count - 1] += " " + custom.Value;
						break;
					case Integrations.Toggle:
						redeemstring[redeemstring.Count - 1] += " " + custom.Value;
						break;
					case Integrations.InputField:
						redeemstring[redeemstring.Count - 1] += " " + custom.Value;
						break;
				}
		}
		File.WriteAllLines(Path.Combine(Redeemspath.Value, file), redeemstring);
		Logger.LogInfo($"Redeems have been saved!");
	}
	public static string NameCheck(List<string> names, string name)
	{
		int duplicate = 1;
		while (names.Contains(name))
		{
			if (name.EndsWith($"({duplicate})"))
				name.Remove(name.Length - 3);
			duplicate++;
			name += $"({duplicate})";
		}
		return name;
	}
	public static void LoadLanguage(int lang = -1)
	{
		Logger.LogInfo("Adding localization...");
		if (lang < 0)
			lang = 0;
		CurrentLang.Value = lang;

		Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("TwitchIntegration.Assets." + Languages[lang] + ".json");
		TILanguage language = JsonSerializer.Deserialize<TILanguage>(stream);

		pseudonyms = language.Pseudonyms;
		foreach(KeyValuePair<string, string> pair in language.Menu)
			Locale.currentLang.other[pair.Key] = pair.Value;

		Logger.LogInfo("Localization added!");
	}
	public void Connect()
	{
		if (Client != null)
		{
			Client?.Dispose();
			Client = null;
		}
		else
		{
			_login = new OAuthLogin();

			_login.Success += client =>
			{
				Logger.LogInfo("Successfully logged into Twitch!");
				Client = client;
				_login = null;

				if (SaveOAuthToken)
					PlayerPrefs.SetString($"{GUID}.OAuthToken", client.Api.Settings.AccessToken);
			};
			_login.Failure += () =>
			{
				Logger.LogError("Failed to log into Twitch!");
				integrationMenu.Connect.SetIsOnWithoutNotify(false);
				_login = null;
			};
		}
	}
	public string TestingHook(string test)
	{
		if (!Client.Connected)
			return "You must at least be connected.";
		Client.RedemptionQueue.Enqueue(new TwitchClient.Redemption("You", ':' + test));
		return $"Testing Redeem: {test}";
	}
	public void Revert()
	{
		Logger.LogInfo("Reverting permanent redeem effects...");
		foreach (KeyValuePair<string, KeyCode> bind in Integrations.originalKeyBinds)
			KeyBinds.CacheBind(new SettingKeybind { name = bind.Key, value = bind.Value, apply = delegate { }, category = Setting.SettingCategory.Input });
		Integrations.originalKeyBinds = [];
		Integrations.integrations.Stutter = false;
		Liquids.Registry = Integrations.originalliquids;
		Logger.LogInfo("Reverted!");
	}
	public async void Refresh()
	{
		if (!Client.Connected)
			Logger.LogError("Can't refresh redeens if not connected.");
		await Client.KILLRedeems();
		await Client.CreateRedeems();
	}
	private bool OnWantsToQuit()
	{
		Logger.LogInfo("Cleaning up.");
		tryingToQuit = true;
		if (Client.Connected)
		{
			Application.wantsToQuit -= OnWantsToQuit;
			return true;
		}
		Disconnect();
		return false;
	}
	public async void Disconnect()
	{
		if (AutomaticRedeemHandling.Value && Client.Connected)
			await Client.KILLRedeems();   //RAAAHHH
		Client = null;
		if (tryingToQuit == true)
			Application.Quit();
	}
	public void Update()    //Go my updates
	{
		_login?.Update();
		Client?.Update();
	}
}