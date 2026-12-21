using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Scripts
{
	internal class VFNT_IReplaceableSkinSelectorSidescreen : SideScreenContent
	{
		[SerializeField]
		private RectTransform buttonContainer;

		private GameObject stateButtonPrefab;
		private Dictionary<string, MultiToggle> buttons = [];

		public IReplaceableSkin target;


		public override bool IsValidForTarget(GameObject target) => target.TryGetComponent<IReplaceableSkin>(out _);


		public override void OnPrefabInit()
		{
			base.OnPrefabInit();
			InitLinks();

		}

		bool init = false;
		void InitLinks()
		{
			if (init) return;

			titleKey = "STRINGS.UI.DETAILTABS.COSMETICS.NAME";
			stateButtonPrefab = transform.Find("ButtonPrefab").gameObject;
			buttonContainer = transform.Find("Content/Scroll/Grid").GetComponent<RectTransform>();
			var fg = stateButtonPrefab.transform.Find("FG").gameObject;

			Object.Destroy(transform.Find("Butttons").gameObject);
			init = true;
		}

		public override void ClearTarget()
		{
			target = null;
			base.ClearTarget();
		}
		public override void SetTarget(GameObject target)
		{
			if (target != null && target.TryGetComponent<IReplaceableSkin>(out var bloon))
			{
				this.target = bloon;
				InitLinks();
				//GenerateStateButtons();
				GenerateStateButtons();
				RefreshButtons();
			}
		}

		// Creates clickable card buttons for all the balloon skin types
		private void GenerateStateButtons()
		{
			ClearButtons();
			string currentSkin = target.GetCurrentSkin();
			var symbols = target.GetPossibleSymbols();

			foreach (var symbolName in target.GetAllowedSymbolNames())
			{
				if (symbols.TryGetValue(symbolName, out var symbol))
				{
					if (symbol == null)
					{
						SgtLogger.warning("Symbol " + symbolName + " is null");
						continue;
					}
					AddButton(symbolName, symbolName == currentSkin, symbol,
					() =>
					{
						target.SetSymbolSkin(symbolName);
						RefreshButtons();
					}
					);
				}

			}
		}

		/// <summary>
		/// Refresh activation states of buttons
		/// </summary>
		void RefreshButtons()
		{
			string currentSkin = target.GetCurrentSkin();
			foreach (var skin in target.GetAllowedSymbolNames())
			{
				if (buttons.TryGetValue(skin, out var toggle))
				{
					toggle.ChangeState(skin == currentSkin ? 1 : 0);
				}
			}
		}


		private void AddButton(string symbolName, bool enabled, KAnim.Build.Symbol symbol, System.Action onClick)
		{
			//SgtLogger.l(BallonSkin+" "+enabled+" "+onClick);   
			var gameObject = Util.KInstantiateUI(stateButtonPrefab, buttonContainer.gameObject,true);
			if (gameObject.TryGetComponent(out MultiToggle button))
			{
				//Assets.TryGetAnim((HashedString)animName, out var anim);
				button.onClick += onClick;
				button.ChangeState(enabled ? 1 : 0);
				buttons.Add(symbolName, button);
			}
			gameObject.SetActive(true);
			UIUtils.TryFindComponent<Image>(gameObject.transform, "FG").sprite = GetSpriteFrom(symbol);

			//fg.transform.localPosition += new Vector3(0, -25);
		}

		private void ClearButtons()
		{
			foreach (var button in buttons)
			{
				Util.KDestroyGameObject(button.Value.gameObject);
			}

			buttons.Clear();
		}

		public static Dictionary<KAnim.Build.Symbol, Sprite> SymbolSpriteMap = new();
		public static Sprite GetSpriteFrom(KAnim.Build.Symbol symbol)
		{
			if (SymbolSpriteMap.TryGetValue(symbol, out var spriteFound))
				return spriteFound;


			int frame2 = default(KAnim.Anim.FrameElement).frame;
			if (symbol.frameLookup == null || symbol.frameLookup.Count() == 0)
			{
				SgtLogger.warning("Symbol frame lookup is null or empty for symbol: " + symbol);
				return Assets.GetSprite("unknown");
			}
			KAnim.Build.SymbolFrameInstance symbolFrame = symbol.GetFrame(frame2);
			if (symbolFrame.Equals(default))
			{
				SgtLogger.l("SymbolFrame [" + frame2 + "] is missing");
				return Assets.GetSprite("unknown");
			}

			Texture2D texture = symbol.build.GetTexture(0);
			float x = symbolFrame.uvMin.x;
			float x2 = symbolFrame.uvMax.x;
			float y = symbolFrame.uvMax.y;
			float y2 = symbolFrame.uvMin.y;
			int num = (int)((float)texture.width * Mathf.Abs(x2 - x));
			int num2 = (int)((float)texture.height * Mathf.Abs(y2 - y));
			float num3 = Mathf.Abs(symbolFrame.bboxMax.x - symbolFrame.bboxMin.x);
			Rect rect = default(Rect);
			rect.width = num;
			rect.height = num2;
			rect.x = (int)((float)texture.width * x);
			rect.y = (int)((float)texture.height * y);
			float pixelsPerUnit = 100f;
			if (num != 0)
			{
				pixelsPerUnit = 100f / (num3 / (float)num);
			}

			Sprite sprite = Sprite.Create(texture, rect, false ? new Vector2(0.5f, 0.5f) : Vector2.zero, pixelsPerUnit, 0u, SpriteMeshType.FullRect);
			SymbolSpriteMap.Add(symbol, sprite);
			return sprite;
		}
	}
}