using System.Collections.Generic;
using UtilLibs;

namespace Dupery
{
	class AccessoryPool
	{
		private Dictionary<string, Dictionary<string, Accessory>> pool;

		public AccessoryPool()
		{
			pool = new Dictionary<string, Dictionary<string, Accessory>>
			{
				{ "Hair", new Dictionary<string, Accessory>() }
			};
		}
		public bool TryGetAccessory(string slotId, string accessoryKey, out Accessory accessory)
		{
			accessory = null;
			if (!pool.ContainsKey(slotId) || accessoryKey == null)
				return false;
			return pool[slotId].TryGetValue(accessoryKey, out accessory);
		}
		public bool HasCustomAccessory(string slotId, string accessoryKey)
		{
			if (!pool.ContainsKey(slotId) || accessoryKey == null)
				return false;
			return pool[slotId].ContainsKey(accessoryKey);
		}

		public void Add(string slotId, string accessoryKey, Accessory accessory)
		{
			if (!pool.ContainsKey(slotId))
				pool[slotId] = [];

			pool[slotId][accessoryKey] = accessory;
		}
	}
}
