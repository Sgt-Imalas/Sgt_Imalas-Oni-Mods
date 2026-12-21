using System;
using System.Collections.Generic;
using System.Text;
using UtilLibs;
using static STRINGS.UI.SANDBOXTOOLS.SETTINGS;

namespace AkisSnowThings.Content.Scripts.Entities
{
	internal class SpawnDigger : KMonoBehaviour, ISim200ms
	{
		[MyCmpReq] OccupyArea occupyArea;
		[MyCmpReq] EntombVulnerable entomb;

		bool markedForRemoval = false;
		public override void OnSpawn()
		{
			RemoveAfterGamestart();
			base.OnSpawn();
		}

		public void Sim200ms(float dt)
		{
			RemoveAfterGamestart();
			if (markedForRemoval)
				return;
			if (!entomb.isEntombed)
				return;

			var cells = occupyArea.GetOccupiedGridCells();
			//SgtLogger.l("Digging spawn cells: " + cells.Length);
			foreach(var cell in cells)
			{
				if(Grid.IsValidCell(cell) && Grid.Solid[cell] && !Grid.Foundation[cell] && Grid.Element[cell].id != SimHashes.Unobtanium && Grid.Element[cell].id != SimHashes.Katairite)
				{
					SimMessages.ReplaceAndDisplaceElement(cell, SimHashes.Oxygen, CellEventLogger.Instance.TemplateLoader, 0.8f, UtilMethods.GetKelvinFromC(-10), byte.MaxValue,0);
				}
			}
		}

		void RemoveAfterGamestart()
		{
			if(GameClock.Instance.GetTimePlayedInSeconds() > 60 && !markedForRemoval)
			{
				//SgtLogger.l("Removing SpawnDigger from " + gameObject.name);
				markedForRemoval = true;
				Destroy(this);
			}
		}
	}
}
