using System;
using System.Collections.Generic;
using System.Linq;
namespace LINQ;
public sealed record Ticket(int Id,string Title,string Category,string Priority,int Hours,bool IsResolved);
internal static class Program {
static void Main() {
List<Ticket> tickets = [
new(1001,"Laptop not starting","Hardware","High",3,false),
new(1002,"Password reset","Account","Low",1,true),
new(1003,"Network disconnected","Network","High",2,false),
new(1004,"Printer not working","Hardware","Medium",4,true),
new(1005,"Email access issue","Account","Medium",2,false),
new(1006,"VPN connection issue","Network","High",5,true)];
Console.WriteLine("ALL TICKETS"); tickets.ForEach(Console.WriteLine);
Console.WriteLine("\nHIGH PRIORITY"); foreach(var t in tickets.Where(t=>t.Priority=="High")) Console.WriteLine(t.Title);
Console.WriteLine("\nTITLES"); foreach(var title in tickets.Select(t=>t.Title)) Console.WriteLine(title);
Console.WriteLine("\nSORTED BY HOURS"); foreach(var t in tickets.OrderBy(t=>t.Hours)) Console.WriteLine($"{t.Title}: {t.Hours}");
Console.WriteLine($"\nTotal: {tickets.Count}, Unresolved: {tickets.Count(t=>!t.IsResolved)}, Hours: {tickets.Sum(t=>t.Hours)}, Average: {tickets.Average(t=>t.Hours):F1}");
Console.WriteLine("\nGROUP BY CATEGORY"); foreach(var g in tickets.GroupBy(t=>t.Category)){Console.WriteLine(g.Key);foreach(var t in g)Console.WriteLine(" - "+t.Title);}
Console.WriteLine("\nFIRST HIGH: "+tickets.FirstOrDefault(t=>t.Priority=="High")?.Title);
var query=from t in tickets where !t.IsResolved orderby t.Title select t.Title;
Console.WriteLine("\nQUERY SYNTAX"); foreach(var title in query)Console.WriteLine(title);
var deferred=tickets.Where(t=>t.Priority=="Low"); tickets.Add(new(1007,"New low priority issue","Other","Low",1,false));
Console.WriteLine("Deferred query count after adding item: "+deferred.Count());
}}
