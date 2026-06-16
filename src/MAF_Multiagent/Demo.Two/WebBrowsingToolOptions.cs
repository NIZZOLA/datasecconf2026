namespace Demo.Two;

/// <summary>
/// Opções que controlam quais URLs o <see cref="WebBrowsingTool"/> é permitido acessar.
/// </summary>
/// <remarks>
/// <para>
/// Por padrão, <b>nenhum host está acessível</b>. Você deve optar explicitamente por um ou mais
/// dos modos de acesso abaixo. A ordem de validação é:
/// </para>
/// <list type="number">
/// <item><description>Se o host corresponder a uma entrada em <see cref="AllowedHosts"/>, a solicitação é permitida.</description></item>
/// <item><description>Se o IP resolvido é um endereço público e <see cref="AllowPublicNetworks"/> é <see langword="true"/>, a solicitação é permitida.</description></item>
/// <item><description>Se o IP resolvido é um endereço privado/loopback/link-local e <see cref="AllowPrivateNetworks"/> é <see langword="true"/>, a solicitação é permitida.</description></item>
/// <item><description>Se <see cref="AllowAllHosts"/> é <see langword="true"/>, a solicitação é permitida.</description></item>
/// <item><description>Caso contrário, a solicitação é bloqueada.</description></item>
/// </list>
/// </remarks>
internal sealed class WebBrowsingToolOptions
{
    /// <summary>
    /// Obtém ou define uma lista de padrões de host que sempre são permitidos, independentemente de outras configurações.
    /// Padrões suportam correspondência de prefixo com wildcard (por exemplo, <c>"*.example.com"</c> corresponde a <c>"docs.example.com"</c>).
    /// Nomes de host exatos (por exemplo, <c>"docs.microsoft.com"</c>) também são suportados.
    /// </summary>
    /// <remarks>Isso tem a prioridade mais alta — se um host corresponder, é permitido imediatamente.</remarks>
    public IReadOnlyList<string>? AllowedHosts { get; set; }

    /// <summary>
    /// Obtém ou define um valor indicando se hosts da internet pública (IPs não-privados, não-loopback, não-link-local) são permitidos.
    /// O padrão é <see langword="false"/>.
    /// </summary>
    public bool AllowPublicNetworks { get; set; }

    /// <summary>
    /// Obtém ou define um valor indicando se hosts de rede privada são permitidos.
    /// Isso inclui endereços RFC 1918 (10.x.x.x, 172.16-31.x.x, 192.168.x.x),
    /// loopback (127.x.x.x, ::1), link-local (169.254.x.x, fe80::),
    /// e pontos finais de metadados de nuvem (169.254.169.254).
    /// O padrão é <see langword="false"/>.
    /// </summary>
    /// <remarks>
    /// <b>Aviso:</b> Ativar isso permite que o agente faça solicitações para serviços internos,
    /// localhost e pontos finais de metadados de nuvem. Ative apenas se você entender os riscos de SSRF.
    /// </remarks>
    public bool AllowPrivateNetworks { get; set; }

    /// <summary>
    /// Obtém ou define um valor indicando se todos os hosts são permitidos sem nenhuma restrição.
    /// O padrão é <see langword="false"/>.
    /// </summary>
    /// <remarks>
    /// <b>⚠️ UNSAFE:</b> Enabling this disables all network boundary checks and allows the agent
    /// to access any URL, including internal services, cloud metadata endpoints, and localhost.
    /// Only use this for trusted, isolated environments where SSRF is not a concern.
    /// </remarks>
    public bool AllowAllHosts { get; set; }
}