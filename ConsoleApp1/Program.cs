using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

HttpClient client = new HttpClient();

List<Personaje> personajesGuardados = new();

async Task<Personaje?> GetCharacterAsync(string name)
{
    try
    {
        var url = $"https://rickandmortyapi.com/api/character/?name={(name.ToLower())}";
        var response = await client.GetAsync(url);
        
        if (!response.IsSuccessStatusCode) return null;

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        
        if (!doc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0) return null;

        var resultado = results[0];
        
        return new Personaje
        {
            Nombre = resultado.GetProperty("name").GetString() ?? "",
            Estado = resultado.GetProperty("status").GetString() ?? "",
            Especie = resultado.GetProperty("species").GetString() ?? "",
            Genero = resultado.GetProperty("gender").GetString() ?? ""
        };
    }
    catch
    {
        return null;
    }
}



while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Buscar personaje por nombre");
    Console.WriteLine("2. Listar personajes guardados");
    Console.WriteLine("3. Salir");

    Console.Write("Elige una opción: ");
    var respuesta = Console.ReadLine()?.Trim();

    switch (respuesta)
    {
        case "1":
            Console.Write("Nombre: ");
            var nombre = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrEmpty(nombre)) { Console.WriteLine("Nombre vacío."); continue; }

            var personaje = await GetCharacterAsync(nombre);
            if (personaje == null)
            {
                Console.WriteLine("El personaje no existe.");
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine($"Nombre: {personaje.Nombre}");
                Console.WriteLine($"Estado: {personaje.Estado}");
                Console.WriteLine($"Especie: {personaje.Especie}");
                Console.WriteLine($"Género: {personaje.Genero}");
                Console.WriteLine();

                Console.Write("¿Quieres guardarlo en tu lista? (s/n): ");

                if (Console.ReadLine()?.Trim().ToLower() == "s")
                {
                    personajesGuardados.Add(personaje);
                    Console.WriteLine("Personaje guardado.");
                }
            }
            break;
        case "2":
            if (personajesGuardados.Count == 0)
            {
                Console.WriteLine("No tienes personajes guardados todavía.");
            }
            else
            {
                Console.WriteLine("=== MIS PERSONAJES ===");
                for (int i = 0; i < personajesGuardados.Count; i++)
                {
                    var personajes = personajesGuardados[i];
                    Console.WriteLine($"{i + 1}. {personajes.Nombre} ({personajes.Especie} - {personajes.Estado})");
                }
            }
            break;
        case "3":
            Console.WriteLine("Adiós.");
            break;
        default:
            Console.WriteLine("Opción no válida.");
            continue;
    }

}


class Personaje
{
    public string Nombre { get; set; } = "";
    public string Estado { get; set; } = "";
    public string Especie { get; set; } = "";
    public string Genero { get; set; } = "";
}
