using System;
using System.IO;
using System.Text.Json;
namespace FileHandling;
public sealed record TicketNote(int TicketId,string Note,DateTime CreatedAt);
internal static class Program {static void Main(){
string dir=Path.Combine(AppContext.BaseDirectory,"Output");Directory.CreateDirectory(dir);
string txt=Path.Combine(dir,"ticket-note.txt");string jsonPath=Path.Combine(dir,"ticket-note.json");
File.WriteAllText(txt,"Ticket 1001: Laptop is not starting.");
Console.WriteLine(File.ReadAllText(txt));
var note=new TicketNote(1001,"Laptop is not starting.",DateTime.Now);
File.WriteAllText(jsonPath,JsonSerializer.Serialize(note,new JsonSerializerOptions{WriteIndented=true}));
TicketNote? restored=JsonSerializer.Deserialize<TicketNote>(File.ReadAllText(jsonPath));
Console.WriteLine($"Restored ticket: {restored?.TicketId} - {restored?.Note}");
Console.WriteLine("Saved files: "+dir);
}}
