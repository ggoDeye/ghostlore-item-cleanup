using UnityEngine;
using HarmonyLib;
using System.Reflection;

namespace ItemCleanup
{
	/// <summary>
	/// Entry point for the ItemCleanup mod.
	/// This mod [[Add your mod description here]].
	/// </summary>
	public class ModLoader : IModLoader
	{
		private static Harmony harmony;

		/// <summary>
		/// Called when mod is first loaded.
		/// </summary>
		public void OnCreated()
		{
			Debug.Log("[ItemCleanup] OnCreated() called - Applying patches...");

			try
			{
				// Initialize Harmony for patching with error handling
				harmony = new Harmony("com.item-cleanup");
				Debug.Log("[ItemCleanup] Harmony created, applying patches...");
				harmony.PatchAll(Assembly.GetExecutingAssembly());
				Debug.Log("[ItemCleanup] Patches applied successfully");
			}
			catch (System.Exception ex)
			{
				Debug.LogError($"[ItemCleanup] Error applying patches: {ex.Message}");
			}
		}

		/// <summary>
		/// Called when mod is unloaded.
		/// </summary>
		public void OnReleased()
		{
			// Clean up patches
			if (harmony != null)
			{
				harmony.UnpatchAll("com.item-cleanup");
				harmony = null;
			}
		}

		/// <summary>
		/// Called when game is loaded.
		/// </summary>
		/// <param name="mode">Either a new game, or a previously saved game.</param>
		public void OnGameLoaded(LoadMode mode)
		{
			Debug.Log("[ItemCleanup] OnGameLoaded() called");
		}

		/// <summary>
		/// Called when game is unloaded.
		/// </summary>
		public void OnGameUnloaded()
		{
			Debug.Log("[ItemCleanup] OnGameUnloaded() called");
		}
	}
}
