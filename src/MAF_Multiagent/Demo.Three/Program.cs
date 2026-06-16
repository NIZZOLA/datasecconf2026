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
    .AsAIAgent(instructions: "Você é um especialista em escrever posts para o LinkedIn", name: "escritor");
    
var session = await writer.CreateSessionAsync();

var post = await writer.RunAsync("Preciso escrever um post sobre minimal api .net apenas retorne o post em markdown não adicione sugestões", session);

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine(post);
Console.ResetColor();
Console.WriteLine();

AIAgent reviewer = new AzureOpenAIClient(
        new Uri(endpoint),
        new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(instructions: "Você é um especialista em revisar posts do LinkedIn e sugerir mudanças, não adicione sugestões após a revisão", name: "revisor");

var reviewSession = await reviewer.CreateSessionAsync();

var reviewPost = await reviewer.RunAsync(post.Text, reviewSession);

Console.WriteLine(reviewPost);