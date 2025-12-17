# Crossword Game

A .NET MAUI mobile application for playing crossword puzzles. The app allows users to load crossword puzzles from JSON files, solve them, and check their answers.

## Features

- Crossword grid display with blocked cells
- Across and Down clues display
- File loading functionality for JSON puzzle files
- Answer validation
- Clear functionality to reset user input

## Project Structure

```
CrosswordGame/
├── Models/
│   ├── CrosswordData.cs    # Data models for crossword puzzles
│   └── Point.cs            # Point structure
├── Services/
│   └── CrosswordService.cs # Crossword puzzle service
├── Views/
│   └── MainPage.xaml       # Main crossword game interface
├── Resources/
│   ├── AppIcon/            # App icons
│   ├── Splash/             # Splash screen
│   ├── Images/             # Image assets
│   ├── Fonts/              # Font files
│   ├── Raw/                # Raw assets (JSON puzzle files)
│   └── Styles/             # UI styles
├── Platforms/              # Platform-specific code
├── App.xaml                # Main application definition
├── AppShell.xaml           # Shell navigation
└── MauiProgram.cs          # MAUI program entry point
```

## JSON Puzzle Format

Crossword puzzles are loaded from JSON files with the following structure:

```json
{
  "Width": 5,
  "Height": 5,
  "Grid": [
    ["C", "A", "T", "", ""],
    ["A", "", "", "", ""],
    ["T", "", "", "", ""],
    ["", "", "", "", ""],
    ["", "", "", "", ""]
  ],
  "Clues": [
    {
      "Id": 1,
      "Direction": "Across",
      "Position": { "X": 0, "Y": 0 },
      "ClueText": "Feline animal",
      "Answer": "CAT"
    },
    {
      "Id": 2,
      "Direction": "Down",
      "Position": { "X": 0, "Y": 0 },
      "ClueText": "Large feline",
      "Answer": "CAT"
    }
  ]
}
```

## How to Run

1. Make sure you have .NET 8.0 SDK installed
2. Install the MAUI workload: `dotnet workload install maui`
3. Build the project: `dotnet build`
4. Run the project for your target platform:
   - Android: `dotnet run --project CrosswordGame -- -t:Run Android`
   - iOS: `dotnet run --project CrosswordGame -- -t:Run iOS`
   - Windows: `dotnet run --project CrosswordGame -- -t:Run Windows`

## Sample Puzzle

A sample puzzle file is included at `Resources/Raw/sample_puzzle.json` to demonstrate the functionality.

## Implementation Details

The crossword game features:
- Dynamic grid generation based on puzzle data
- Cell-based input for crossword letters
- Separate display for Across and Down clues
- File loading functionality using MAUI's FilePicker
- Answer validation logic
- Clean UI with MAUI styling