using System;
using System.Collections.Generic;
namespace ExtensionMethods;
public static class TicketExtensions {
public static string ToTicketCode(this int id)=>$"HD-{id:D5}";
public static bool IsHighPriority(this string priority)=>string.Equals(priority,"High",StringComparison.OrdinalIgnoreCase);
public static void PrintEach<T>(this IEnumerable<T> items){foreach(T item in items)Console.WriteLine(item);}
}
internal static class Program {static void Main(){
Console.WriteLine(27.ToTicketCode()); Console.WriteLine("high".IsHighPriority());
List<string> titles=["Laptop issue","Password reset","Network issue"]; titles.PrintEach();
}}
