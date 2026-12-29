using System;
using System.Reflection;
using System.Runtime.InteropServices;
namespace DotNetPlatform;
internal static class Program {static void Main(){
Console.WriteLine($".NET version: {Environment.Version}");
Console.WriteLine($"OS: {RuntimeInformation.OSDescription}");
Console.WriteLine($"Architecture: {RuntimeInformation.ProcessArchitecture}");
Console.WriteLine($"Framework: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"64-bit process: {Environment.Is64BitProcess}");
Console.WriteLine("\nConcept: C# is compiled to Intermediate Language (IL); the .NET runtime executes managed code and provides services such as garbage collection and exception handling.");
Assembly a=Assembly.GetExecutingAssembly();
Console.WriteLine($"\nAssembly: {a.GetName().Name}, Version: {a.GetName().Version}");
foreach(Type t in a.GetTypes())Console.WriteLine(t.FullName);
}}
