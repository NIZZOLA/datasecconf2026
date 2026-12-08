# MVP Conf Sorocaba 2026

Material da palestra **"Criando aplicações profissionais com .NET + Agent Framework + Microsoft Foundry"**, apresentada no **MVPConf Regional Sorocaba – Edição 2026**.

## A palestra

| | |
|---|---|
| **Título** | Criando aplicações profissionais com .NET + Agent Framework + Microsoft Foundry |
| **Data** | 12/06/2026 |
| **Horário** | 09h00 – 09h40 |
| **Palestrante** | Marcio Rogério Nizzola |
| **Modalidade** | Presencial |
| **Local** | UNISO – Câmpus Cidade Universitária Prof. Aldo Vannucchi, Sorocaba-SP |
| **Sala** | BLF-211 (Bloco F, sala 211, 2º piso) |

**Resumo:** como criar soluções agênticas em .NET com Microsoft AI Foundry e Agent Framework, incluindo multiagentes, memória e RAG.

## Links

- Evento: [MVPConf Regional Sorocaba – Junho](https://portal.mvpconf.com.br/regional/sorocaba/junho)
- Página da palestra: [Criando aplicações profissionais com .NET + Agent Framework + Microsoft Foundry](https://portal.mvpconf.com.br/regional/sorocaba/junho/talks/4ded2f11-4b30-41ef-9193-18ee5ed94dd1)
- Apresentação (PPTX): [MVP CONF REGIONAL SOROCABA-MRNIZZOLA.pptx](docs/MVP%20CONF%20REGIONAL%20SOROCABA-MRNIZZOLA.pptx)

## Conteúdo do repositório

| Pasta | Descrição |
|---|---|
| [`docs/`](docs) | Slides da apresentação (PPTX) |
| [`src/MAF_Multiagent/`](src/MAF_Multiagent) | Demos 1 a 5 com Microsoft Agent Framework (`Demo.One` … `Demo.Five`), cada uma com seu próprio README |
| [`src/Multiagent/FoundryAgent/`](src/Multiagent/FoundryAgent) | Exemplo de multiagentes com Foundry |
| [`src/NizzolaMAFSamples/`](src/NizzolaMAFSamples) | Exemplos adicionais de Agent Framework (function tools) |
| [`src/mvp-conf-sorocaba-2026.sln`](src/mvp-conf-sorocaba-2026.sln) | Solution .NET |

## Como executar

Abra a solution `src/mvp-conf-sorocaba-2026.sln` e configure as credenciais/endpoints do modelo (por exemplo em `appsettings.json` ou nos READMEs de cada demo) antes de executar o projeto desejado.
