using System;
using System.IO;
using AsciiArtProject.Interfaces;
using Serilog;

namespace AsciiArtProject.Services
{
    // Handles saving the generated ASCII art payload to a text file on the local file system.
    public class FileOutputProvider : IOutputProvider
    {
        private readonly string _filePath;

        // Allows for a significantly wider output resolution since text editors do not strictly wrap lines
        public int MaxWidth => 300; 

        public FileOutputProvider(string filePath)
        {
            _filePath = filePath;
        }

        public void Output(string asciiArt)
        {
            Log.Debug("Спроба зберегти ASCII-арт у файл: {FilePath}. Розмір: {TextLength} символів", _filePath, asciiArt?.Length ?? 0);

            try
            {
                // Write the entire ASCII payload to the specified disk location
                File.WriteAllText(_filePath, asciiArt);
                
                Log.Information("[Успішно збережено у файл : {FilePath}]", _filePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Неможливо зберегти файл за шляхом {FilePath}. Перевірте права доступу або наявність вільного місця.", _filePath);
                throw;
            }
        }
    }
}