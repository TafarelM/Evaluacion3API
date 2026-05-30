using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TareasAPI.DTOs;

namespace TareasAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TareasExternasController : ControllerBase
{
    private readonly HttpClient _httpClient;

    public TareasExternasController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoExternoDto>>> GetTareasExternas()
    {
        try
        {
            var response = await _httpClient.GetAsync(
                "https://jsonplaceholder.typicode.com/todos");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            var todos = JsonSerializer.Deserialize<List<JsonPlaceholderTodo>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            var resultado = todos!.Select(t => new TodoExternoDto
            {
                ExternalId = t.Id,
                Titulo = t.Title,
                Completado = t.Completed
            });

            return Ok(resultado);
        }
        catch
        {
            return StatusCode(
                503,
                "La API externa no está disponible.");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoExternoDto>> GetTareaExterna(int id)
    {
        try
        {
            var response = await _httpClient.GetAsync(
                $"https://jsonplaceholder.typicode.com/todos/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound($"No existe una tarea externa con ID {id}");
            }

            var json = await response.Content.ReadAsStringAsync();

            var todo = JsonSerializer.Deserialize<JsonPlaceholderTodo>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (todo == null)
            {
                return NotFound();
            }

            return Ok(new TodoExternoDto
            {
                ExternalId = todo.Id,
                Titulo = todo.Title,
                Completado = todo.Completed
            });
        }
        catch
        {
            return StatusCode(
                503,
                "La API externa no está disponible.");
        }
    }

    private class JsonPlaceholderTodo
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public bool Completed { get; set; }
    }
}