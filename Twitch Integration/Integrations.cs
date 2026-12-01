using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.Rendering.Universal;

namespace TwitchIntegration;

public class Integrations
{
	public static Integrations integrations;
	private Body Expie => PlayerCamera.main.body;   //For readablility
	public bool GiveItem(string item)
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
	"medical",
	"food",
	"water",
	"tool",
	"drug",
	"container",
	"utility",
	"custom"
];
	public bool GiveRandomItem(string category)
	{
		if (!RandomItemRedeems.Contains(category))  //If not known, be all
		{
			List<string> Items = [.. Item.GlobalItems.Keys];    //This should make the odds way more even than how traders do it
			return GiveItem(Items.PickRandom());
		}
		else
			return GiveItem(ItemLootPool.pool[category].PickRandom());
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
	private IEnumerator Rattle() //For Spawnelder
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
	public bool RandomiseLiquids(string values)
	{
		Dictionary<string, LiquidType> registry = Liquids.Registry;

		if (values.Contains("dangerous"))
			foreach (string dangers in Liquids.DangerList)
				registry.Remove(dangers);

		LiquidType[] liquids = [.. registry.Values];
		string[] ids = [.. registry.Keys];
		for (int i = liquids.Length - 1; i > 1; i--)
		{
			int j = Random.Range(0, i + 1);
			(liquids[j], liquids[i]) = (liquids[i], liquids[j]);
		}
		bool localeName = values.Contains("localename");
		bool color = values.Contains("color");
		bool valuePerLiter = values.Contains("valueperliter");
		bool onDrink = values.Contains("ondrink");
		bool injectionSickness = values.Contains("injectionsickness");
		bool qualities = values.Contains("qualities");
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
			if (injectionSickness)
				Liquids.Registry[ids[i]].injectionSickness = liquids[i].injectionSickness;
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
	public bool PlayMusic() //Overide pair
	{
		MusicManager.main.PlaySong(clips[Random.Range(0, clips.Count - 1)]);
		return true;
	}
	public bool PlayMusic(string song)
	{
		AudioClip clip = clips[0];
		for (int i = 0; i < clips.Count; i++)
			if (clips[i].name == song)
				clip = clips[i];
		MusicManager.main.PlaySong(clip);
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
	public string[] GroundedEnemies = ["guard", "grabberplant", "grabbershroom"];
	public bool SpawnEnemy(string[] enemies)
	{
		string enemy = enemies[Random.Range(0, enemies.Length - 1)];
		if (Resources.Load(enemy) == null)
			return false;
		for (int i = 0; i < 1000; i++)
		{
			Vector2 vector = (Vector2)Expie.transform.position + Random.insideUnitCircle.normalized * Random.Range(10f, 50f);
			if (vector.x < 0L - WorldGeneration.world.halfWidth + 10f)
				vector.x = 0L - WorldGeneration.world.halfWidth + 10f;
			if (vector.x > WorldGeneration.world.halfWidth - 10f)
				vector.x = WorldGeneration.world.halfWidth - 10f;
			if (!Physics2D.OverlapPoint(vector, LayerMask.GetMask("Ground")))
			{
				if (!GroundedEnemies.Contains(enemy))
				{
					float radius = enemy == "thornbackelder" ? 30f : 5f;
					Expie.StartCoroutine(MagicLight(vector, Color.white, radius));
					Object.Instantiate(Resources.Load(enemy), vector, Quaternion.identity);
					break;
				}
				RaycastHit2D raycastHit2D = Physics2D.Raycast(vector, Vector2.down, 999f, LayerMask.GetMask("Ground"));
				if ((bool)raycastHit2D)
				{
					vector = raycastHit2D.point + Vector2.up * (enemy == "guard" ? 3f : 0f);
					float radius = enemy == "guard" ? 10f : 5f;
					Expie.StartCoroutine(MagicLight(vector, Color.white, radius));
					Object.Instantiate(Resources.Load(enemy), vector, Quaternion.identity);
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
	public List<string> Redeems =
	[
		"amputate",
		"braindamage",
		"command",
		"disfigure",
		"drainbatteries",
		"earthquake",
		"feed",
		"give",
		"heal",
		"light",
		"opiate",
		"playmusic",
		"randomiseliquids",
		"spawnelder",
		"spawnenemy",
		"strokify",
		"swaphands",
		"swapkeybinds",
		"teleport",
		"trip",
		"unchipped"
	];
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