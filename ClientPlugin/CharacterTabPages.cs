using System;
using System.Collections.Generic;
using Sandbox.Graphics.GUI;

namespace CharacterTab
{
	/// <summary>
	/// Adds a page to the Character tab of the terminal, which the plugin "Character Tab" shows. Copy this file into your plugin
	/// (any namespace) and call Add once, from Init. Nothing else is needed: no reference to that plugin, and no order in which the
	/// two must load. Without that plugin nothing shows and nothing fails.
	///
	/// How it works, for those who would rather not copy it: the application domain's data under Key is a
	/// Dictionary of page id to page, and a page is a Dictionary of names to values, as below. Lock the outer one while using it.
	/// Names may be added in later versions, but none will change its meaning.
	/// </summary>
	internal static class CharacterTabPages
	{
		public const string Key = "SpaceEngineers.CharacterTab.Pages";

		public const string Title = "Title";        // string: the name on the page's button
		public const string Order = "Order";        // int: pages stand in this order from the left, then by title
		public const string Build = "Build";        // Action<MyGuiControlParent>: adds the controls to an empty page
		public const string Update = "Update";      // Action, may be missing: once a frame while the page is shown
		public const string Shown = "Shown";        // Func<bool>, may be missing: whether there is anything to show now

		/// <summary>
		/// Adds a page, or replaces the one with this id. All of the calls come on the main thread.
		/// build gets an empty page whenever it is opened, and again when the player's character has changed. Positions on it count
		/// from its middle: from about -0.44 to 0.44 across and -0.32 to 0.33 down.
		/// </summary>
		public static void Add(string id, string title, int order, Action<MyGuiControlParent> build, Action update = null, Func<bool> shown = null)
		{
			var page = new Dictionary<string, object> { [Title] = title, [Order] = order, [Build] = build };
			if (update != null)
				page[Update] = update;
			if (shown != null)
				page[Shown] = shown;
			Dictionary<string, Dictionary<string, object>> pages = All();
			lock (pages)
				pages[id] = page;
		}

		/// <summary>Takes a page away again. A menu that is open keeps it until it closes.</summary>
		public static void Remove(string id)
		{
			Dictionary<string, Dictionary<string, object>> pages = All();
			lock (pages)
				pages.Remove(id);
		}

		/// <summary>The pages of every plugin, by id. Whoever asks first makes the list.</summary>
		public static Dictionary<string, Dictionary<string, object>> All()
		{
			AppDomain domain = AppDomain.CurrentDomain;
			lock (typeof(AppDomain))
			{
				if (domain.GetData(Key) is Dictionary<string, Dictionary<string, object>> there)
					return there;
				var pages = new Dictionary<string, Dictionary<string, object>>(StringComparer.Ordinal);
				domain.SetData(Key, pages);
				return pages;
			}
		}
	}
}
