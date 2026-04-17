
using System.Collections.Generic;
using AsciiArtProject.Interfaces;
using Serilog;

namespace AsciiArtProject.Services
{
    // Core orchestrator class. Coordinates the reading of the image, 
    // the conversion process, and the dispatch to output providers.
    public class AsciiArtEngine
    {
        private readonly IImageReader _reader;
        private readonly IAsciiConverter _converter;
        private readonly IEnumerable<IOutputProvider> _outputProviders; 

        public AsciiArtEngine(IImageReader reader, IAsciiConverter converter, IEnumerable<IOutputProvider> outputProviders)
        {
            _reader = reader;
            _converter = converter;
            _outputProviders = outputProviders;
        }
        
        // Executes the ASCII generation pipeline for the specified image path.
        // InputPath absolute or relative path to the source image.
        public void Run(string inputPath)
        {
            // Головна подія — початок роботи
            Log.Information("=== Початок обробки файлу: {InputPath} ===", inputPath);

            try
            {
                foreach (var provider in _outputProviders)
                {
                    string providerName = provider.GetType().Name;
                    Log.Information("-> Запуск генерації для {ProviderName} (Ширина: {MaxWidth})", providerName, provider.MaxWidth);
                    Log.Debug("Завантаження зображення...");
                    var pixels = _reader.LoadImage(inputPath, provider.MaxWidth);
                    Log.Debug("Конвертація пікселів у ASCII-символи...");
                    string asciiResult = _converter.ConvertToAscii(pixels);
                    Log.Debug("Відправка результату у провайдер...");
                    provider.Output(asciiResult);
                    Log.Information("Успішно згенеровано та виведено для {ProviderName}", providerName);
                }
                Log.Information("=== Всі операції успішно завершено! ===");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Помилка під час генерації ASCII-арту для файлу {InputPath}", inputPath);
                // Rethrow the exception to be handled by the top-level application crash handler
                throw; 
            }
        }
    }
}