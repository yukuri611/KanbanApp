using KanbanApp.Shared;
using Microsoft.EntityFrameworkCore;

namespace KanbanApp.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {

        }

        public DbSet<Board> Boards { get; set; }
        public DbSet<Lane> Lanes { get; set; }
        public DbSet<TaskCard> TaskCards { get; set; }
    }
}
