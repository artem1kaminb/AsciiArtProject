
using AsciiArtProject.Interfaces;
using AsciiArtProject.Services;

class Program //через nuget підключіть  system.drawing.common
{
    [STAThread] 
    static void Main(string[] args)
    {
        string outputPath = "output_art1000.txt";
        var outputProviders = new List<IOutputProvider>
        {
            new FileOutputProvider(outputPath), 
            new ConsoleOutputProvider()       
        };
        IFileSelector fileSelector = new WindowsFileSelector();
        IImageReader imageReader = new BitmapImageReader();
        IAsciiConverter asciiConverter = new AsciiConverter();
        AsciiArtEngine engine = new AsciiArtEngine(imageReader, asciiConverter, outputProviders);
        string inputPath = fileSelector.GetFilePath();
        if (string.IsNullOrEmpty(inputPath))
        {
            Console.WriteLine("Вибір файлу скасовано. Програма завершує роботу.");
            return;
        }
        Console.WriteLine($"Вибрано файл: {inputPath}\n");
        engine.Run(inputPath);
        Console.WriteLine("Натисніть Enter для виходу...");
        Console.ReadLine();
    }
}