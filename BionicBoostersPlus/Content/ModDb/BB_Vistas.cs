using Steamworks;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UtilLibs;

namespace BionicBoostersPlus.Content.ModDb
{
	public class BB_Vistas
	{
		public const string SpritePath = "vistas/bbp_cyberpunk/";
		public const string ID = "BBP_CyberpunkVista";
		static GameObject VistaPrefab;
		public static void RegisterCustomVista()
		{
			VistaConfigs.VISTAS.Add(
				new()
				{
					id = ID,
					vistaPrefabID = ID,
					spritePath = SpritePath,
					icon = "vista_icon_bbp_cyberpunk",
					width = 20,
					height = 14,
					isStartingBaseVista = true,
					dlcIdFrom = DlcManager.DLC3_ID,
				}
			);

		}
		internal static void AssetInit()
		{

			var swamp = Assets.instance.vistasPrefabs.Find(v => v.name == "SwampVista");
			if (swamp == null)
			{
				SgtLogger.error("no swamp vista found!");
				return;
			}
			VistaPrefab = Util.KInstantiate(swamp);
			VistaPrefab.name = ID;
			UnityEngine.Object.DontDestroyOnLoad(VistaPrefab);
			var vistaBody = VistaPrefab.transform.GetChild(0);
			vistaBody.localPosition = new(-4.6f, -1.25f);
			vistaBody.localScale = new(0.5f, 0.5f);

			Assets.instance.vistasPrefabs.Add(VistaPrefab);
			//SgtLogger.l("VISTA DUMP");
			//foreach (var vista in Assets.instance.vistasPrefabs)
			//{
			//	SgtLogger.l(vista.name + " scale " + vista.transform.localScale.ToString());
			//	var body = vista.transform.Find("body");
			//	SgtLogger.l(body.localScale.ToString() + ", " + body.localPosition.ToString());
			//}
		}
	}
}
