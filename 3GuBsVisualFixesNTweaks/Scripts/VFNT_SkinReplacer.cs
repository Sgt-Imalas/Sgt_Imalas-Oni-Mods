using KSerialization;
using Newtonsoft.Json.Bson;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Scripts
{
	internal class VFNT_SkinReplacer : KMonoBehaviour, IReplaceableSkin
	{
		[MyCmpReq] public Building building;

		[SerializeField] public string DefaultSymbol;
		[SerializeField][Serialize] public string SelectedSkin;
		[SerializeField] public string SrcKanimContainer;
		[SerializeField] public List<string> AvailableSrcSymbols = [];
		KBatchedAnimController boxKbac;


		[MyCmpGet] KBatchedAnimController kbac;


		public KAnimFile SkinKanimFile;
		public List<string> GetAllowedSymbolNames() => AvailableSrcSymbols;
		public override void OnPrefabInit()
		{
			SkinKanimFile = Assets.GetAnim(SrcKanimContainer);
			base.OnPrefabInit();
		}

		public override void OnSpawn()
		{
			base.OnSpawn();
			SetupCustomKbac();
			ActivateSOC(SelectedSkin);
		}

		internal virtual void SetupCustomKbac()
		{
			if (this.TryGetSMI<SandboxBuilding.Instance>(out var smi))
			{
				smi.boxController.SetSymbolVisiblity((KAnimHashedString)SandboxBuilding.HASH_SANDBOX_SYMBOL, false);

				GameObject skinBoxGO = Util.NewGameObject(this.gameObject, "vfnt_sandboxSkinController");
				skinBoxGO.SetActive(false);
				Vector3 pos = transform.GetPosition() with
				{
					z = Grid.GetLayerZ(Grid.SceneLayer.BuildingFront)
				};
				skinBoxGO.transform.SetPosition(pos);
				this.boxKbac = skinBoxGO.AddComponent<KBatchedAnimController>();
				this.boxKbac.AnimFiles = [SkinKanimFile];
				this.boxKbac.initialAnim = DefaultSymbol;
				this.boxKbac.SetBlendValue(KBatchedAnimInstanceData.BlendActiveOptions.LiquidVisibilityLayer, false);
				this.boxKbac.SetBlendValue(KBatchedAnimInstanceData.BlendActiveOptions.WaterProof, true);
				skinBoxGO.SetActive(true);
				KAnimLink kanimLink = new KAnimLink(smi.castleController, this.boxKbac);
			}
			else if (this.TryGetComponent<Painting>(out var painting))
			{
				kbac.SetSymbolVisiblity("frame", false);
				GameObject skinBoxGO = Util.NewGameObject(this.gameObject, "vfnt_frameSkinController");
				skinBoxGO.SetActive(false);
				Vector3 column = (Vector3)kbac.GetSymbolTransform("frame", out bool _).GetColumn(3) with
				{
					z = Grid.GetLayerZ((building.Def.SceneLayer + 1))
				};
				skinBoxGO.transform.SetPosition(column);
				this.boxKbac = skinBoxGO.AddComponent<KBatchedAnimController>();
				this.boxKbac.AnimFiles = [SkinKanimFile];
				this.boxKbac.initialAnim = DefaultSymbol;
				this.boxKbac.Offset = Vector3.down;
				skinBoxGO.SetActive(true);
				KAnimLink kanimLink = new KAnimLink(kbac, this.boxKbac);
			}
			else
				SgtLogger.warning("No SandboxBuilding smi found");
			if (boxKbac == null)
				SgtLogger.warning("No sandbox swap KBAC found");
		}
		//void SetupSOC()
		//{
		//	if (kbac?.layering?.layerControllers?.TryGetValue(KAnim.SymbolFlags.FG, out var fgControllerBase) ?? false)
		//	{
		//		fgKbac = (fgControllerBase as KBatchedAnimController);
		//		fgKbac.usingNewSymbolOverrideSystem = true;
		//		fgSoc = fgKbac.gameObject.AddOrGet<SymbolOverrideController>();
		//	}
		//	else
		//		SgtLogger.warning("No FG KBAC found");
		//	if (kbac?.layering?.layerControllers != null)
		//	{
		//		foreach (var conmt in kbac?.layering?.layerControllers)
		//		{
		//			SgtLogger.l("Layering: " + conmt.Key.ToString());
		//		}

		//	}
		//	else
		//		SgtLogger.warning("No layering active");
		//}


		//internal void ActivateSymbolSkin(string symbolName)
		//{
		//	SwapAnim(symbolName);
		//}
		//void SwapAnim(string anim)
		//{
		//	SelectedSkin = anim;
		//	SgtLogger.l("swapping anim to " + anim);
		//	if (fgKbac == null)
		//		SgtLogger.error("FG kbac is null!");
		//	fgKbac.SwapAnims([Assets.GetAnim(anim)]);

		//}
		void ActivateSOC(string symbolName)
		{
			//kbac.SetSymbolVisiblity(TargetSymbol, false);
			if (symbolName.IsNullOrWhiteSpace())
				symbolName = DefaultSymbol;

			SelectedSkin = symbolName;
			SgtLogger.l("applying symbol skin: " + symbolName);
			boxKbac.Play(symbolName);
		}
		private Dictionary<string, KAnim.Build.Symbol> _possibleSymbols = null;
		public Dictionary<string, KAnim.Build.Symbol> GetPossibleSymbols()
		{
			if (_possibleSymbols != null)
				return _possibleSymbols;

			_possibleSymbols = new();
			foreach (var symbolName in AvailableSrcSymbols)
			{
				var symbol = UIUtils.GetSymbolFromMultiObjectAnim(SkinKanimFile, symbolName);
				if (symbol != null)
					_possibleSymbols.Add(symbolName, symbol);
				else
					SgtLogger.warning("could not find symbol for " + symbolName);
			}
			return _possibleSymbols;
		}

		public void SetSymbolSkin(string symbolName) => ActivateSOC(symbolName);

		public string GetCurrentSkin() => SelectedSkin;
	}
}
