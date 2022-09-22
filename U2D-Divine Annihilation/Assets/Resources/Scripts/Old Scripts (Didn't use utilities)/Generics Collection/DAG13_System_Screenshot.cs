//=========== Written by Arthur W. Sheldon AKA Lizband_UCC ====================
//
// Purpose: Take a screenshot with the current camera resolution and save to the documents path
// Applied to: Root of the SystemManager
// Notes: Code expertly copied and pasted from
//       https://gamedevplanet.com/how-to-take-a-screenshot-from-within-your-game-in-unity/
//
//=============================================================================

using UnityEngine;
using System;
using System.IO;

public class DAG13_System_Screenshot : MonoBehaviour
{

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F12))
		{
			SaveScreenshotToDocuments();
		}
	}

	private void SaveScreenshotToDocuments()
	{
		string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
		string screenshotPath = Path.Combine(documentsPath, Application.productName, "Screenshots");

		DirectoryInfo screenshotDirectory = Directory.CreateDirectory(screenshotPath);
		print(screenshotPath);
		string timeNow = DateTime.Now.ToString("dd-MMMM-yyyy HHmmss");
		ScreenCapture.CaptureScreenshot(Path.Combine(screenshotDirectory.FullName, "DA-"+timeNow+".png"));
	}
}
