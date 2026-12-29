using System;
using System.Threading;
using System.Threading.Tasks;
namespace AsyncProgramming;
internal static class Program {
static async Task Main(){
Console.WriteLine("Loading ticket..."); await GetTicketAsync(1001);
Task<string> a=GetUserAsync(); Task<string> b=GetCategoryAsync();
await Task.WhenAll(a,b); Console.WriteLine(a.Result); Console.WriteLine(b.Result);
using var cts=new CancellationTokenSource(); cts.CancelAfter(500);
try{await LongOperationAsync(cts.Token);}catch(OperationCanceledException){Console.WriteLine("Operation cancelled safely.");}
}
static async Task GetTicketAsync(int id){await Task.Delay(700);Console.WriteLine($"Ticket {id} loaded.");}
static async Task<string> GetUserAsync(){await Task.Delay(400);return "User data loaded";}
static async Task<string> GetCategoryAsync(){await Task.Delay(600);return "Category data loaded";}
static async Task LongOperationAsync(CancellationToken token){for(int i=1;i<=5;i++){token.ThrowIfCancellationRequested();Console.WriteLine($"Working step {i}");await Task.Delay(300,token);}}
}
