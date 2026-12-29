using System;
using System.IO;
using System.Text.Json;
namespace Configuration;
internal sealed class AppSettings {public string ApplicationName{get;set;}="HelpDesk Pro";public string Environment{get;set;}="Development";public int MaximumTicketsPerPage{get;set;}=10;}
internal static class Program {static void Main(){
string path=Path.Combine(AppContext.BaseDirectory,"appsettings.json");AppSettings s=new();
if(File.Exists(path))s=JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path))??new AppSettings();
else Console.WriteLine("Settings file missing; using defaults.");
string? env=System.Environment.GetEnvironmentVariable("HELPDESK_ENVIRONMENT");if(!string.IsNullOrWhiteSpace(env))s.Environment=env;
Console.WriteLine($"Application: {s.ApplicationName}");Console.WriteLine($"Environment: {s.Environment}");Console.WriteLine($"Maximum tickets/page: {s.MaximumTicketsPerPage}");
}}
