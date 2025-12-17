namespace CrosswordGame.Models
{
    public class CrosswordData
    {
        public char[,] Grid { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public List<CrosswordClue> Clues { get; set; } = new List<CrosswordClue>();
    }

    public class CrosswordClue
    {
        public int Id { get; set; }
        public string Direction { get; set; } // "Across" or "Down"
        public Point Position { get; set; } // Starting position (row, column)
        public string ClueText { get; set; }
        public string Answer { get; set; }
    }

    public class CrosswordCell
    {
        public Entry Entry { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public bool IsBlocked { get; set; } // True if it's a black/obstacle cell
    }
}