using System;
using System.Collections.Generic;
using Sandbox.Graphics.GUI;
using VRage.Utils;

namespace CharacterTab
{
	/// <summary>
	/// One plugin's page. What the plugin does wrong stays on its page: an error is logged once, and the other pages and the
	/// terminal go on.
	/// </summary>
	sealed class Page
	{
		static readonly HashSet<string> s_reported = new HashSet<string>();

		readonly int m_order;
		readonly Action<MyGuiControlParent> m_build;
		readonly Action m_update;
		readonly Func<bool> m_shown;
		bool m_failed;

		Page(string id, IDictionary<string, object> from)
		{
			Id = id;
			Title = Get<string>(from, CharacterTabPages.Title) ?? id;
			m_order = from.TryGetValue(CharacterTabPages.Order, out object order) && order is int i ? i : 0;
			m_build = Get<Action<MyGuiControlParent>>(from, CharacterTabPages.Build);
			m_update = Get<Action>(from, CharacterTabPages.Update);
			m_shown = Get<Func<bool>>(from, CharacterTabPages.Shown);
		}

		public string Id { get; }

		public string Title { get; }

		/// <summary>The pages that have something to show now, in order.</summary>
		public static List<Page> Current()
		{
			var pages = new List<Page>();
			Dictionary<string, Dictionary<string, object>> all = CharacterTabPages.All();
			lock (all)
			{
				foreach (KeyValuePair<string, Dictionary<string, object>> p in all)
					pages.Add(new Page(p.Key, p.Value));
			}
			pages.RemoveAll(p => !p.HasContent());
			pages.Sort((a, b) => a.m_order != b.m_order ? a.m_order.CompareTo(b.m_order) : StringComparer.CurrentCultureIgnoreCase.Compare(a.Title, b.Title));
			return pages;
		}

		/// <summary>Fills an empty page.</summary>
		public void Build(MyGuiControlParent parent)
		{
			m_failed = false;
			try
			{
				m_build(parent);
			}
			catch (Exception e)
			{
				Fail(e);
				parent.Controls.Clear();
				parent.Controls.Add(new MyGuiControlLabel(text: "This page could not be shown. The game's log says why.", originAlign: MyGuiDrawAlignEnum.HORISONTAL_CENTER_AND_VERTICAL_CENTER));
			}
		}

		/// <summary>Once a frame while it is shown.</summary>
		public void Update()
		{
			if (m_update == null || m_failed)
				return;
			try
			{
				m_update();
			}
			catch (Exception e)
			{
				Fail(e);
			}
		}

		static T Get<T>(IDictionary<string, object> from, string name)
			where T : class =>
			from.TryGetValue(name, out object value) ? value as T : null;

		bool HasContent()
		{
			if (m_build == null)
				return false;
			try
			{
				return m_shown == null || m_shown();
			}
			catch (Exception e)
			{
				Fail(e);
				return false;
			}
		}

		void Fail(Exception e)
		{
			m_failed = true;
			if (s_reported.Add(Id))
				MyLog.Default.WriteLine("CharacterTab: the page " + Id + " failed: " + e);
		}
	}
}
