using Steamworks;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UtilLibs;
using static AmbienceManager;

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
			VistaPrefab = VistaBuilder.Create(ID)
				.Offset(new(-4.6f, -1.25f))
				.Scale(new(0.5f, 0.5f))
				.AddLayer(-0.12f)
				.AddLayer(-0.09f)
				.AddLayer(-0.05f)
				.Build();
			UnityEngine.Object.DontDestroyOnLoad(VistaPrefab);
		}
	}
}
