using Microsoft.AspNetCore.Mvc;
using AngularDotNetDemo.Services;
using AngularDotNetDemo.Data;
using AngularDotNetDemo.Models;
using System.Text.Json;

namespace AngularDotNetDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentController : ControllerBase
    {
        private readonly AiAgentService _ai;
        private readonly AppDbContext _context;

        public AgentController(AiAgentService ai, AppDbContext context)
        {
            _ai = ai;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> RunAgent([FromBody] string input)
        {
            var aiResponse = await _ai.ProcessAsync(input);

            var doc = JsonDocument.Parse(aiResponse);
            var action = doc.RootElement.GetProperty("action").GetString();

            switch (action)
            {
                case "create":
                    var title = doc.RootElement.GetProperty("title").GetString();

                    var todo = new TodoItemModel
                    {
                        Title = title,
                        IsCompleted = false
                    };

                    _context.Todos.Add(todo);
                    await _context.SaveChangesAsync();

                    return Ok(todo);

                case "list":
                    return Ok(_context.Todos.ToList());

                case "get":
                    var id = doc.RootElement.GetProperty("id").GetInt32();
                    var item = await _context.Todos.FindAsync(id);

                    if (item == null)
                        return NotFound();

                    return Ok(item);

                default:
                    return BadRequest("Unknown action");
            }
        }
    }
}