using System;
using System.Collections.Generic;
using System.Text;

namespace _3GuBsVisualFixesNTweaks.Scripts
{
	internal interface IReplaceableSkin
	{
		List<string> GetAllowedSymbolNames();
		Dictionary<string, KAnim.Build.Symbol> GetPossibleSymbols();
		void SetSymbolSkin(string symbolName);
		string GetCurrentSkin();
	}
}
