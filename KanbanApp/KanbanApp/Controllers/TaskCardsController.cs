using KanbanApp.Data;
using KanbanApp.Shared;
using Microsoft.AspNetCore.Mvc;

namespace KanbanApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskCardsController:ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TaskCardsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<TaskCard>> CreateTaskCard(TaskCard newTaskCard)
        {
            if (newTaskCard == null)
            {
                return BadRequest();
            }

            _context.TaskCards.Add(newTaskCard);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTaskCard), new { id = newTaskCard.Id }, newTaskCard);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskCard>> GetTaskCard(int id)
        {
            var card = await _context.TaskCards.FindAsync(id);
            if (card == null) return NotFound();
            return Ok(card);
        }
    }
}
