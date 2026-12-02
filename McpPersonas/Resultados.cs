namespace McpPersonas;

public record EstadoNodo(string Nodo, bool Disponible, int Registros, string Mensaje);

public record Estadisticas(string Nodo, int Total, double EdadPromedio, int EdadMinima, int EdadMaxima, string? PersonaMayor, string? PersonaMenor);

public record ComparacionNodos(int TotalWindows, int TotalLinux, bool SonIguales, List<Persona> SoloEnWindows, List<Persona> SoloEnLinux);