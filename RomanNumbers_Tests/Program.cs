using System.Diagnostics;
using Xunit;

namespace RomanNumbers_Tests;

public class RomanNumberConversionTests
{
	// [Fact]
	// public void TestConsoleOutput()
	// {
	// 	// Setup test file
	// 	var testFilePath = Path.GetTempFileName();
	// 	File.WriteAllText(testFilePath, "42\n99");
	//
	// 	// Redirect console output
	// 	var originalOut = Console.Out;
	// 	using var output = new StringWriter();
	// 	Console.SetOut(output);
	//
	// 	// Run your minimal program
	// 	Program.Main(new[] { testFilePath });
	//
	// 	// Check results
	// 	var result = output.ToString().Trim();
	// 	Assert.Equal("XLII\nXCIX", result);
	//
	// 	// Cleanup
	// 	Console.SetOut(originalOut);
	// 	File.Delete(testFilePath);
	// }

	[Fact]
	public void TestEndToEnd()
	{
		// Create test input file
		// var inputPath = Path.Combine(Path.GetTempPath(), "test-input.txt");
		// File.WriteAllText(inputPath, "27\n238\n2019");
		var programPath = "C:\\source\\playground\\code_golf\\RomanNumbers_Tests\\bin\\Debug\\net9.0\\RomanNumbers.exe";
		var inputFilePath = "C:\\source\\playground\\code_golf\\RomanNumbers_Tests\\input.txt";
		var expectedOutputFilePath = "C:\\source\\playground\\code_golf\\RomanNumbers_Tests\\output.txt";

		var expectedOutput = File.ReadAllText(expectedOutputFilePath);
		var expectedOutputLines = expectedOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

		// Build process to run your compiled app
		var process = new Process
		{
			StartInfo = new ProcessStartInfo
			{
				FileName = programPath,
				Arguments = inputFilePath,
				RedirectStandardOutput = true,
				UseShellExecute = false
			}
		};

		// Run and capture output
		process.Start();
		var output = process.StandardOutput.ReadToEnd();
		var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

		Assert.NotEmpty(lines);
		for (var i = 0; i < lines.Length; i++)
		{
			var line = lines[i];
			var expected = expectedOutputLines[i];
			Assert.Equal(expected, line);
		}
		
		process.WaitForExit();

		//Assert.Equal("XXVII\nCCXXXVIII\nMMXIX", output.Trim());
		//File.Delete(inputPath);
	}
}