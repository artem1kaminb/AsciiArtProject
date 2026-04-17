# AsciiArtProject

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D7?style=for-the-badge&logo=windows&logoColor=white)

A .NET Windows Forms application that converts image files into ASCII art.

## Features

- **Image Conversion:** Calculates relative pixel luminance `(0.299*R + 0.587*G + 0.114*B)` to map colors to an ASCII character palette.
- **UI:** A Windows Forms interface (`ImagePreviewForm`) for image selection and preview.
- **Outputs:** Supports outputting the generated ASCII text to the System Console and saving it locally as a `.txt` file.
- **Logging:** Uses **Serilog** for structured logging (writing to both Console and rolling daily text files in the `/logs` directory).
- **Automated Testing:** Includes End-to-End (E2E) UI tests using the **FlaUI** framework to automate and verify the user workflow.
- **Performance:** Uses value types (`struct`) for pixel data management to reduce memory allocation during image processing.

## Project Structure

The project uses interface-based design to separate core logic from I/O operations:
- `IAsciiConverter` - Core conversion logic.
- `IImageReader` - Image loading, resizing, and pixel extraction.
- `IOutputProvider` - Output targets (`ConsoleOutputProvider`, `FileOutputProvider`).
- `IFileSelector` - UI-based file selection.

## Getting Started

### Prerequisites
- .NET SDK
- Windows OS (Required for Windows Forms UI and FlaUI tests)
- Visual Studio / JetBrains Rider

### Build and Run

1. Clone the repository:
   ```bash
   git clone [https://github.com/artem1kaminb/AsciiArtProject.git](https://github.com/artem1kaminb/AsciiArtProject.git)

2.Navigate to the project directory:
```bash
cd AsciiArtProject
```
3.Run the application:
```bash
dotnet run --project AsciiArtProject
```

## Testing

The solution includes a dedicated test project **AsciiArtProject.Tests** which contains both Unit tests for business logic and End-to-End (E2E) functional tests.

### Running Tests via CLI

To execute all tests, navigate to the **root solution directory** (where the `.sln` file is located) and run:

```bash
dotnet test
