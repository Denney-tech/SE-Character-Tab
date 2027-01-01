using System;
using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using Sandbox.Game.Gui;
using Sandbox.Graphics.GUI;
using VRage.Utils;
using VRageMath;

namespace CharacterTab
{
	/// <summary>
	/// The Character tab itself, after the game's own. The terminal makes its tabs as numbered pages of one control and steps
	/// through them by number, so this one takes the next number. Without any page to show there is no tab.
	/// </summary>
	static class TerminalTab
	{
		static AccessTools.FieldRef<MyGuiScreenTerminal, MyGuiControlTabControl> s_tabs;

		public static void Apply(Harmony h)
		{
			s_tabs = AccessTools.FieldRefAccess<MyGuiScreenTerminal, MyGuiControlTabControl>("m_terminalTabs");
			h.Patch(
				AccessTools.Method(typeof(MyGuiScreenTerminal), "CreateTabs"),
				postfix: new HarmonyMethod(typeof(TerminalTab), nameof(CreateTabsPostfix)));
		}

		static void CreateTabsPostfix(MyGuiScreenTerminal __instance)
		{
			try
			{
				MyGuiControlTabControl tabs = s_tabs(__instance);
				List<Page> pages = Page.Current();
				if (tabs == null || pages.Count == 0)
					return;
				int key = -1;
				float textScale = 0.7f;
				foreach (MyGuiControlTabPage other in tabs.Pages)
				{
					key = Math.Max(key, other.PageKey);
					textScale = other.TextScale;
				}
				MyGuiControlTabPage tab = tabs.GetTabSubControl(key + 1);
				tab.Name = "PageCharacterTab";
				tab.Text = new StringBuilder("Character");
				tab.TextScale = textScale;

				// Lays the tabs' buttons out for one more. The game draws none narrower than its texture, so without a smaller
				// scale the last one sticks out of the row. Before the pages, which take the tab's size.
				float row = MyGuiConstants.TEXTURE_BUTTON_DEFAULT_NORMAL.MinSizeGui.X * tabs.PagesCount;
				tabs.TabButtonScale = Math.Min(tabs.TabButtonScale, tabs.Size.X / row);
				tab.Controls.Add(new PagesControl(tab.Size, pages));
			}
			catch (Exception e)
			{
				MyLog.Default.WriteLine("CharacterTab: no Character tab in the terminal: " + e);
			}
		}
	}
}
