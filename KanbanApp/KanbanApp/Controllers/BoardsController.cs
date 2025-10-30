using KanbanApp.Data;
using KanbanApp.Shared;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KanbanApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BoardsController: ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BoardsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Board>> GetBoard(int id)
        {
            var board = await _context.Boards
                .Include(b => b.Lanes)
                    .ThenInclude(l => l.Cards)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (board == null)
            {
                return NotFound();
            }

            // 読み込んだ *後* に C# でソートする
            if (board.Lanes != null)
            {
                board.Lanes = board.Lanes.OrderBy(l => l.Id).ToList();
                foreach (var lane in board.Lanes)
                {
                    if (lane.Cards != null)
                    {
                        lane.Cards = lane.Cards.OrderBy(c => c.Id).ToList();
                    }
                }
            }

            return Ok(board);
        }
    }
}
