using UnityEngine;
using HarmonyLib;
using System.Collections.Generic;
using System;
using System.Linq;

namespace ItemCleanup
{
	/// <summary>
	/// Harmony patch template for ItemCleanup.
	/// This template creates a working mod that can be built successfully.
	/// Replace this with your actual patches.
	/// 
	/// Common patch patterns:
	/// - [HarmonyPrefix] - Runs before the original method
	/// - [HarmonyPostfix] - Runs after the original method  
	/// - [HarmonyTranspiler] - Modifies IL code
	/// - [HarmonyFinalizer] - Runs after method completes (even on exceptions)
	/// </summary>
	[HarmonyPatch(typeof(InputManager))]
	public class InputManagerPatch
	{
		/// <summary>
		/// Prefix patch - runs before the original method
		/// Return false to skip the original method, true to run it
		/// </summary>
		[HarmonyPrefix]
		[HarmonyPatch("Update")]
		static bool Prefix(InputManager __instance)
		{
			try
			{
				// Your patch logic here
				// Access original method parameters via __instance
				
				// Return false to skip original method, true to run original method
				return true;
			}
			catch (System.Exception ex)
			{
				Debug.LogError($"[ItemCleanup] Error in Update prefix: {ex.Message}");
				return true; // Let original method run on error
			}
		}

		/// <summary>
		/// Postfix patch - runs after the original method
		/// Useful for modifying return values or performing cleanup
		/// </summary>
		[HarmonyPostfix]
		[HarmonyPatch("Update")]
		static void Postfix(InputManager __instance, ref int __result)
		{
			try
			{
				// Your postfix logic here
				// Modify __result to change the return value
			}
			catch (System.Exception ex)
			{
				Debug.LogError($"[ItemCleanup] Error in Update postfix: {ex.Message}");
			}
		}
	}

	/// <summary>
	/// Example patch for player-related functionality
	/// This is another working example that demonstrates proper patching
	/// </summary>
	[HarmonyPatch(typeof(PlayerManager))]
	public class PlayerManagerPatch
	{
		[HarmonyPostfix]
		[HarmonyPatch("Update")]
		static void Postfix(PlayerManager __instance)
		{
			try
			{
				// Example: Add functionality that runs every frame
				// Uncomment and modify this code to add your functionality:
				/*
				if (__instance != null)
				{
				    // Your custom logic here
				    // For example: Check player stats, modify behavior, etc.
				}
				*/
			}
			catch (System.Exception ex)
			{
				Debug.LogError($"[ItemCleanup] Error in player update: {ex.Message}");
			}
		}
	}
}
