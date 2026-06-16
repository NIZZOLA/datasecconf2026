using Microsoft.Extensions.Configuration;
using NizzolaMAFSamples;

var builder = new ConfigurationBuilder();
builder.SetBasePath(Directory.GetCurrentDirectory())
       .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

IConfiguration config = builder.Build();

var service = new MAFService(config);

// amostra 01
await service.SingleChat("Conte uma piada sobre carro da Peugeot");

Console.ReadKey();
// amostra 02
await service.WithStream("Conte uma piada de fusca");

Console.ReadKey();
// amostra 03
await service.WithFunctionTools("Qual a temperatura hoje em Itu/SP ?");

// amostra 04
await service.MCPRunAsync("Resuma quais são as principais funcionalidades do Microsoft Agent Framework para conversação");

Console.ReadKey();