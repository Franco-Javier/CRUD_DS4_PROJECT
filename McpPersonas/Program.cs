using Microsoft.Extensions.DependencyInjection; // importacion de la libreria para inyeccion de dependencias
using Microsoft.Extensions.Hosting; //importacion de la libreria para crear el host
using Microsoft.Extensions.Logging; // importacion de la libreria para el logueo

var builder = Host.CreateApplicationBuilder(args); //creacion del constructor del host. 

builder.Logging.AddConsole(opciones => //configuracion del logueo en consola
{
    opciones.LogToStandardErrorThreshold = LogLevel.Trace; 

});

builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(10) });

builder.Services 
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync(); //construccion del host y ejecucion asincrona del mismo

