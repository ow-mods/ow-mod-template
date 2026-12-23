using HarmonyLib;
using OWML.Common;
using OWML.ModHelper;
using System.Reflection;

namespace $safeprojectname$;

public class $safeprojectname$ : ModBehaviour
{
	public static $safeprojectname$ Instance;
#if( usesNH )
	public INewHorizons NewHorizons;
#endif

	public void Awake()
	{
		Instance = this;
		// You won't be able to access OWML's mod helper in Awake.
		// So you probably don't want to do anything here.
		// Use Start() instead.
	}

	public void Start()
	{
		// Starting here, you'll have access to OWML's mod helper.
		ModHelper.Console.WriteLine($"My mod {ModHelper.Manifest.UniqueName} is loaded!", MessageType.Success);

#if( usesNH )
		// Get the New Horizons API and load configs
		NewHorizons = ModHelper.Interaction.TryGetModApi<INewHorizons>("xen.NewHorizons");
		NewHorizons.LoadConfigs(this);
#endif

		new Harmony(ModHelper.Manifest.UniqueName).PatchAll(Assembly.GetExecutingAssembly());

		// Example of accessing game code.
		OnCompleteSceneLoad(OWScene.TitleScreen, OWScene.TitleScreen); // We start on title screen
		LoadManager.OnCompleteSceneLoad += OnCompleteSceneLoad;

#if( usesNH )
		// NH bodies are not necessarily ready when the game's scene finishes loading.
		NewHorizons.GetStarSystemLoadedEvent().AddListener(OnStarSystemLoaded);

#endif
	}

#if( providesAPI )
	public override object GetApi()
	{
		return new $safeprojectname$Api();
	}

#endif
#if( usesNH )
	// Avoid using OnCompleteSceneLoad for anything that depends on New Horizons
	// bodies, as they may not be loaded yet. Use OnStarSystemLoaded instead.
#endif
	public void OnCompleteSceneLoad(OWScene previousScene, OWScene newScene)
	{
		if (newScene != OWScene.SolarSystem) return;
		ModHelper.Console.WriteLine("Loaded into solar system!", MessageType.Success);
	}

#if( usesNH )
	public void OnStarSystemLoaded(string starSystem)
	{
		ModHelper.Console.WriteLine($"Loaded star system: {starSystem}", MessageType.Success);
	}
#endif
}

