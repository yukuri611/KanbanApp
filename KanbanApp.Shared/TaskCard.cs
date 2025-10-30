namespace KanbanApp.Shared
{
    public class TaskCard
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // どのLaneに属しているかを示すための外部キー
        public int LaneId { get; set; }
    }
}
