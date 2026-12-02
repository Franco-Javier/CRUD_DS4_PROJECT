using ModelContextProtocol;

namespace McpPersonas;

public static class Nodos
{
    public static string ObtenerUrl(string nodo)
    {
        string variable = nodo.Trim().ToLower() switch
        {
            "windows" => "NODO_WINDOWS",
            "linux" => "NODO_LINUX",
            _ => throw new McpException($"Nodo '{nodo}' no válido. Usa 'windows' o 'linux'.")
        };

        string? url = Environment.GetEnvironmentVariable(variable);

        if (string.IsNullOrWhiteSpace(url))
        {
            throw new McpException($"El nodo '{nodo}' no está configurado: falta la variable {variable}.");
        }

        return url.TrimEnd('/') + "/api/people";
    }
}