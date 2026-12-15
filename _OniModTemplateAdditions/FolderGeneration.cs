using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Linq;

namespace _OniModTemplateAdditions
{
	public class FolderGeneration 
	{
		/// <summary>
		/// embedded as a custom tool in VS, 
		/// this generates the folder structure of a new mod
		/// </summary>
		/// <param name="args"></param>
		public static void Main(string[] args)
		{
			if (args.Length == 1 && args[0] != null)
			{
				GenerateFolders(args[0]);
			}
		}
		public static void GenerateFolders(string projectFile)
		{
			string[] folders =
			[
				"ModAssets",
				"Content",
				"Content/Defs",
				"Content/ModDb",
				"Content/Scripts",
				"Patches",
			];

			string dir = Path.GetDirectoryName(projectFile);
			foreach (string folder in folders)
			{
				Directory.CreateDirectory(Path.Combine(dir, folder));
			}

			XDocument document = XDocument.Load(projectFile);
			XElement project = document.Root!;
			XElement itemGroup = new XElement("ItemGroup");
			foreach (string folder in folders)
			{
				itemGroup.Add(
					new XElement("Folder",
						new XAttribute("Include",
							folder.Replace('/', '\\') + "\\")));
			}

			project.Add(itemGroup);
			document.Save(projectFile);
		}
	}
}
