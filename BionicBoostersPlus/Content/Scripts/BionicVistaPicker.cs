using BionicBoostersPlus.Content.ModDb;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace BionicBoostersPlus.Content.Scripts
{
	internal class BionicVistaPicker : KMonoBehaviour
	{
		int handle;
		public override void OnSpawn()
		{
			handle	 = Game.Instance.Subscribe((int)GameHashes.StartGameUser, OnGameStarted);
			base.OnSpawn();
		}
		public override void OnCleanUp()
		{
			Game.Instance.Unsubscribe(handle);
			base.OnCleanUp();
		}
		void OnGameStarted(object _)
		{
			var printer = Components.RoleStations[0];
			if (printer == null)
				return;
			if (!printer.TryGetComponent<BuildingFacade>(out var skinHolder))
				return;
			if (skinHolder.CurrentFacade == "permit_hqbase_cyberpunk" && GameClock.Instance?.GetTimeInCycles() < 2)
			{
				var startVista = GetStartingVista();
				if (startVista == null)
					return;

				Util.KDestroyGameObject(startVista.gameObject);
				GameObject gameObject = Scenario.SpawnPrefab(Grid.PosToCell(skinHolder), 0, 0, BB_Vistas.ID, Grid.SceneLayer.Background);
				gameObject.SetActive(true);
			}
		}

		private Vista GetStartingVista()
		{
			foreach (Vista worldItem in Components.Vistas.GetWorldItems(ClusterManager.Instance.activeWorldId))
			{
				if (!worldItem.IsDespawning && worldItem.anchorToPrintingPod)
					return worldItem;
			}
			return (Vista)null;
		}
	}
}
