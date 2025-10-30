namespace KanbanApp.Shared
{
    public class Lane
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        // どのBoardに属しているかを示すための外部キー
        public int BoardId { get; set; }

        // このレーンが持つタスクカードのリスト
        // (Client側での表示処理に便利です)
        public virtual List<TaskCard> Cards { get; set; } = new List<TaskCard>();
    }
}
