using CrosswordGame.Models;
using CrosswordGame.Services;
using System.Text.Json;

namespace CrosswordGame;

public partial class MainPage : ContentPage
{
	private CrosswordService _crosswordService;
	private List<CrosswordCell> _gridCells;
	
	public MainPage()
	{
		InitializeComponent();
		
		_crosswordService = new CrosswordService();
		_gridCells = new List<CrosswordCell>();
		
		// Initialize with sample puzzle data
		LoadSamplePuzzle();
	}

	private void LoadSamplePuzzle()
	{
		// Sample crossword data
		var crosswordData = new CrosswordData
		{
			Grid = new[,]
			{
				{ 'C', 'A', 'T', 'S', ' ', 'D', 'O', 'G', ' ', ' ' },
				{ 'R', ' ', ' ', ' ', ' ', 'O', ' ', ' ', ' ', ' ' },
				{ 'O', ' ', 'B', 'I', 'R', 'D', ' ', ' ', ' ', ' ' },
				{ 'S', ' ', ' ', ' ', ' ', 'G', ' ', ' ', ' ', ' ' },
				{ ' ', ' ', 'D', 'U', 'C', 'K', ' ', ' ', ' ', ' ' },
				{ 'H', 'O', 'R', 'S', 'E', ' ', ' ', ' ', ' ', ' ' },
				{ 'E', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' },
				{ 'L', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' },
				{ 'L', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' },
				{ 'O', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ' }
			},
			Width = 10,
			Height = 10,
			Clues = new List<CrosswordClue>
			{
				new CrosswordClue { Id = 1, Direction = "Across", Position = new Point(0, 0), ClueText = "Feline animals", Answer = "CATS" },
				new CrosswordClue { Id = 2, Direction = "Across", Position = new Point(5, 0), ClueText = "Man's best friend", Answer = "DOG" },
				new CrosswordClue { Id = 3, Direction = "Across", Position = new Point(2, 2), ClueText = "Animal that flies", Answer = "BIRD" },
				new CrosswordClue { Id = 4, Direction = "Across", Position = new Point(2, 4), ClueText = "Animal that quacks", Answer = "DUCK" },
				new CrosswordClue { Id = 5, Direction = "Across", Position = new Point(0, 5), ClueText = "Farm animal that neighs", Answer = "HORSE" },
				new CrosswordClue { Id = 6, Direction = "Down", Position = new Point(0, 0), ClueText = "Sea creature", Answer = "CRAB" },
				new CrosswordClue { Id = 7, Direction = "Down", Position = new Point(1, 0), ClueText = "Large marine mammal", Answer = "WHALE" },
				new CrosswordClue { Id = 8, Direction = "Down", Position = new Point(3, 0), ClueText = "Fast cat", Answer = "CHEETAH" },
				new CrosswordClue { Id = 9, Direction = "Down", Position = new Point(4, 0), ClueText = "King of jungle", Answer = "LION" },
				new CrosswordClue { Id = 10, Direction = "Down", Position = new Point(5, 1), ClueText = "Pet animal", Answer = "DOG" }
			}
		};

		DisplayCrossword(crosswordData);
	}

	private void DisplayCrossword(CrosswordData crossword)
	{
		// Clear existing grid
		CrosswordGrid.Clear();
		_gridCells.Clear();
		
		// Set up grid rows and columns
		for (int i = 0; i < crossword.Height; i++)
		{
			if (CrosswordGrid.RowDefinitions.Count > i)
				CrosswordGrid.RowDefinitions[i].Height = GridLength.Star;
			else
				CrosswordGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
		}
		
		for (int j = 0; j < crossword.Width; j++)
		{
			if (CrosswordGrid.ColumnDefinitions.Count > j)
				CrosswordGrid.ColumnDefinitions[j].Width = GridLength.Star;
			else
				CrosswordGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		}
		
		// Populate grid cells
		for (int row = 0; row < crossword.Height; row++)
		{
			for (int col = 0; col < crossword.Width; col++)
			{
				var cell = new Entry
				{
					Text = crossword.Grid[row, col] == ' ' ? "" : crossword.Grid[row, col].ToString(),
					TextColor = Colors.Black,
					HorizontalTextAlignment = TextAlignment.Center,
					VerticalTextAlignment = TextAlignment.Center,
					FontSize = 14,
					BackgroundColor = crossword.Grid[row, col] == ' ' ? Colors.Black : Colors.White,
					WidthRequest = 40,
					HeightRequest = 40,
					Margin = new Thickness(1),
					IsReadOnly = crossword.Grid[row, col] != ' '
				};
				
				// Store reference to the cell
				var crosswordCell = new CrosswordCell
				{
					Entry = cell,
					Row = row,
					Column = col,
					IsBlocked = crossword.Grid[row, col] == ' '
				};
				
				_gridCells.Add(crosswordCell);
				
				Grid.SetRow(cell, row);
				Grid.SetColumn(cell, col);
				CrosswordGrid.Add(cell);
			}
		}
		
		// Separate clues by direction
		var acrossClues = crossword.Clues.Where(c => c.Direction == "Across").ToList();
		var downClues = crossword.Clues.Where(c => c.Direction == "Down").ToList();
		
		AcrossCluesList.ItemsSource = acrossClues;
		DownCluesList.ItemsSource = downClues;
	}

	private async void OnLoadPuzzleClicked(object sender, EventArgs e)
	{
		try
		{
			// Show file picker to load JSON puzzle
			var customFileType = new FilePickerFileType(
				new Dictionary<DevicePlatform, IEnumerable<string>>
				{
					{ DevicePlatform.Android, new[] { "application/json" } },
					{ DevicePlatform.iOS, new[] { "public.json" } },
					{ DevicePlatform.WinUI, new[] { ".json" } },
					{ DevicePlatform.Tizen, new[] { "*/*" } },
					{ DevicePlatform.macOS, new[] { "json" } }
				});
			
			var result = await FilePicker.PickAsync(new PickOptions
			{
				FileTypes = customFileType,
				PickerTitle = "Please select a crossword puzzle file"
			});
			
			if (result != null)
			{
				using var stream = await result.OpenReadAsync();
				using var reader = new StreamReader(stream);
				var jsonContent = await reader.ReadToEndAsync();
				
				var crossword = JsonSerializer.Deserialize<CrosswordData>(jsonContent);
				DisplayCrossword(crossword);
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("Error", $"Failed to load puzzle: {ex.Message}", "OK");
		}
	}

	private void OnCheckAnswerClicked(object sender, EventArgs e)
	{
		var isCorrect = _crosswordService.ValidateAnswer(GetCurrentCrosswordData(), _gridCells);
		
		if (isCorrect)
		{
			DisplayAlert("Success", "All answers are correct!", "OK");
		}
		else
		{
			DisplayAlert("Check Again", "Some answers are incorrect. Keep trying!", "OK");
		}
	}

	private void OnClearClicked(object sender, EventArgs e)
	{
		_crosswordService.ClearUserInput(_gridCells);
	}
	
	private CrosswordData GetCurrentCrosswordData()
	{
		// Return the current crossword data (in a real app, this would be stored)
		// For now, returning sample data structure
		return new CrosswordData
		{
			Clues = new List<CrosswordClue>
			{
				new CrosswordClue { Id = 1, Direction = "Across", Position = new Point(0, 0), ClueText = "Feline animals", Answer = "CATS" },
				new CrosswordClue { Id = 2, Direction = "Across", Position = new Point(5, 0), ClueText = "Man's best friend", Answer = "DOG" },
				new CrosswordClue { Id = 3, Direction = "Across", Position = new Point(2, 2), ClueText = "Animal that flies", Answer = "BIRD" },
				new CrosswordClue { Id = 4, Direction = "Across", Position = new Point(2, 4), ClueText = "Animal that quacks", Answer = "DUCK" },
				new CrosswordClue { Id = 5, Direction = "Across", Position = new Point(0, 5), ClueText = "Farm animal that neighs", Answer = "HORSE" },
				new CrosswordClue { Id = 6, Direction = "Down", Position = new Point(0, 0), ClueText = "Sea creature", Answer = "CRAB" },
				new CrosswordClue { Id = 7, Direction = "Down", Position = new Point(1, 0), ClueText = "Large marine mammal", Answer = "WHALE" },
				new CrosswordClue { Id = 8, Direction = "Down", Position = new Point(3, 0), ClueText = "Fast cat", Answer = "CHEETAH" },
				new CrosswordClue { Id = 9, Direction = "Down", Position = new Point(4, 0), ClueText = "King of jungle", Answer = "LION" },
				new CrosswordClue { Id = 10, Direction = "Down", Position = new Point(5, 1), ClueText = "Pet animal", Answer = "DOG" }
			}
		};
	}
}