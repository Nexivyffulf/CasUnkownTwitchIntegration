using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TwitchIntegration;

public class IntegrationManager
{
    public static Integrations integrations = new();
    public class Redemption(string userName, string title)
    {
        public string Username = userName;
        public string Title = title;
    }
    public ConcurrentQueue<Redemption> RedemptionQueue = [];
    public static Dictionary<string, string> Redemptions;
    public Dictionary<string, string> RedeemTitleIds;
    public string SpawnElderTitle = "Spawn Thornback Elder";  //Fake titles
    public string StrokifyTitle = "Give Stroke";
    public void CallRedeem(Redemption redemption)
    {
        try
        {
            bool fulfilled = false;
            string[] redeem = redemption.Title[0] == ':' ? redemption.Title.Substring(1).ToLower().Split(' ') : Redemptions[redemption.Title.ToLower()].Split(' ');
            switch (integrations.Redeems.IndexOf(redeem[0]))
            {
                case 0:
                    break;
                case 1:
                    fulfilled = integrations.BrainDamage();
                    break;
                case 2:
                    if (redeem.Length > 1)
                        fulfilled = integrations.Command(string.Join(" ", redeem.Skip(1)));
                    break;
                case 3:
                    fulfilled = integrations.DrainBatteries();
                    break;
                case 4:
                    if (redeem.Length == 3)
                        fulfilled = integrations.Feed(Convert.ToInt32(redeem[1]), Convert.ToInt32(redeem[2]));
                    break;
                case 5:
                    if (redeem.Length == 2)
                        if (redeem[1] == "random")
                            fulfilled = integrations.GiveRandomItem(redeem.Length < 3 ? "uwu" : redeem[2]);
                        else
                            fulfilled = integrations.GiveItem(redeem[1]);
                    break;
                case 6:
                    fulfilled = integrations.Light(redeem[1]);
                    break;
                case 7:
                    if (redeem.Length == 4)
                        fulfilled = integrations.Opiate(Convert.ToInt32(redeem[1]), Convert.ToInt32(redeem[2]), Convert.ToInt32(redeem[3]));
                    break;
                case 8:
                    if (redeem.Length == 1)
                        fulfilled = integrations.PlayMusic();
                    else
                        fulfilled = integrations.PlayMusic(redeem[1]);
                    break;
                case 9:
                    fulfilled = integrations.RandomiseLiquids(string.Concat(redeem.Skip(1)));
                    break;
                case 10:
                    fulfilled = integrations.SpawnElder(redeem.Length >= 2);
                    break;
                case 11:
                    fulfilled = integrations.Swaphands();
                    break;
                case 12:
                    fulfilled = integrations.Teleport();
                    break;
                case 13:
                    fulfilled = integrations.Trip();
                    break;
                case 14:
                    fulfilled = integrations.Unchipped();
                    break;
                default:
                    fulfilled = integrations.CustomRedeem(redeem);   //For other mods if they so wish, you need to be on redeems to get here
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
        catch (Exception e)
        {
            Plugin.Logger.LogError("Exception: " + e.Message);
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
}