using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
namespace AIIntegration;
public interface IAiAssistant {Task<string> AskAsync(string prompt,CancellationToken token=default);}
public sealed class MockAiAssistant : IAiAssistant {
public Task<string> AskAsync(string prompt,CancellationToken token=default){token.ThrowIfCancellationRequested();return Task.FromResult($"[Demo response] You asked: {prompt}\nSuggested next step: check category, priority, and troubleshooting history.");}
}
// Example structure for a provider API. Configure BaseAddress and authentication securely.
public sealed class HttpAiAssistant(HttpClient client) : IAiAssistant {
public async Task<string> AskAsync(string prompt,CancellationToken token=default){
using var request=new HttpRequestMessage(HttpMethod.Post,"chat/completions");
request.Content=System.Net.Http.Json.JsonContent.Create(new{messages=new[]{new{role="user",content=prompt}}});
using var response=await client.SendAsync(request,token);response.EnsureSuccessStatusCode();
return await response.Content.ReadAsStringAsync(token);
}}
internal static class Program {static async Task Main(){
Console.WriteLine("Offline AI integration structure demo; no API key or network call.");
IAiAssistant assistant=new MockAiAssistant();
Console.WriteLine(await assistant.AskAsync("Suggest steps for a laptop that will not start."));
Console.WriteLine("Never commit API keys or send confidential ticket data to an AI service.");
}}
