using System.Text.Json;
using Azure.AI.OpenAI;
using Azure.Identity;
using dotenv.net;
using Microsoft.Agents.AI;
using OpenAI.Chat;

DotEnv.Load();

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT") ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT não está configurado.");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? "gpt-5.4-mini";

AIAgent writer = new AzureOpenAIClient(
        new Uri(endpoint),
        new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(instructions: "Você é um especialista em escrever posts para o LinkedIn pode receber um post inicial ou apenas a sugestão de tópico e criar post em markdown. não adicione sugestões", name: "escritor");

var session = await writer.CreateSessionAsync();

AIAgent reviewer = new AzureOpenAIClient(
        new Uri(endpoint),
        new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(instructions: "Você é um especialista em revisar posts do LinkedIn e sugerir mudanças e dar uma classificação BOM, EXCELENTE, PRECISA_TRABALHO, não adicione sugestões após a revisão", name: "revisor");

var post = await writer.RunAsync("Preciso escrever um post ruim sobre minimal api .net apenas retorne o post em markdown não adicione sugestões", session);

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine(post);
Console.ResetColor();
Console.WriteLine();

while (true)
{
    var reviewPost = await reviewer.RunAsync(post.Text);

    if (reviewPost.Text.Contains("BOM") || reviewPost.Text.Contains("EXCELENTE"))
    {
        Console.WriteLine("Post aprovado!");
        break;
    }

    Console.WriteLine("Post precisa de trabalho, regenerando...");
    post = await writer.RunAsync("post original:" + post.Text + "/n analise esta revisão e melhore o post original" + reviewPost.Text);

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(post);
    Console.ResetColor();
    Console.WriteLine();

}