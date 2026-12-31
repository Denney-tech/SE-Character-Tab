using System;
using System.Collections.Generic;
using System.Text;
using Sandbox.Game.Entities.Character;
using Sandbox.Game.World;
using Sandbox.Graphics.GUI;
using VRage.Game;
using VRage.Utils;
using VRageMath;

namespace CharacterTab
{
	/// <summary>
	/// What the Character tab holds: a row of buttons, one for each page, and the chosen page below it; with a single page, no
	/// buttons. The game updates it only while the tab is open, and a page is built when it is first looked at.
	/// </summary>
	sealed class PagesControl : MyGuiControlParent
	{
		const float Left = -0.452f;             // where the game's own pages start
		const float ButtonsAt = -0.315f;        // from the middle, as the pages' own positions; the terminal has a line at -0.36
		const float ButtonHeight = 0.034f;
		const float ButtonWidth = 0.13f;
		const float Gap = 0.005f;
		const float Lowered = 0.045f;           // how far the buttons push a page down

		static string s_last;                   // the page looked at last, for the next time the menu opens

		readonly List<MyGuiControlButton> m_buttons = new List<MyGuiControlButton>();
		List<Page> m_pages;
		MyGuiControlParent m_content;
		MyCharacter m_character;
		Page m_shown;
		Page m_wanted;

		public PagesControl(Vector2 size, List<Page> pages)
			: base(Vector2.Zero, size)
		{
			m_character = MySession.Static?.LocalCharacter;
			Take(pages);
		}

		public override void Update()
		{
			base.Update();
			MyCharacter character = MySession.Static?.LocalCharacter;
			if (character != m_character)
			{
				m_character = character;
				Take(Page.Current());
			}

			// Here and not in the button's click, which comes while the game goes through these controls.
			if (m_wanted != m_shown)
				Open(m_wanted);
			m_shown?.Update();
		}

		/// <summary>The look of the game's own tabs, in our size.</summary>
		static MyGuiControlButton.StyleDefinition Style(Vector2 size)
		{
			MyGuiControlButton.StyleDefinition tab = MyGuiControlButton.GetVisualStyle(MyGuiControlButtonStyleEnum.ToolbarButton);
			return new MyGuiControlButton.StyleDefinition
			{
				NormalFont = tab.NormalFont,
				HighlightFont = tab.HighlightFont,
				NormalTexture = tab.NormalTexture,
				HighlightTexture = tab.HighlightTexture,
				FocusTexture = tab.FocusTexture,
				ActiveTexture = tab.ActiveTexture,
				Padding = tab.Padding,
				TextColorFocus = tab.TextColorFocus,
				SizeOverride = size,
			};
		}

		/// <summary>Lays the buttons out anew. The page is built at the next update.</summary>
		void Take(List<Page> pages)
		{
			Controls.Clear();
			m_buttons.Clear();
			m_content = null;
			m_shown = null;
			m_pages = pages;
			m_wanted = pages.Find(p => p.Id == s_last) ?? (pages.Count > 0 ? pages[0] : null);
			if (pages.Count < 2)
				return;
			var size = new Vector2(Math.Min(ButtonWidth, (((-2 * Left) + Gap) / pages.Count) - Gap), ButtonHeight);
			for (int i = 0; i < pages.Count; i++)
			{
				Page page = pages[i];
				var button = new MyGuiControlButton(
					new Vector2(Left + (i * (size.X + Gap)), ButtonsAt),
					MyGuiControlButtonStyleEnum.ToolbarButton,
					originAlign: MyGuiDrawAlignEnum.HORISONTAL_LEFT_AND_VERTICAL_CENTER,
					text: new StringBuilder(page.Title),
					onButtonClick: b => m_wanted = page)
				{
					CustomStyle = Style(size),
				};
				m_buttons.Add(button);
				Controls.Add(button);
			}
		}

		void Open(Page page)
		{
			m_shown = page;
			if (m_content != null)
				Controls.Remove(m_content);
			m_content = null;
			if (page == null)
				return;
			s_last = page.Id;
			for (int i = 0; i < m_buttons.Count; i++)
				m_buttons[i].Checked = m_pages[i] == page;
			m_content = new MyGuiControlParent(new Vector2(0, m_buttons.Count > 0 ? Lowered : 0), Size);
			page.Build(m_content);
			Controls.Add(m_content);
		}
	}
}
