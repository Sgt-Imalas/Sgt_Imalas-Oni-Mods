using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using KSerialization;
using ComplexFabricatorRibbonController.Content.Defs.Buildings;
using UnityEngine;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Runtime.InteropServices;

namespace ComplexFabricatorRibbonController.Content.Scripts.Buildings
{
	class ComplexFabricatorRecipeControlAttachment : KMonoBehaviour//, ICheckboxControl
	{
		[MyCmpReq] LogicPorts logicPorts;
		[MyCmpReq] BuildingComplete building;
		[MyCmpGet] KSelectable selectable;
		[MyCmpGet] KBatchedAnimController kbac;

		ComplexFabricator ParentFab;
		public bool HasParentFab => ParentFab != null;

		public static HashSet<ComplexFabricatorRecipeControlAttachment> AllAttachments = new HashSet<ComplexFabricatorRecipeControlAttachment>();
		public static void ClearCache() => AllAttachments.Clear();

		[Serialize]
		public string[] selectedRecipeIds = [null, null, null, null];
		bool[] RibbonBits = null;
		bool[] noSelectedRecipesWithOnBits = [false, false, false, false];

		bool anyGreenBitNoRecipe = false;

		public int Cell => _cell;
		private int _cell = -1;
		private int handle = -1;
		private HandleVector<int>.Handle partitionerEntry;
		Coroutine PendingReattachmentCheck = null;

		public override void OnSpawn()
		{
			_cell = Grid.PosToCell(this);
			base.OnSpawn();
			TryReattach();
			handle = Subscribe((int)GameHashes.LogicEvent, OnLogicValueChanged);
			AllAttachments.Add(this);
			partitionerEntry = GameScenePartitioner.Instance.Add("ComplexFabricatorRecipeControlAttachment.RefreshAttachement", (object)this.gameObject, building.GetExtents(), GameScenePartitioner.Instance.objectLayers[(int)ObjectLayer.Building], (ctx, data) => (ctx as ComplexFabricatorRecipeControlAttachment).OnAttachableBuildingChanged(data), this);

			UpdateSymbolColors();
			StartCoroutine(FrameDelayedSpawn());
		}
		IEnumerator FrameDelayedSpawn()
		{
			yield return null;
			TryReattach();
			RefreshStatusItems();
			UpdateSymbolColors();
			RefreshRecipeOrders();
		}
		public override void OnCleanUp()
		{
			if (PendingReattachmentCheck != null)
				StopCoroutine(PendingReattachmentCheck);
			GameScenePartitioner.Instance.Free(ref this.partitionerEntry);
			AllAttachments.Remove(this);
			base.OnCleanUp();
			Unsubscribe(handle);
		}

		void RefreshStatusItems()
		{
			selectable.SetStatusItem(Db.Get().StatusItemCategories.Role, HasParentFab ? null : ModAssets.StatusItems.NotAttachedToFabricator);
			selectable.SetStatusItem(Db.Get().StatusItemCategories.Power, anyGreenBitNoRecipe ? ModAssets.StatusItems.GreenBitNoRecipe : null, this);
		}
		public static string GreenBitRecipeCallback(string text, object data)
		{
			if (data is not ComplexFabricatorRecipeControlAttachment attachment)
				return text;
			var builder = KleiStringBuilder.BorrowFromPool();

			var recipeCount = attachment.selectedRecipeIds.Length;
			for (int i = 0; i < recipeCount; i++)
			{
				bool bitAffected = attachment.noSelectedRecipesWithOnBits[i];
				if (bitAffected)
				{
					builder.Append(i + 1);
					if (i < recipeCount - 1)
						builder.Append(',');
				}
			}
			return string.Format(text, builder.TakeContent());
		}

		void RefreshRecipeOrders()
		{
			if(ParentFab == null)
				return;

			var recipeManager = ComplexRecipeManager.Get();
			anyGreenBitNoRecipe = false;

			for (int i = 0; i < selectedRecipeIds.Length; i++)
			{
				bool bitOn = GetBitState(i);

				if (selectedRecipeIds[i] == null)
				{
					if (bitOn)
						anyGreenBitNoRecipe = true;
					noSelectedRecipesWithOnBits[i] = true;
					continue;
				}
				var recipe = recipeManager.GetRecipe(selectedRecipeIds[i]);
				if (recipe == null)
				{
					if (bitOn)
						anyGreenBitNoRecipe = true;
					noSelectedRecipesWithOnBits[i] = true;
					continue;
				}
				noSelectedRecipesWithOnBits[i] = false;
				ParentFab.SetRecipeQueueCount(recipe, bitOn ? ComplexFabricator.QUEUE_INFINITE : 0);
			}
			RefreshStatusItems();
		}

		public void Detatch()
		{
			ParentFab = null;
			RefreshStatusItems();
		}

		void OnAttachableBuildingChanged(object _)
		{
			if (PendingReattachmentCheck != null)
				return;
			PendingReattachmentCheck = StartCoroutine(DelayedReattach());
		}

		IEnumerator DelayedReattach()
		{
			yield return null;
			TryReattach();
			RefreshStatusItems();
			PendingReattachmentCheck = null;
		}

		public void TryReattach()
		{
			ParentFab = null;
			var pos = Grid.PosToCell(this);
			var go = Grid.Objects[pos, (int)ObjectLayer.Building];
			if (go == null)
			{
				return;
			}
			if (!go.TryGetComponent<ComplexFabricator>(out var fab))
			{
				return;
			}
			ParentFab = fab;
			CleanupSelectedRecipes();
		}
		void CleanupSelectedRecipes()
		{
			if (ParentFab == null)
			{
				return;
			}
			var recipeIds = ParentFab.GetRecipes().Select(r => r.id).ToHashSet();

			for (int i = 0; i < selectedRecipeIds.Length; i++)
			{
				var recipeId = selectedRecipeIds[i];
				if (recipeId != null && !recipeIds.Contains(recipeId))
					selectedRecipeIds[i] = null;
			}
			RefreshRecipeOrders();
		}


		public static bool InstantBuild => DebugHandler.InstantBuildMode || Game.Instance.SandboxModeActive && SandboxToolParameterMenu.instance.settings.InstantBuild;
		public bool TryGetAvailableRecipes(out List<Tuple<ComplexRecipe, int, bool>> recipeList)
		{
			//recipe, inUseOnBit, inUseOnOwnComponent
			recipeList = new();
			if (ParentFab == null)
				return false;

			foreach (var recipe in ParentFab.GetRecipes())
			{
				if (!InstantBuild)
				{
					if (!recipe.IsRequiredTechUnlocked()
						|| recipe.RequiresAllIngredientsDiscovered && recipe.ingredients.Any(ingredient => !DiscoveredResources.Instance.IsDiscovered(ingredient.material))
						|| recipe.ingredients.All(ingredient => !DiscoveredResources.Instance.IsDiscovered(ingredient.material)))
					{
						continue;
					}
				}

				bool recipeSelectedOnOwn = false;
				int recipeSelectedOnBit = -1;

				foreach (var attachment in AllAttachments)
				{
					if (attachment.ParentFab != ParentFab)
						continue;

					if (attachment.IsRecipeSelected(recipe, out int onBit))
					{
						recipeSelectedOnOwn = (attachment == this);
						recipeSelectedOnBit = onBit;
						break;
					}
				}
				recipeList.Add(new(recipe, recipeSelectedOnBit, recipeSelectedOnOwn));

			}
			return recipeList.Any();
		}

		public bool IsRecipeSelected(ComplexRecipe recipe, out int bit)
		{
			bit = -1;
			if (recipe == null)
				return false;
			if (ParentFab == null)
				return false;
			if (recipe == null)
				return false;
			if (selectedRecipeIds.Contains(recipe.id))
			{
				bit = Array.IndexOf(selectedRecipeIds, recipe.id);
				return true;
			}
			return false;
		}
		private void OnLogicValueChanged(object data)
		{
			LogicValueChanged logicValueChanged = (LogicValueChanged)data;
			if (logicValueChanged.portID != ComplexFabricatorRecipeControlAttachmentConfig.PORT_ID)
				return;
			UpdateSignalBitmap();
			UpdateSymbolColors();
			RefreshRecipeOrders();
		}
		void UpdateSymbolColors()
		{
			var colourOn = (Color)GlobalAssets.Instance.colorSet.logicOn;
			colourOn.a = 1; //a is 0 for these by default, but that doesnt allow tinting the symbols here

			var colourOff = (Color)GlobalAssets.Instance.colorSet.logicOff;
			colourOff.a = 1; //a is 0 for these by default, but that doesnt allow tinting the symbols here
			for (int i = 0; i < selectedRecipeIds.Length; ++i)
			{
				var enabled = GetBitState(i);
				kbac.SetSymbolTint($"input{i + 1}_bloom", enabled ? colourOn : colourOff);
			}

		}
		public bool GetBitState(int index)
		{
			if (RibbonBits == null)
				UpdateSignalBitmap();
			return RibbonBits[index];
		}

		void UpdateSignalBitmap()
		{
			var inputBitsInt = logicPorts.GetInputValue(ComplexFabricatorRecipeControlAttachmentConfig.PORT_ID);
			BitArray inputs = new BitArray([inputBitsInt]);
			RibbonBits = new bool[inputs.Count];
			inputs.CopyTo(RibbonBits, 0);
		}

		public ComplexRecipe GetRecipe(int bit)
		{
			if (bit < 0 || bit >= selectedRecipeIds.Length)
				return null;

			if (selectedRecipeIds[bit] == null)
				return null;

			return ComplexRecipeManager.Get().GetRecipe(selectedRecipeIds[bit]);
		}

		public void SetRecipe(int bit, ComplexRecipe recipe)
		{
			string recipeId = null;
			if (recipe != null)
			{
				recipeId = recipe.id;
			}

			if (recipe != null && !ParentFab.GetRecipes().Contains(recipe)) //trying to set a recipe that is not available on this fabricator
				return;

			if (IsRecipeSelected(recipe, out int inUse) && inUse != bit)
				return;
			selectedRecipeIds[bit] = recipeId;
			RefreshRecipeOrders();
		}
		#region BlueprintsV2 Integration
		/// <summary>
		/// This static method will allow you to apply any additional data stored previously in Blueprints_GetData.
		/// </summary>
		/// <param name="source">The Gameobject of the newly constructed building</param>
		/// <param name="data">the additional data stored in the object that was generated by Blueprints_GetData</param>
		public static void Blueprints_SetData(GameObject source, JObject data)
		{
			if (source.TryGetComponent<ComplexFabricatorRecipeControlAttachment>(out var behavior))
			{
				var t1 = data.GetValue("selectedRecipeIds");
				if (t1 == null)
					return;
				var Key1 = t1.Value<string>(); //serialized string of the selectedRecipeIds
				if (Key1 == null)
					return;

				var selectedRecipeIds = JsonConvert.DeserializeObject<string[]>(Key1);
				for (int i = 0; i < selectedRecipeIds.Length; i++)
				{
					var recipe = ComplexRecipeManager.Get().GetRecipe(selectedRecipeIds[i]);
					behavior.SetRecipe(i, recipe);
				}

			}
		}
		/// <summary>
		/// This static method takes in the source gameobject and returns a JObject with all the additional data you give it. this data is then stored in the blueprint
		/// </summary>
		/// <param name="source">the gameobject the blueprint is made from</param>
		/// <returns>JObject of all the data to be stored in the blueprint</returns>
		public static JObject Blueprints_GetData(GameObject source)
		{
			if (source.TryGetComponent<ComplexFabricatorRecipeControlAttachment>(out var behavior))
			{
				return new JObject()
				{
					{ "selectedRecipeIds", JsonConvert.SerializeObject(behavior.selectedRecipeIds)},
				};
			}
			return null;
		}
		#endregion
		#region checkbox 

		//public string CheckboxTitleKey => throw new NotImplementedException();

		//public string CheckboxLabel => throw new NotImplementedException();

		//public string CheckboxTooltip => throw new NotImplementedException();
		//public bool GetCheckboxValue()
		//{
		//	throw new NotImplementedException();
		//}

		//public void SetCheckboxValue(bool value)
		//{
		//	throw new NotImplementedException();
		//}
		#endregion
	}
}
