using System.Net;
using System.ComponentModel;
using System.Net.Http.Json;
using ModelContextProtocol;
using ModelContextProtocol.Server;


namespace McpPersonas;

[McpServerToolType]
public class HerramientasPersonas
{
    private readonly HttpClient _http;

    public HerramientasPersonas(HttpClient http)
    {
        _http = http;
    }

    [McpServerTool(Name = "listar_personas")]
    [Description("Devuelve todas las personas registradas en un nodo, ordenadas por Id.")]
    public async Task<List<Persona>> ListarPersonas(
        [Description("Nodo a consultar: 'windows' o 'linux'.")] string nodo)
    {
        return await ObtenerPersonasAsync(nodo);
    }




    [McpServerTool(Name = "estado_nodos")]
    [Description("Indica si los nodos 'windows' y 'linux' están disponibles y cuántos registros tiene cada uno.")]
    public async Task<List<EstadoNodo>> EstadoNodos()
    {
        List<EstadoNodo> estados = new List<EstadoNodo>();

        foreach (string nodo in new[] { "windows", "linux" })
        {
            try
            {
                List<Persona> personas = await ObtenerPersonasAsync(nodo);
                estados.Add(new EstadoNodo(nodo, true, personas.Count, "Disponible"));
            }
            catch (McpException ex)
            {
                estados.Add(new EstadoNodo(nodo, false, 0, ex.Message));
            }
        }
        return estados;
    }




    [McpServerTool(Name = "comparar_nodos")]
    [Description("Compara las bases de los nodos 'windows' y 'linux' y muestra qué personas están solo en uno de ellos. Compara por nombre y edad, no por Id.")]
    public async Task<ComparacionNodos> CompararNodos()
    {
        List<Persona> windows = await ObtenerPersonasAsync("windows");
        List<Persona> linux = await ObtenerPersonasAsync("linux");

        List<Persona> soloEnWindows = windows.Where(w => !linux.Any(l => MismaPersona(w, l))).ToList();
        List<Persona> soloEnLinux = linux.Where(l => !windows.Any(w => MismaPersona(w, l))).ToList();

        bool sonIguales = soloEnWindows.Count == 0 && soloEnLinux.Count == 0;

        return new ComparacionNodos(windows.Count, linux.Count, sonIguales, soloEnWindows, soloEnLinux);
    }




    [McpServerTool(Name = "agregar_persona")]
    [Description("Agrega una nueva persona a un nodo. Devuelve la persona creada con su Id.")]
    public async Task<Persona> AgregarPersona(
    [Description("Nodo donde se agrega: 'windows' o 'linux'.")] string nodo,
    [Description("Nombre de la persona (máximo 100 caracteres).")] string nombre,
    [Description("Edad de la persona, entre 1 y 120.")] int edad)
    {
        ValidarDatos(nombre, edad);

        string url = Nodos.ObtenerUrl(nodo);
        Persona nueva = new Persona { Name = nombre.Trim(), Age = edad };

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await _http.PostAsJsonAsync(url, nueva);
        }
        catch (HttpRequestException ex)
        {
            throw new McpException($"No se pudo conectar con el nodo '{nodo}' ({url}): {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            throw new McpException($"El nodo '{nodo}' ({url}) no respondió en 10 segundos.");
        }

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new McpException($"El nodo '{nodo}' rechazó la creación (código {(int)respuesta.StatusCode}).");
        }

        Persona? creada = await respuesta.Content.ReadFromJsonAsync<Persona>();
        return creada ?? nueva;
    }



    [McpServerTool(Name = "actualizar_persona")]
    [Description("Cambia el nombre y la edad de una persona existente en un nodo, identificada por su Id. Si no conoces el Id, usa antes buscar_personas.")]
    public async Task<Persona> ActualizarPersona(
        [Description("Nodo donde está la persona: 'windows' o 'linux'.")] string nodo,
        [Description("Id de la persona a actualizar.")] int id,
        [Description("Nuevo nombre (máximo 100 caracteres).")] string nombre,
        [Description("Nueva edad, entre 1 y 120.")] int edad)
    {
        ValidarDatos(nombre, edad);

        string url = Nodos.ObtenerUrl(nodo) + "/" + id;
        Persona actualizada = new Persona { Id = id, Name = nombre.Trim(), Age = edad };

        HttpResponseMessage respuesta;
        try
        {
            respuesta = await _http.PutAsJsonAsync(url, actualizada);
        }
        catch (HttpRequestException ex)
        {
            throw new McpException($"No se pudo conectar con el nodo '{nodo}' ({url}): {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            throw new McpException($"El nodo '{nodo}' ({url}) no respondió en 10 segundos.");
        }

        if (respuesta.StatusCode == HttpStatusCode.NotFound)
        {
            throw new McpException($"No existe ninguna persona con Id {id} en el nodo '{nodo}'.");
        }

        if (!respuesta.IsSuccessStatusCode)
        {
            throw new McpException($"El nodo '{nodo}' rechazó la actualización (código {(int)respuesta.StatusCode}).");
        }

        return actualizada;
    }



    private static bool MismaPersona(Persona a, Persona b)
    {
        return a.Name.Equals(b.Name, StringComparison.OrdinalIgnoreCase) && a.Age == b.Age;
    }


    [McpServerTool(Name = "buscar_personas")]
    [Description("Busca personas en un nodo por parte del nombre y/o por rango de edad. Los filtros son opcionales y se combinan.")]
    public async Task<List<Persona>> BuscarPersonas(
        [Description("Nodo a consultar: 'windows' o 'linux'.")] string nodo,
        [Description("Texto que debe contener el nombre (no distingue mayúsculas).")] string? texto = null,
        [Description("Edad mínima, inclusive.")] int? edadMinima = null,
        [Description("Edad máxima, inclusive.")] int? edadMaxima = null)
    {
        List<Persona> personas = await ObtenerPersonasAsync(nodo);

        IEnumerable<Persona> resultado = personas;

        if (!string.IsNullOrWhiteSpace(texto))
        {
            resultado = resultado.Where(p => p.Name.Contains(texto, StringComparison.OrdinalIgnoreCase));
        }

        if (edadMinima.HasValue)
        {
            resultado = resultado.Where(p => p.Age >= edadMinima.Value);
        }

        if (edadMaxima.HasValue)
        {
            resultado = resultado.Where(p => p.Age <= edadMaxima.Value);
        }

        return resultado.ToList();
    }




    private static void ValidarDatos(string nombre, int edad)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new McpException("El nombre no puede estar vacío.");
        }

        if (nombre.Trim().Length > 100)
        {
            throw new McpException("El nombre no puede tener más de 100 caracteres.");
        }

        if (edad < 1 || edad > 120)
        {
            throw new McpException("La edad debe estar entre 1 y 120.");
        }
    }



    [McpServerTool(Name = "estadisticas")]
    [Description("Calcula estadísticas de las personas de un nodo: total, edad promedio, mínima, máxima, y quién es el mayor y el menor.")]
    public async Task<Estadisticas> CalcularEstadisticas(
       [Description("Nodo a consultar: 'windows' o 'linux'.")] string nodo)
    {
        List<Persona> personas = await ObtenerPersonasAsync(nodo);

        if (personas.Count == 0)
        {
            return new Estadisticas(nodo, 0, 0, 0, 0, null, null);
        }

        return new Estadisticas(
            nodo,
            personas.Count,
            Math.Round(personas.Average(p => p.Age), 1),
            personas.Min(p => p.Age),
            personas.Max(p => p.Age),
            personas.OrderByDescending(p => p.Age).First().Name,
            personas.OrderBy(p => p.Age).First().Name);
    }




    private async Task<List<Persona>> ObtenerPersonasAsync(string nodo)
    {
        string url = Nodos.ObtenerUrl(nodo);

        try
        {
            List<Persona>? personas = await _http.GetFromJsonAsync<List<Persona>>(url);
            return personas ?? new List<Persona>();
        }
        catch (HttpRequestException ex)
        {
            throw new McpException($"No se pudo conectar con el nodo '{nodo}' ({url}): {ex.Message}");
        }
        catch (TaskCanceledException)
        {
            throw new McpException($"El nodo '{nodo}' ({url}) no respondió en 10 segundos.");
        }
    }
}