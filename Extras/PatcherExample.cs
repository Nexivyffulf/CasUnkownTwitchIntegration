//At the top of your plugin, you'll need to find the dll and add TwitchIntegration as a reference
[BepInDependency("Nexivyffulf.TwitchIntegration", BepInDependency.DependencyFlags.SoftDependency)]
//Your plugin
//...
[HarmonyPatch()]    //Makes Harmony run this patch
class Integration_Patcher
{
    static bool Prepare()   //Runs before attempting to patch
    {
        return Chainloader.PluginInfos.ContainsKey("Nexivyffulf.TwitchIntegration");    //Checks if this mod exists and stops patching if not
    }
    static MethodBase TargetMethod()    //The method you want to patch
    {
        TwitchIntegration.Integrations.integrations.Registry.Add(
            new(
			"myredeemId", new() {    //Used for indexing, make sure it is unique   
				Id = "myredeemId",
				Name = "mydefaultname",    //A default name for when it is added
		 		Description = "mydefaultdescription",    //A default description for when it is added
				CustomValues = []}));    //Extra Settings you want
        return AccessTools.Method(typeof(TwitchIntegration.Integrations), nameof(TwitchIntegration.Integrations.CustomRedeem));
    }
    static void Postfix(string[] redeem, ref bool __result) //When one is redeemed, its arguments will show up as list
    {
        if(redeem[0] == "myredeemId") //Check if it is yours
        {
            //Your redeem code goes here
            //...
            __result = true;    //Set to true if you succeeded
        }
    }
}
