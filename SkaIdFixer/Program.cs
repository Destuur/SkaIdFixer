using System.Diagnostics;
using System.Xml.Linq;

class Program
{
	static void Main()
	{
		string fileName = "settingsX.xml";
		string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

		Console.WriteLine("Start editing: " + filePath);

		if (!File.Exists(filePath))
		{
			Console.WriteLine("No file found!");
			Console.ReadKey();
			return;
		}

		XDocument doc = XDocument.Load(filePath);

		var skaldProjects = doc.Descendants("SkaldProject")
							   .Where(sp => sp.Attribute("DatabaseSchema") == null)
							   .ToList();

		Console.WriteLine($"Number of SkaId projects without \"DatabaseSchema\" attribute: {skaldProjects.Count}");

		foreach (var project in skaldProjects)
		{
			project.SetAttributeValue("DatabaseSchema", "kcd2");

			var modIdAttr = project.Attributes().FirstOrDefault(x => x.Name == "ModId");
			string modId = modIdAttr != null ? modIdAttr.Value : "No Id found";

			Console.WriteLine($"DatabaseSchema at {modId} added.");
		}

		doc.Save(filePath);
		Console.WriteLine("Changes were saved.");

		string appName = "Skald2.exe";
		string appPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, appName);
		if (File.Exists(appPath))
		{
			Console.WriteLine("Starting skald.exe...");
			Process.Start(new ProcessStartInfo
			{
				FileName = appPath,
				WorkingDirectory = Path.GetDirectoryName(appPath) ?? "",
				UseShellExecute = true
			});
		}
		else
		{
			Console.WriteLine("App not found!");
		}
	}
}
