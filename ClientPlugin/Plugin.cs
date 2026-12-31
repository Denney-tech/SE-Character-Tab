using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using VRage.Plugins;
using VRage.Utils;

namespace CharacterTab
{
	/// <summary>
	/// Adds one Character tab to the terminal and shows the pages other plugins bring (see CharacterTabPages). It has no page of
	/// its own, saves nothing and sends nothing.
	/// </summary>
	public class Plugin : IPlugin, IDisposable
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		public void Init(object gameInstance)
		{
			try
			{
				TerminalTab.Apply(new Harmony("CharacterTab"));
				MyLog.Default.WriteLine("CharacterTab: loaded");
			}
			catch (Exception e)
			{
				MyLog.Default.WriteLine("CharacterTab: patching the terminal failed, it stays the game's: " + e);
			}
		}

		public void Update()
		{
		}

		public void Dispose()
		{
			// Deliberately not UnpatchAll: that would remove every other plugin's patches too.
			GC.SuppressFinalize(this);
		}
	}
}
