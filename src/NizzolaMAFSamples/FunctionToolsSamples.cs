using System.ComponentModel;

namespace ConsoleAgentFramework;

public static class FunctionToolsSamples
{
    [Description("Obter o clima para um local fornecido.")]
    public static string GetWeather([Description("O local para obter o clima.")] string location)
        => $"O clima em {location} está nublado com uma máxima de 15°C.";
}
