using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AsciiArtProject.Interfaces;
using AsciiArtProject.Services;
using Serilog; // Не забудь встановити пакети через NuGet

namespace AsciiArtProject
{
    static class Program
    {
        // The main entry point for the application.
        // Configures logging, initializes dependencies, and starts the core engine.
        [STAThread]
        static void Main(string[] args)
        {
            // Configure Serilog pipeline for structured logging
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug() 
                .WriteTo.Console()    
                .WriteTo.File("logs/ascii-log-.txt", rollingInterval: RollingInterval.Day) 
                .CreateLogger();

            try
            {
                Log.Information("=== Запуск програми AsciiArtProject ===");

                // Mandatory Windows Forms configuration
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                
                string outputPath = "output_art1000.txt";
                
                // Initialize output providers (Console and File)
                var outputProviders = new List<IOutputProvider>
                {
                    new FileOutputProvider(outputPath), 
                    new ConsoleOutputProvider()       
                };

                Log.Debug("Створення сервісів: FileSelector, ImageReader, Converter.");
                IFileSelector fileSelector = new WindowsFileSelector();
                IImageReader imageReader = new BitmapImageReader();
                IAsciiConverter asciiConverter = new AsciiConverter();

                Log.Debug("Ініціалізація двигуна AsciiArtEngine.");
                AsciiArtEngine engine = new AsciiArtEngine(imageReader, asciiConverter, outputProviders);

                Log.Information("Очікування вибору файлу користувачем...");
                string inputPath = fileSelector.GetFilePath();

                // Guard clause if user cancels the file selection
                if (string.IsNullOrEmpty(inputPath))
                {
                    Log.Warning("Вибір файлу було скасовано користувачем. Завершення роботи.");
                    return;
                }

                Log.Information("Вибрано файл для обробки: {InputPath}", inputPath);
                
                // Execute the main conversion workflow
                engine.Run(inputPath);

                Log.Information("Конвертація успішно завершена. Результат збережено у {OutputPath}", outputPath);

                Console.WriteLine("\nРоботу завершено успішно.");
                Console.WriteLine("Натисніть Enter для виходу...");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                // Log unhandled exceptions with full stack trace
                Log.Fatal(ex, "КРИТИЧНА ПОМИЛКА під час виконання програми!");
                
                MessageBox.Show(
                    $"Сталася критична помилка:\n\n{ex.Message}\n\nДетальний лог збережено у папці /logs", 
                    "Критичний збій", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                // Ensure all buffered logs are flushed to the disk before shutdown
                Log.Information("=== Програма завершила роботу ===\n");
                Log.CloseAndFlush();
            }
        }
    }
}