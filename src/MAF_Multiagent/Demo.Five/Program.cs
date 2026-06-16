using Azure.AI.OpenAI;
using Azure.Identity;
using Demo.Five;
using dotenv.net;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using OpenAI.Chat;

DotEnv.Load();

var endpoint = Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")
    ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT não está configurado.");
var deploymentName = Environment.GetEnvironmentVariable("AZURE_OPENAI_DEPLOYMENT_NAME") ?? "gpt-4o-mini";

// ── Agentes ─────────────────────────────────────────────────────────────────
AIAgent writerAgent = new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(
        instructions: "Você é um especialista em posts do LinkedIn. Escreva posts em markdown. " +
                      "Ao melhorar, aplique o feedback diretamente — sem meta-comentários ou sugestões.",
        name: "escritor");

AIAgent reviewerAgent = new AzureOpenAIClient(new Uri(endpoint), new DefaultAzureCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(
        instructions: """
            Você é um revisor de posts do LinkedIn.
            Sempre responda APENAS com um objeto JSON válido — sem outro texto.
            Schema: { "classification": "Bom" | "Excelente" | "PrecisaTrabalho", "feedback": "<feedback conciso>" }
            """,
        name: "revisor");

// ── Executores ──────────────────────────────────────────────────────────────
var writerExecutor   = new WriterExecutor(writerAgent);
var reviewerExecutor = new ReviewerExecutor(reviewerAgent);

// ── Gráfico de fluxo ────────────────────────────────────────────────────────
//
//   ┌──────────┐   AgentResponse   ┌──────────┐
//   │ escritor │ ────────────────► │ revisor  │
//   │          │                   │          │
//   │          │ ◄──────────────── │          │  (apenas quando PrecisaTrabalho)
//   └──────────┘   ReviewResult    └──────────┘
//
var workflow = new WorkflowBuilder(writerExecutor)
    .AddEdge(writerExecutor, reviewerExecutor)
    .AddEdge<ReviewResult>(
        reviewerExecutor,
        writerExecutor,
        result => result?.Classification == ReviewClassification.NeedsWork,
        label: "needs-work")
    .WithOutputFrom(writerExecutor, reviewerExecutor)
    .Build();

// ── Executar ────────────────────────────────────────────────────────────────────
Console.WriteLine("🚀 Post do LinkedIn — Fluxo Escritor / Revisor");
Console.WriteLine(new string('─', 60));

await using var run = await InProcessExecution.RunStreamingAsync(
    workflow,
    "Escreva um post do LinkedIn propositalmente ruim sobre Minimal API em .NET. " +
    "Apenas retorne o post em markdown.");

await foreach (var evt in run.WatchStreamAsync())
{
    switch (evt)
    {
        case WorkflowOutputEvent { Data: AgentResponse post }:
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[escritor]");
            Console.ResetColor();
            Console.WriteLine(post.Text);
            Console.WriteLine();
            break;

        case WorkflowOutputEvent { Data: ReviewResult review }:
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"[revisor]  classificação: {review.Classification}");
            Console.ResetColor();

            if (review.Classification == ReviewClassification.NeedsWork)
            {
                Console.WriteLine($"\n           feedback: {review.Feedback}");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("↻  Enviando de volta para o escritor...");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("  ✅  Post aprovado!");
                Console.ResetColor();
            }

            Console.WriteLine();
            break;
    }
}

