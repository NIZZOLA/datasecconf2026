using System.Text.Json;
using Azure.AI.OpenAI;
using Azure.Identity;
using Demo.Two;
using dotenv.net;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

DotEnv.Load();

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT") ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT não está configurado.");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? "gpt-5.4-mini";

AIAgent agent = new AzureOpenAIClient(
        new Uri(endpoint),
        new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(instructions: "Você é um especialista em escrever posts para o LinkedIn que cria um post baseado em um link.", name: "escritor",
        tools: new List<AITool>
        {
            new WebBrowsingTool(new WebBrowsingToolOptions() { AllowPublicNetworks = true})
        });
    
var session = await agent.CreateSessionAsync();

//TODO Criar uma página web de exemplo no github para acessar. 
Console.WriteLine(await agent.RunAsync("Preciso escrever um post sobre minimal api .net usando este link como amostra https://www.treinaweb.com.br/blog/asp-net-conhecendo-as-minimal-api", session));