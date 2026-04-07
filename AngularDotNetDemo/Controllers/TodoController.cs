using AngularDotNetDemo.Data;
using AngularDotNetDemo.DTO;
using AngularDotNetDemo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AngularDotNetDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TodoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("all")]
        public async Task<IActionResult> All()
        {
            return Ok(await _context.Todos.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo == null)
            {
                return NotFound($"Todo with ID {id} not found");
            }
            return Ok(todo);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTodo([FromBody] TodoItemDTO todo)
        {
            var todoItem = new TodoItemModel{
                Title = todo.Title,
                IsCompleted = false
            };
            _context.Todos.Add(todoItem);
            await _context.SaveChangesAsync();
            return Ok(todoItem);
        }
    }
}
