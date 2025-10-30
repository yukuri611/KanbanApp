namespace KanbanApp.Shared
{
    public class Board
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        // このボードが持つレーンのリスト
        public virtual List<Lane> Lanes { get; set; } = new List<Lane>();
    }
}
