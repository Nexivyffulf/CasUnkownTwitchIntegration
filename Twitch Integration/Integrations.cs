using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.Rendering.Universal;


namespace TwitchIntegration;

public sealed class Integrations
{
	public static Integrations integrations;
	private Body Expie => PlayerCamera.main.body;   //For readablility
	public class Integration
	{
		public string Id = "";
		public string Name = "new redeem";
		public string Description = "";
		public int Cost = 100;
		public int Delay = 0;
		public string Colour = "#FF00FF";
		public ITIMenuItem[] CustomValues = [];
		public Integration(Integration copy = null) //for making copies I hate you c#
		{
			if (copy != null)
			{
				Id = copy.Id;
				Name = copy.Name;
				Description = copy.Description;
				Cost = copy.Cost;
				Delay = copy.Delay;
				Colour = copy.Colour;

				CustomValues = new ITIMenuItem[copy.CustomValues.Length];
				for (int i = 0; i < copy.CustomValues.Length; i++)  //why can't you be like c/c++
					CustomValues[i] = copy.CustomValues[i].Copy();  //makes them deep copies
			}
		}
	}
	public interface ITIMenuItem
	{
		object Value { get; set; }
		ITIMenuItem Copy();
	}
	public struct Dropdown() : ITIMenuItem
	{
		public string Label = "Dropdown";
		public int Value = 0;
		public string[] Options;
		object ITIMenuItem.Value
		{
			readonly get => Value;
			set => Value = (int)value;
		}
		public ITIMenuItem Copy()
		{
			return new Dropdown
			{
				Label = Label,
				Value = Value,
				Options = Options
			};
		}
	}
	public struct Slider() : ITIMenuItem
	{
		public string Label = "Slider";
		public float Value = 50f;
		public float Min = 0f;
		public float Max = 100f;
		public string Format = "F1";
		object ITIMenuItem.Value
		{
			readonly get => Value;
			set => Value = (float)value;
		}
		public ITIMenuItem Copy()
		{
			return new Slider
			{
				Label = Label,
				Value = Value,
				Min = Min,
				Max = Max,
				Format = Format
			};
		}
	}
	public struct Toggle() : ITIMenuItem
	{
		public string Label = "Toggle";
		public bool Value = false;
		object ITIMenuItem.Value
		{
			readonly get => Value;
			set => Value = (bool)value;
		}
		public ITIMenuItem Copy()
		{
			return new Toggle
			{
				Label = Label,
				Value = Value
			};
		}
	}
	public struct InputField() : ITIMenuItem
	{
		public string Label = "Text";
		public string Value = "";
		object ITIMenuItem.Value
		{
			readonly get => Value;
			set => Value = (string)value;
		}
		public ITIMenuItem Copy()
		{
			return new InputField
			{
				Label = Label,
				Value = Value
			};
		}
	}
	public static List<Integration> Redeems = [];
	public static readonly ImmutableArray<KeyValuePair<string, Integration>> Registry =
	[
		new(
			"amputate", new() {
				Id = "amputate",
				Name = "Amputate random limb",
		 		Description = "Cut off one of my limbs.",
				CustomValues = [
					new Toggle {
						Label = "Soup",
						Value = false}]
		}), new(
			"braindamage", new() {
				Id = "braindamage",
				Name = "Random braindamage effect",
		 		Description = "Play a random braindamage effect."
		}), new(
			"command", new() {
				Id = "command",
				Name = "Command",
		 		Description = "Make me say UwU~",
				CustomValues = [
					new InputField {
						Label = "Command",
						Value = "talk UwU~"}]
		}), new(
			"disfigure", new() {
				Id = "disfigure",
				Name = "Disfigure",
		 		Description = "Hit me in the face."
		}), new(
			"drainbatteries", new() {
				Id = "drainbatteries",
				Name = "Drain Batteries",
		 		Description = "Drain a 33% of all my bateries."
		}), new(
			"earthquake", new() {
				Id = "earthquake",
				Name = "Earthquake",
		 		Description = "Start an earthquake if possible."
		}), new(
			"feed", new() {
				Id = "feed",
				Name = "Feed",
		 		Description = "Feed me Seymour.",
				CustomValues = [
					new Slider {
						Label = "Hunger",
						Value = 10f,
						Min = -20f,
						Max = 20f
				},
					new Slider {
						Label = "Thrist",
						Value = 0f,
						Min = -20f,
						Max = 20f}]
		}), new(
			"give", new() {
				Id = "give",
				Name = "Fent",
		 		Description = "Help further my addiction.",
				CustomValues = [
					new InputField {
						Label = "Item",
						Value = "fentanyl"}]
		}), new(
			"giverandom", new() {
				Id = "giverandom",
				Name = "Random item",
		 		Description = "Give me a random item.",
				CustomValues = [
					new Dropdown {
						Label = "Category",
						Options = [
							"random",
							"medical",
							"food",
							"water",
							"tool",
							"drug",
							"container",
							"utility",
							"custom"]}]
		}), new(
			"heal", new() {
				Id = "heal",
				Name = "Heal",
		 		Description = "How kind of you."
		}), new(
			"light", new() {
				Id = "light",
				Name = "Lights",
		 		Description = "Who is messing with the light switch?",
				CustomValues = [
					new Dropdown {
						Label = "Ambient Light",
						Options = [
							"random",
							"none",
							"enough",
							"bright"]}]
		}), new(
			"opiate", new() {
				Id = "opiate",
				Name = "Opiate Cravings",
		 		Description = "*hypnotizes you* you should use the fent you just got.",
				CustomValues = [
					new Slider {
						Label = "Opiate",
						Value = 10f,
						Min = -100f,
						Format = "F0"
				},
					new Slider {
						Label = "Tolerance",
						Value = 10f,
						Min = -100f,
						Format = "F0"
				},
					new Slider {
						Label = "Antagonist",
						Value = 0f,
						Min = -100f,
						Format = "F0"}]
		}), new(
			"playmusic", new() {
				Id = "playmusic",
				Name = "Random music",
		 		Description = "Play a random song.",
				CustomValues = [
					new Toggle {
						Label = "Random",
						Value = true
				},
					new InputField{
						Label = "Song"}]
		}), new(
			"randomiseliquids", new() {
				Id = "randomiseliquids",
				Name = "Randomize Liquids",
		 		Description = "Shuffle almost all liquids in the game.",
				CustomValues = [
					new Toggle {
						Label = "Include Dangerous",
						Value = false
				},
					new Toggle {
						Label = "Name & desc",
						Value = true
				},
					new Toggle {
						Label = "Colour",
						Value = true
				},
					new Toggle {
						Label = "Value",
						Value = true
				},
					new Toggle {
						Label = "Drink effect",
						Value = true
				},
					new Toggle {
						Label = "Health Pannel Usage",
						Value = true
				},
					new Toggle {
						Label = "Crafting Qualities",
						Value = true}]
		}), new(
			"spawnelder", new() {
				Id = "spawnelder",
				Name = "Spawn Salad",
		 		Description = "Something wicked this way comes...",
				CustomValues = [
					new Toggle {
						Label = "Fake",
						Value = false}]
		}), new(
			"spawnnearby", new() {
				Id = "spawnnearby",
				Name = "Spawn random spider",
		 		Description = "No you can't roll a salad.",
				CustomValues = [
					new Slider {
						Label = "Minium Radius",
						Value = 10f,
						Format = "F0"
				},
					new Slider {
						Label = "Maximum Radius",
						Value = 50f,
						Format = "F0"
				},
					new InputField {
						Label = "List of Entities",
						Value = "cavetick overgrowntick wallbiter snowstrider thornbackyoung"}]
		}), new(
			"strokify", new() {
				Id = "strokify",
				Name = "Strokify",
		 		Description = "Start a stroke.",
				CustomValues = [
					new Toggle {
						Label = "Fake",
						Value = false}]
		}), new(
			"swaphands", new() {
				Id = "swaphands",
				Name = "Swap hands",
		 		Description = "Swap my current main hand."
		}), new(
			"swapkeybinds", new() {
				Id = "swapkeybinds",
				Name = "Swap keybinds",
		 		Description = "Swap 2 non-movement/mouse keybinds.",
				CustomValues = [(
					new Toggle {
						Label = "Include Primary",
						Value = false})]
		}), new(
			"teleport", new() {
				Id = "teleport",
				Name = "Teleport",
		 		Description = "Teleport me somewhere nearby."
		}), new(
			"trip", new() {
				Id = "trip",
				Name = "Trip",
		 		Description = "Make me comically fall over."
		}), new(
			"unchipped", new() {
				Id = "unchipped",
				Name = "Unchipped",
		 		Description = "Toggle unchipped."
		})
	];
	//Redeems start here
	public bool Give(string item)
	{
		if (Resources.Load(item) == null)
		{
			Plugin.Logger.LogError("Could not find item!");
			return false;
		}
		GameObject gameObject = Utils.Create(item, Expie.transform.position, 0f);
		Expie.StartCoroutine(MagicLight(Expie.transform.position, Color.white, 2f));
		if (gameObject.GetComponent<Item>().Stats.wearable == true)
			Expie.WearWearable(gameObject.GetComponent<Item>());
		else
			for (int i = 0; i < Expie.slots.Length; i++)
				if (Expie.slots[i].canPickUp && !Expie.HoldingItem(i) && !(i == 2 && gameObject.GetComponent<Item>().Stats.HasTag("noautopickup")) && (!gameObject.GetComponent<Item>().Stats.onlyHoldInHands || Expie.slots[i].isHand))
				{
					Expie.PickUpItem(gameObject.GetComponent<Item>(), i, true);
					break;
				}
		return true;
	}
	readonly public List<string> RandomItemRedeems =
	[
		"random",
		"medical",
		"food",
		"water",
		"tool",
		"drug",
		"container",
		"utility",
		"custom"
	];
	public bool GiveRandom(int category)
	{
		if (category == 0)
		{
			List<string> Items = [.. Item.GlobalItems.Keys];    //This should make the odds way more even than how traders do it
			return Give(Items.PickRandom());
		}
		else
			return Give(ItemLootPool.pool[RandomItemRedeems[category]].PickRandom());
	}
	public bool BrainDamage()
	{
		switch (Random.Range(0, 15))
		{
			case 0:
				Expie.talker.Talk(Locale.GetCharacter("hitbycreature"));
				Expie.eyeScareTime = 5f;
				PlayerCamera.main.threatMusicTime = 8f;
				Sound.Play("spiderbite", Expie.transform.position);
				Expie.venomFake += 20f;
				Expie.limbs.Where(x => !x.dismembered && !x.prostheticInfo.hasProsthetic).ToList().PickRandom().pain += 35f;
				Expie.adrenaline += 40f;
				PlayerCamera.main.SetTimeScale(PlayerCamera.SpeedType.Normal, switchSound: false);
				break;
			case 1:
				PlayerCamera.main.radialOpen = !PlayerCamera.main.radialOpen;
				break;
			case 2:
				Expie.UseItemInHand();
				break;
			case 3:
				Expie.Jump();
				break;
			case 4:
				Expie.attackCooldown = 15f;
				PlayerCamera.main.lastAttackCool = 15f;
				break;
			case 5:
				PlayerCamera.main.ToggleWoundView();
				break;
			case 6:
				PlayerCamera.main.OpenCraftScreen();
				break;
			case 7:
				Sound.Play("sonarcharge", Expie.transform.position, twoDimensional: true, pitchShift: false);
				PlayerCamera.main.WarnSoundCannon((Vector2)Expie.transform.position + Random.insideUnitCircle * 64f);
				break;
			case 8:
				Sound.Play("turretsee", Expie.transform.position, twoDimensional: true, pitchShift: false);
				Expie.talker.Talk("..!");
				break;
			case 9:
				Sound.Play("mine", Expie.transform.position);
				break;
			case 10:
				Expie.StartCoroutine(Expie.BrainControlReverse());
				break;
			case 11:
				Expie.StartCoroutine(Expie.BrainQuake());
				break;
			case 12:
				Expie.vomiter.Vomit();
				break;
			case 13:
				if (Random.value < 0.75f)
				{
					Expie.DropItem(0);
				}
				if (Random.value < 0.75f)
				{
					Expie.DropItem(1);
				}
				if (Random.value < 0.75f)
				{
					Expie.DropItem(2);
				}
				Expie.talker.Talk("..?");
				break;
			case 14:
				Expie.StartCoroutine(BrainDamageRagdoll());
				break;
			case 15:
				Expie.StartCoroutine(PlayerCamera.main.FlashBrain());
				break;
		}
		return true;
	}
	private IEnumerator BrainDamageRagdoll()
	{
		float timer = 0f;
		while (timer < 5f)
		{
			timer += Time.deltaTime;
			Expie.brainShakeIntensity = timer * 0.05f;
			yield return null;
		}
		Expie.brainShakeIntensity = 0f;
		Expie.Ragdoll();
	}
	public bool CustomRedeem(string[] redeem)   //To make one: postfix and read redeem, if it is yours and it worked, only then change the return
	{
		Plugin.Logger.LogInfo($"Passing redeem: {string.Join(" ", redeem[0])}");
		return false;
	}
	public bool DrainBatteries()
	{
		foreach (Item item in Expie.GetAllItemsThorough())
		{
			if ((bool)item.battery)
			{
				item.battery.DrainCharge(0.33f);
			}
			if (item.Stats is BatteryInfo)
			{
				item.condition -= 0.33f;
			}
		}
		Sound.Play("crystalemp", Expie.transform.position, twoDimensional: true, pitchShift: false);
		PlayerCamera.main.shaker.Shake();
		return true;
	}
	public bool Teleport()
	{
		for (int i = 0; i < 1000; i++)
		{
			Vector2 vector = (Vector2)Expie.transform.position + Random.insideUnitCircle * 64f;
			if (vector.x < 0L - WorldGeneration.world.halfWidth + 10f)
				vector.x = 0L - WorldGeneration.world.halfWidth + 10f;
			if (vector.x > WorldGeneration.world.halfWidth - 10f)
				vector.x = WorldGeneration.world.halfWidth - 10f;
			if (!Physics2D.OverlapPoint(vector, LayerMask.GetMask("Ground")))
			{
				RaycastHit2D raycastHit2D = Physics2D.Raycast(vector, Vector2.down, 999f, LayerMask.GetMask("Ground"));
				if ((bool)raycastHit2D)
				{
					Sound.Play("observerlaugh", Vector2.zero, twoDimensional: true, pitchShift: false, null, 1f, 1f, noReverb: true, ignoreMixer: true);
					Expie.StartCoroutine(PlayerCamera.main.FlashBrief());
					Expie.consciousness = 100f;
					Expie.shock = 0f;
					Expie.rb.velocity = Vector2.zero;
					Expie.Stand();
					Expie.transform.position = raycastHit2D.point + Vector2.up * 3f;
					break;
				}
			}
		}
		return true;
	}
	public bool Trip()
	{
		Expie.Ragdoll();
		Sound.Play("plantslip", Expie.transform.position, volume: 2f);
		return true;
	}
	public bool SpawnElder(bool fake)
	{
		if (fake)
			Expie.StartCoroutine(Rattle());
		else
			Object.Instantiate(Resources.Load("thornbackelder"), (Vector2)Expie.transform.position + Random.insideUnitCircle.normalized * 100f, Quaternion.identity);
		return true;
	}
	private IEnumerator Rattle() //For Spawnelder fake
	{
		WaitForSeconds wait = new(0.5f);
		for (int i = 0; i < 20; i++)
		{
			Expie.adrenaline = 100f;
			Expie.horrifiedLevel = 50f;
			if (Expie.sleeping)
			{
				Expie.WakeUp();
				Expie.energy = Mathf.Max(Expie.energy, 10f);
			}
			yield return wait;
		}
	}
	public bool Command(string command)
	{
		ConsoleScript.instance.ExecuteCommand(command);
		return true;
	}
	public static Dictionary<string, LiquidType> originalliquids = Liquids.Registry;
	public bool RandomiseLiquids(bool[] values)
	{
		Dictionary<string, LiquidType> registry = Liquids.Registry;

		if (values[0])
			foreach (string dangers in Liquids.DangerList)
				registry.Remove(dangers);

		LiquidType[] liquids = [.. registry.Values];
		string[] ids = [.. registry.Keys];
		for (int i = liquids.Length - 1; i > 1; i--)
		{
			int j = Random.Range(0, i + 1);
			(liquids[j], liquids[i]) = (liquids[i], liquids[j]);
		}
		bool localeName = values[1];
		bool color = values[2];
		bool valuePerLiter = values[3];
		bool onDrink = values[4];
		bool onHealthUse = values[5];
		bool qualities = values[6];
		for (int i = 0; i < liquids.Length; i++)
		{
			if (localeName)
				Liquids.Registry[ids[i]].localeName = liquids[i].localeName;
			if (color)
				Liquids.Registry[ids[i]].color = liquids[i].color;
			if (valuePerLiter)
				Liquids.Registry[ids[i]].valuePerLiter = liquids[i].valuePerLiter;
			if (onDrink)
				Liquids.Registry[ids[i]].onDrink = liquids[i].onDrink;
			if (onHealthUse)
				Liquids.Registry[ids[i]].onHealthUse = liquids[i].onHealthUse;
			Liquids.Registry[ids[i]].injectionSickness = liquids[i].injectionSickness;
			Liquids.Registry[ids[i]].healthUsable = liquids[i].healthUsable;
			Liquids.Registry[ids[i]].injectable = liquids[i].injectable;
			if (qualities)
				Liquids.Registry[ids[i]].qualities = liquids[i].qualities;
		}
		Sound.Play("sonarouchblocked", Expie.transform.position);
		return true;
	}
	public bool Swaphands()
	{
		Expie.handSlot = (Expie.handSlot == 0) ? 1 : 0;
		PlayerCamera.main.handSwapImage.sprite = PlayerCamera.main.handSwapSprites[Expie.handSlot];
		return true;
	}
	public bool Opiate(int opiate, int tolerance, int antagonist)
	{
		Expie.GetOrAddComponent<Painkillers>().opiateAmount += opiate;
		Expie.GetOrAddComponent<Painkillers>().opiateTolerance += tolerance;
		Expie.GetOrAddComponent<Painkillers>().antagonistAmount += antagonist;
		return true;
	}
	public List<AudioClip> clips = [.. Resources.LoadAll<AudioClip>("Sounds/music")];   //Might as well get them out of the way here
	public bool PlayMusic(string song = "random")
	{
		if (song == "random")
			MusicManager.main.PlaySong(clips[Random.Range(0, clips.Count - 1)]);
		else
		{
			AudioClip clip = clips[0];
			for (int i = 0; i < clips.Count; i++)
				if (clips[i].name == song)
					clip = clips[i];
			MusicManager.main.PlaySong(clip);
		}
		return true;
	}
	public bool Feed(int hunger, int thirst)
	{
		Expie.hunger += hunger;
		Expie.thirst += thirst;
		Sound.Play("drink", Expie.transform.position);
		return true;
	}
	readonly public List<string> lightlevels = ["none", "enough", "bright"];
	public bool Light(string setting)
	{
		if (setting == "random")
			WorldGeneration.runSettings["ambientlight"] = (WorldGeneration.GetRunSettingInt("ambientlight") + Random.Range(0, 2)) % 3;
		WorldGeneration.runSettings["ambientlight"] = lightlevels.IndexOf(setting);
		return true;
	}
	public bool Unchipped()
	{
		WorldGeneration.world.SetUnchipped(!WorldGeneration.unchipped);
		return true;
	}
	public Dictionary<string, int> Grounded = new()
	{
		{"guard", 3},
		{"grabberplant", 0},
		{"grabbershroom", 0},
		{"trader1", 3},
		{"trader2", 3},
		{"trader3", 3},
		{"barbedwirefence", 4},
		{"beartrap", 1},
		{"coil", 1},
		{"gunmine", 1},
		{"jumppad", 1},
		{"bouncecap", 1},
		{"landmine", 1},
		{"piston", 1},
		{"radbarrel", 1},
		{"soundcannon", 1},
		{"spentfuel", 1},
		{"spikesstabber", 1}
	};
	public bool SpawnNearby(string[] entities, float Min = 10f, float Max = 50f)
	{
		string entity = entities[Random.Range(0, entities.Length - 1)];
		if (Resources.Load(entity) == null)
			return false;
		for (int i = 0; i < 1000; i++)
		{
			Vector2 vector = (Vector2)Expie.transform.position + Random.insideUnitCircle.normalized * Random.Range(Min, Max);
			if (vector.x < 0L - WorldGeneration.world.halfWidth + 10f)
				vector.x = 0L - WorldGeneration.world.halfWidth + 10f;
			if (vector.x > WorldGeneration.world.halfWidth - 10f)
				vector.x = WorldGeneration.world.halfWidth - 10f;
			if (!Physics2D.OverlapPoint(vector, LayerMask.GetMask("Ground")))
			{
				if (!Grounded.Keys.Contains(entity))
				{
					float radius = entity == "thornbackelder" ? 30f : 5f;
					Expie.StartCoroutine(MagicLight(vector, Color.white, radius));
					Object.Instantiate(Resources.Load(entity), vector, Quaternion.identity);
					break;
				}
				RaycastHit2D raycastHit2D = Physics2D.Raycast(vector, Vector2.down, 999f, LayerMask.GetMask("Ground"));
				if ((bool)raycastHit2D)
				{
					vector = raycastHit2D.point + Vector2.up * Grounded[entity];
					float radius = entity == "guard" ? 10f : 5f;
					Expie.StartCoroutine(MagicLight(vector, Color.white, radius));
					Object.Instantiate(Resources.Load(entity), vector, Quaternion.identity);
					break;
				}
			}
		}
		return true;
	}
	public bool Earthquake()    //The duality of these two redeems complexity
	{
		WorldGeneration.world.earthquakeDelay = 0f;
		return true;
	}
	public bool Strokify(bool fake)
	{
		if (fake)
			Expie.StartCoroutine(Balbutire());
		else
			Expie.strokeAmount += 0.1f;
		return true;
	}
	public bool Stutter = false;
	private IEnumerator Balbutire()
	{
		Stutter = true;
		yield return new WaitForSeconds(300f);   //5 minutes
		Stutter = false;
	}
	public static Dictionary<string, KeyCode> originalKeyBinds = [];
	public static List<string> keyBindnames = [];
	public static int primarykeycluster;
	public bool SwapKeyBinds(bool primary)
	{
		int firstkey = Random.Range(0, keyBindnames.Count - (primary ? 1 : 8));
		if (!primary && primarykeycluster <= firstkey)
			firstkey += 7;
		int secondkey = Random.Range(0, keyBindnames.Count - (primary ? 2 : 9));
		if (!primary && primarykeycluster <= secondkey)
			secondkey += 7;
		if (firstkey <= secondkey)
			secondkey++;

		Plugin.Logger.LogInfo($"Swapping {keyBindnames[firstkey]} and {keyBindnames[secondkey]}!");
		if (!originalKeyBinds.ContainsKey(keyBindnames[firstkey]))
			originalKeyBinds.Add(keyBindnames[firstkey], KeyBinds.GetBind(keyBindnames[firstkey]));
		if (!originalKeyBinds.ContainsKey(keyBindnames[secondkey]))
			originalKeyBinds.Add(keyBindnames[secondkey], KeyBinds.GetBind(keyBindnames[secondkey]));

		KeyCode tempKeyCode = KeyBinds.GetBind(keyBindnames[firstkey]);
		KeyBinds.CacheBind(new SettingKeybind { name = keyBindnames[firstkey], value = KeyBinds.GetBind(keyBindnames[secondkey]), apply = delegate { }, category = Setting.SettingCategory.Input });
		KeyBinds.CacheBind(new SettingKeybind { name = keyBindnames[secondkey], value = tempKeyCode, apply = delegate { }, category = Setting.SettingCategory.Input });
		return true;
	}
	public bool Amputate(bool soup)
	{
		Expie.StartCoroutine(Amputatorinnator(soup));
		return true;
	}
	public IEnumerator Amputatorinnator(bool soup)
	{
		List<int> targets = [];
		if (Expie.limbs[5].dismembered)
			targets.Add(5);
		if (Expie.limbs[8].dismembered)
			targets.Add(8);
		if (Expie.limbs[11].dismembered)
			targets.Add(11);
		if (Expie.limbs[14].dismembered)
			targets.Add(14);
		if (targets.Count == 0)
			targets.AddRange([5, 8, 11, 14]);
		int lottery = targets[Random.Range(0, targets.Count)];
		while (Expie.limbs[lottery].dismembered)   //I really hope I am not punished for this
			lottery--;
		Expie.talker.Talk(Locale.GetCharacter("pain"), Expie.limbs[lottery], force: false, resetTalkTimer: true);
		Sound.Play("turretcount", Expie.transform.position, pitchShift: false, ignoreMixer: true, pitch: .5f, volume: .5f);
		yield return new WaitForSeconds(4f);

		if (Expie.limbs[lottery].prostheticInfo.hasProsthetic)
			Expie.StartCoroutine(MagicLight(Expie.limbs[lottery].transform.position, Color.white));
		else
		{
			Expie.StartCoroutine(MagicLight(Expie.limbs[lottery].transform.position, Color.yellow));
			if (soup)
				Utils.Create("soup", Expie.limbs[lottery].transform.position, 0f);
		}
		Expie.limbs[lottery].Dismember();
	}
	public bool Disfigure()
	{
		Sound.Play("observerlaugh", Vector2.zero, twoDimensional: true, pitchShift: false, null, 1f, 1f, noReverb: true, ignoreMixer: true);
		if (Expie.disfigured || Expie.eyeGone && Random.Range(0, 2) == 0)
			Expie.RemoveEye();
		else if (Random.Range(0, 3) < 1)
			Expie.RemoveEye();
		else
			Expie.Disfigure();
		Expie.DoGoreSound();
		return true;
	}
	public bool Heal()
	{
		Expie.talker.Talk(Locale.GetCharacter("magicheal"));
		Expie.brainHealth = Mathf.Lerp(Expie.brainHealth, 100f, 0.1f);
		Limb[] limbs = Expie.limbs;
		foreach (Limb obj in limbs)
		{
			obj.bleedAmount -= 10f;
			obj.muscleHealth += 25f;
			obj.skinHealth += 25f;
			obj.infectionAmount -= 40f;
			obj.pain = 0f;
		}
		Expie.happiness += 2f;
		Expie.internalBleeding *= 0.5f;
		Expie.septicShock *= 0.5f;
		Expie.sicknessAmount *= 0.66f;
		Expie.strokeAmount *= 0.1f;
		Expie.temperature = 37f;
		Expie.thirst = Mathf.Lerp(Expie.thirst, 125f, 0.25f);
		Expie.hunger = Mathf.Lerp(Expie.hunger, 125f, 0.25f);
		Expie.radiationSickness *= 0.75f;
		Expie.fibrillationProgress = 0f;
		Expie.bloodVolume = Mathf.Lerp(Expie.bloodVolume, 100f, 0.1f);
		Sound.Play("crystalheal", Expie.transform.position, volume: 0.5f);
		return true;
	}
	public IEnumerator MagicLight(Vector2 pos, Color color, float radius = 5f)
	{
		GameObject magicLight = new();
		magicLight.transform.position = pos;
		Light2D light = magicLight.AddComponent<Light2D>();
		light.pointLightOuterRadius = radius * .5f;
		light.pointLightOuterRadius = radius;
		light.color = color;
		light.intensity = 15;
		WaitForSeconds wait = new(.05f);
		while (light.intensity > 0f)
		{
			yield return wait;
			light.intensity = light.intensity * .8f - .5f;
		}
		light.intensity = 0f;
		Object.Destroy(magicLight);    //DIE RAAAHHHHH
	}
}