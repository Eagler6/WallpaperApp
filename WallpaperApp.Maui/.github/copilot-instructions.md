# Copilot Instructions

## Project Guidelines
- Project: .NET MAUI wallpaper app targeting Windows and Android using Unsplash API; project uses .NET 10 and C# 14; DI configured in MauiProgram with UnsplashRepository and HTTP client.
- Avoid adding XAML references to non-existent converters or undefined XML namespaces when modifying XAML files; prefer minimal, self-contained XAML changes.
- When XAML `InitializeComponent` or parsing issues occur, check for stray characters/BOM before the XML declaration, ensure the XAML file Build Action is set to MauiXaml, confirm the code-behind has a parameterless constructor calling `InitializeComponent`, and verify the generated `.g.cs` file exists in `obj`.