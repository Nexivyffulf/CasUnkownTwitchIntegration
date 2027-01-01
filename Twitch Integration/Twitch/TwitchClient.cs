using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using TwitchLib.Api;
using TwitchLib.Api.Core.Enums;
using TwitchLib.EventSub.Websockets;
using TwitchLib.EventSub.Websockets.Core.EventArgs;
using TwitchLib.EventSub.Core.EventArgs.Channel;
using TwitchLib.Api.Helix.Models.ChannelPoints.CreateCustomReward;
using TwitchLib.Api.Helix.Models.ChannelPoints.UpdateCustomReward;
using UnityEngine;
using System.Linq;

namespace TwitchIntegration.Twitch;

internal class TwitchClient : IDisposable
{
	public static bool RunningState = Application.runInBackground;
	public bool Connected = false;
	public readonly TwitchAPI Api;
	private readonly string ChannelId;
	private readonly EventSubWebsocketClient eventSub;
	private bool disposed;

	public class Redemption(string userName, string title)
	{
		public string Username = userName;
		public string Title = title;
	}
	public ConcurrentQueue<Redemption> RedemptionQueue = [];
	private static readonly Dictionary<string, string> Redemptions = [];
	private static readonly Dictionary<string, string> RedeemTitleIds = [];
	private string SpawnElderTitle = "Spawn Thornback Elder";  //Fake titles
	private string StrokifyTitle = "Give Stroke";

	public TwitchClient(TwitchAPI api, EventSubWebsocketClient eventSub, string channelId)  //here
	{
		Api = api;
		ChannelId = channelId;
		this.eventSub = eventSub;

		this.eventSub.ErrorOccurred += async (_, args) => Plugin.Logger.LogError(args.Message + "\n" + args.Exception);
		this.eventSub.WebsocketConnected += OnConnected;
		this.eventSub.WebsocketDisconnected += OnDisconnected;
		this.eventSub.ChannelPointsCustomRewardRedemptionAdd += OnRedemption;
	}
	public Task<bool> Connect()
	{
		return eventSub.ConnectAsync();
	}
	private async Task OnConnected(object sender, WebsocketConnectedArgs e)
	{
		Connected = true;
		await CreateRedeems();

		await Api.Helix.EventSub.CreateEventSubSubscriptionAsync(
			"channel.channel_points_custom_reward_redemption.add", "1",
			new() { { "broadcaster_user_id", ChannelId } },
			EventSubTransportMethod.Websocket,
			eventSub.SessionId);
	}
	private async Task OnDisconnected(object sender, EventArgs e)
	{
		int delay = 1000;
		while (!await eventSub.ReconnectAsync() && !disposed)
		{
			await Task.Delay(delay);
			delay = Math.Min(delay * 2, 30000);
		}
	}
	private async Task OnRedemption(object sender, ChannelPointsCustomRewardRedemptionArgs e)
	{
		if (Redemptions.ContainsKey(e.Payload.Event.Reward.Title.ToLower()))
		{
			Plugin.Logger.LogInfo("NEW REDEMPION DING DING DING!!");
			RedemptionQueue.Enqueue(new Redemption(e.Payload.Event.UserName, e.Payload.Event.Reward.Title));
		}
	}
	public void Update()
	{
		if (!PauseHandler.paused) //Only when you are playing
			if (RedemptionQueue.TryDequeue(out Redemption redemption)) //Seperate so it doesn't remove
			{
				Plugin.Logger.LogInfo("Trying redemption...");
				if (PlayerCamera.main)
				{
					bool fulfilled = false;
					string[] redeem = redemption.Title[0] == ':' ? redemption.Title.Substring(1).ToLower().Split(' ') : Redemptions[redemption.Title.ToLower()].Split(' ');
					switch (redeem[0])
					{
						case "amputate":
							fulfilled = Integrations.integrations.Amputate(redeem.Length == 2);
							break;
						case "braindamage":
							fulfilled = Integrations.integrations.BrainDamage();
							break;
						case "command":
							if (redeem.Length > 1)
								fulfilled = Integrations.integrations.Command(string.Join(" ", redeem.Skip(1)));
							break;
						case "disfigure":
							fulfilled = Integrations.integrations.Disfigure();
							break;
						case "drainbatteries":
							fulfilled = Integrations.integrations.DrainBatteries();
							break;
						case "earthquake":
							fulfilled = Integrations.integrations.Earthquake();
							break;
						case "feed":
							if (redeem.Length == 3)
								fulfilled = Integrations.integrations.Feed(Convert.ToInt32(redeem[1]), Convert.ToInt32(redeem[2]));
							break;
						case "give":
							if (redeem.Length == 2)
								fulfilled = Integrations.integrations.Give(redeem[1]);
							break;
						case "giverandom":
							fulfilled = Integrations.integrations.GiveRandom(redeem.Length < 2 ? 0 : Convert.ToInt32(redeem[2]));
							break;
						case "heal":
							fulfilled = Integrations.integrations.Heal();
							break;
						case "light":
							fulfilled = Integrations.integrations.Light(redeem[1]);
							break;
						case "opiate":
							if (redeem.Length == 4)
								fulfilled = Integrations.integrations.Opiate(Convert.ToInt32(redeem[1]), Convert.ToInt32(redeem[2]), Convert.ToInt32(redeem[3]));
							break;
						case "playmusic":
							if (redeem.Length == 1)
								fulfilled = Integrations.integrations.PlayMusic();
							else
								fulfilled = Integrations.integrations.PlayMusic(redeem[1]);
							break;
						case "randomiseliquids":
							fulfilled = Integrations.integrations.RandomiseLiquids([.. redeem.Skip(1).Select(bool.Parse)]);
							break;
						case "spawnelder":
							fulfilled = Integrations.integrations.SpawnElder(redeem.Length == 2);
							break;
						case "spawnnearby":
							if (redeem.Length > 1)
								fulfilled = Integrations.integrations.SpawnNearby([.. redeem.Skip(1)]);
							break;
						case "strokify":
							fulfilled = Integrations.integrations.Strokify(redeem.Length == 2);
							break;
						case "swaphands":
							fulfilled = Integrations.integrations.Swaphands();
							break;
						case "swapkeybinds":
							fulfilled = Integrations.integrations.SwapKeyBinds(redeem.Length == 2);
							break;
						case "teleport":
							fulfilled = Integrations.integrations.Teleport();
							break;
						case "trip":
							fulfilled = Integrations.integrations.Trip();
							break;
						case "unchipped":
							fulfilled = Integrations.integrations.Unchipped();
							break;
						default:
							fulfilled = Integrations.integrations.CustomRedeem(redeem);   //For other mods if they so wish, you need to be on redeems to get here
							break;
					}
					if (fulfilled == true)
					{
						Plugin.Logger.LogInfo($"Redeem \"{redemption.Title}\" from {redemption.Username} fullfilled!");
						if (redeem[0] == "spawnelder" && redeem[1] == "fake")
							redemption.Title = SpawnElderTitle;
						else if (redeem[0] == "spawnelder" && redeem[1] == "fake")
							redemption.Title = StrokifyTitle;
						TILogToConsole($"{redemption.Username} has redeemed {redemption.Title}!");
					}
					else
						Plugin.Logger.LogError($"Incorrect prompt \"{redemption.Title}\".");
				}
				else
					Plugin.Logger.LogInfo("Skipping Redemption.");
			}
	}
	public async Task CreateRedeems()
	{
		try
		{
			Plugin.Logger.LogInfo("Adding Redeems to channel...");
			Integrations.Integration integration;
			Redemptions.Clear();
			CreateCustomRewardsRequest requestnew;
			UpdateCustomRewardRequest requestupdate;
			var RewardsList = await Api.Helix.ChannelPoints.GetCustomRewardAsync(ChannelId);
			RedeemTitleIds.Clear();
			foreach (var reward in RewardsList.Data)
				RedeemTitleIds.Add(reward.Title, reward.Id);

			for (int i = 0; i > Integrations.Redeems.Count; i++)
			{
				integration = Integrations.Redeems[i];
				if (Plugin.AutomaticRedeemHandling.Value && Connected)
				{
					if (integration.Id == "spawnelder")
						SpawnElderTitle = integration.Name;  //Save name of real spawnelder
					if (integration.Id == "strokify")
						StrokifyTitle = integration.Name;  //Save name of real strokify
					if (RedeemTitleIds.ContainsKey(integration.Name))   //If they already exist, just enable
					{
						requestupdate = new() { IsEnabled = true };
						await Api.Helix.ChannelPoints.UpdateCustomRewardAsync(ChannelId, RedeemTitleIds[integration.Name], requestupdate);
					}
					else
					{
						requestnew = new()
						{
							Title = integration.Name,
							Prompt = integration.Description,
							Cost = integration.Cost,
							IsGlobalCooldownEnabled = integration.Delay > 0,
							GlobalCooldownSeconds = integration.Delay > 0 ? integration.Delay : null,
							BackgroundColor = integration.Colour,
							IsEnabled = true
						};
						await Api.Helix.ChannelPoints.CreateCustomRewardsAsync(ChannelId, requestnew);
					}
				}
				Redemptions.Add(integration.Name.ToLower(), integration.Id);
			}
			Plugin.Logger.LogInfo("Redeems added!");
		}
		catch (Exception e)
		{
			Plugin.Logger.LogError("Exception: " + e.Message);
		}
	}
	public async Task KILLRedeems()
	{
		if (Connected && Plugin.AutomaticRedeemHandling.Value)
		{
			Plugin.Logger.LogInfo("Murdering redeems...");
			if (Plugin.HideRedeemsOnQuit.Value)
			{
				foreach (var redeem in RedeemTitleIds)  //Hide redeems
					if (Redemptions.ContainsKey(redeem.Key))
						await Api.Helix.ChannelPoints.UpdateCustomRewardAsync(ChannelId, redeem.Value, new() { IsEnabled = false });
			}
			else
				foreach (var redeem in RedeemTitleIds)  //KILL REDEEMS
					if (Redemptions.ContainsKey(redeem.Key))
						await Api.Helix.ChannelPoints.DeleteCustomRewardAsync(ChannelId, redeem.Value);
			Plugin.Logger.LogInfo("Redeems murdered!!");
		}
	}

	private void TILogToConsole(string text)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(Time.realtimeSinceStartup);
		ConsoleScript.instance.logs.Add("[<alpha=#55>" + timeSpan.ToString("mm\\:ss") + "<alpha=#FF>] " + text);
		if (ConsoleScript.instance.logs.Count > 100)
			ConsoleScript.instance.logs.RemoveAt(0);
		if (ConsoleScript.instance.active)
			ConsoleScript.instance.logText.text = string.Join("\n", ConsoleScript.instance.logs);
	}
	public void Dispose()
	{
		if (disposed)
			return;
		disposed = true;
		Application.runInBackground = RunningState;
		eventSub?.DisconnectAsync().ContinueWith(delegate (Task<bool> task)
		{
			if (!task.Result)
				Plugin.Logger.LogError("Failed to disconnect from EventSub.");
		});
	}
}