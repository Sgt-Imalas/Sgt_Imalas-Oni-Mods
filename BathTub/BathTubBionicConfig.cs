using STRINGS;
using System;
using System.Collections.Generic;
using System.Text;
using TUNING;
using UnityEngine;
using UtilLibs;

namespace BathTub
{
	internal class BathTubBionicConfig : IBuildingConfig
	{
		public static string ID = "SgtImalas_BathTubBionic";
		public static float BathingTime = 36f;
		public override string[] GetRequiredDlcIds() => DlcManager.DLC3;

		public override BuildingDef CreateBuildingDef()
		{

			SoundUtils.CopySoundsToAnim("bathtub_oily_kanim", "hottub_kanim");
			float[] construction_mass = new float[2] { 500f, 200f };
			string[] construction_materials = new string[2]
			{
				"PreciousRock",
				"Metal"
			};
			EffectorValues tieR3 = NOISE_POLLUTION.NOISY.TIER3;
			EffectorValues tieR1 = TUNING.BUILDINGS.DECOR.BONUS.TIER3;
			EffectorValues noise = tieR3;
			BuildingDef buildingDef = BuildingTemplates.CreateBuildingDef(ID, 3, 2, "bathtub_oily_kanim", 30, 10f, construction_mass, construction_materials, 1600f, BuildLocationRule.OnFloor, tieR1, noise);
			buildingDef.SceneLayer = Grid.SceneLayer.BuildingFront;

			buildingDef.Overheatable = false;
			//buildingDef.EnergyConsumptionWhenActive = 0;
			//buildingDef.SelfHeatKilowattsWhenActive = 0f;
			//buildingDef.ExhaustKilowattsWhenActive = 0.5f;
			buildingDef.InputConduitType = ConduitType.Liquid;
			//buildingDef.OutputConduitType = ConduitType.Liquid;
			buildingDef.ViewMode = OverlayModes.LiquidConduits.ID;
			buildingDef.AudioCategory = "Metal";
			buildingDef.UtilityInputOffset = new CellOffset(-1, 0);
			//buildingDef.RequiresPowerInput = true;
			//buildingDef.PowerInputOffset = new CellOffset(-2, 0);
			buildingDef.AddSearchTerms((string)SEARCH_TERMS.BIONIC);
			buildingDef.AddSearchTerms((string)SEARCH_TERMS.MEDICINE);
			return buildingDef;
		}

		public float OIL_CAPACITY = 800f;
		public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
		{
			go.AddOrGet<LoopingSounds>();
			if (go.TryGetComponent<KPrefabID>(out var kPrefabID))
			{
				kPrefabID.AddTag(RoomConstraints.ConstraintTags.BionicUpkeepType);
				kPrefabID.AddTag(GameTags.CodexCategories.BionicBuilding);
			}

			ConduitConsumer conduitConsumer = go.AddOrGet<ConduitConsumer>();
			conduitConsumer.conduitType = ConduitType.Liquid;
			conduitConsumer.capacityTag = GameTags.LubricatingOil;
			conduitConsumer.wrongElementResult = ConduitConsumer.WrongElementResult.Store;
			conduitConsumer.capacityKG = OIL_CAPACITY;
			
			Storage storage = go.AddOrGet<Storage>();
			storage.capacityKg = OIL_CAPACITY;
			storage.SetDefaultStoredItemModifiers(Storage.StandardSealedStorage);
			go.AddOrGet<RequireOutputs>().ignoreFullPipe = true;

			var bathtub = go.AddOrGet<BathTubOil>();
			bathtub.oilStorage = storage;
			bathtub.BathTubCapacity = OIL_CAPACITY;
			bathtub.BathTubWaterThreshold = OIL_CAPACITY * 0.6f;

			go.AddOrGetDef<RocketUsageRestriction.Def>();
		}

		public override void DoPostConfigureComplete(GameObject go)
		{
		}
	}

}
