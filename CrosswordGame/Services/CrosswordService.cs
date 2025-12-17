using CrosswordGame.Models;
using System.Text.Json;

namespace CrosswordGame.Services
{
    public class CrosswordService
    {
        public async Task<CrosswordData> LoadFromJsonFile(string filePath)
        {
            try
            {
                var jsonString = await File.ReadAllTextAsync(filePath);
                var crosswordData = JsonSerializer.Deserialize<CrosswordData>(jsonString);
                return crosswordData;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading crossword from file {filePath}: {ex.Message}");
            }
        }

        public async Task<CrosswordData> LoadFromStream(Stream stream)
        {
            try
            {
                using var reader = new StreamReader(stream);
                var jsonString = await reader.ReadToEndAsync();
                var crosswordData = JsonSerializer.Deserialize<CrosswordData>(jsonString);
                return crosswordData;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error loading crossword from stream: {ex.Message}");
            }
        }

        public bool ValidateAnswer(CrosswordData crossword, List<CrosswordCell> gridCells)
        {
            var allCorrect = true;
            
            foreach (var clue in crossword.Clues)
            {
                var isCorrect = ValidateClueAnswer(clue, gridCells);
                if (!isCorrect)
                {
                    allCorrect = false;
                }
            }
            
            return allCorrect;
        }

        private bool ValidateClueAnswer(CrosswordClue clue, List<CrosswordCell> gridCells)
        {
            var row = (int)clue.Position.Y;
            var col = (int)clue.Position.X;
            var answer = clue.Answer.ToUpper();
            
            for (int i = 0; i < answer.Length; i++)
            {
                CrosswordCell cell = null;
                
                if (clue.Direction == "Across")
                {
                    cell = gridCells.FirstOrDefault(c => c.Row == row && c.Column == col + i);
                }
                else if (clue.Direction == "Down")
                {
                    cell = gridCells.FirstOrDefault(c => c.Row == row + i && c.Column == col);
                }
                
                if (cell != null && !cell.IsBlocked)
                {
                    if (string.IsNullOrEmpty(cell.Entry.Text) || 
                        char.ToUpper(cell.Entry.Text[0]) != answer[i])
                    {
                        return false;
                    }
                }
            }
            
            return true;
        }

        public void ClearUserInput(List<CrosswordCell> gridCells)
        {
            foreach (var cell in gridCells)
            {
                if (!cell.IsBlocked)
                {
                    cell.Entry.Text = "";
                }
            }
        }
    }
}