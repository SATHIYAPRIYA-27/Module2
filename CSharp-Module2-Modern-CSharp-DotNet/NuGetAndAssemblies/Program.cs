using System;
using System.Linq;
using System.Reflection;
namespace NuGetAndAssemblies;
internal static class Program {static void Main(){
Console.WriteLine("NuGet is the .NET package manager.");
Assembly a=Assembly.GetExecutingAssembly();
Console.WriteLine($"Assembly: {a.GetName().Name}");
Console.WriteLine($"Version: {a.GetName().Version}");
Console.WriteLine("Types in this assembly:");
foreach(string n in a.GetTypes().Select(t=>t.Name).OrderBy(x=>x))Console.WriteLine(n);
Console.WriteLine("\nUseful commands:");
Console.WriteLine("dotnet add package PACKAGE_NAME");
Console.WriteLine("dotnet list package");
Console.WriteLine("dotnet restore");
Console.WriteLine("dotnet build");
Console.WriteLine("dotnet remove package PACKAGE_NAME");
Console.WriteLine("\nThis demo uses only built-in .NET libraries; no package restore is needed.");
}}
