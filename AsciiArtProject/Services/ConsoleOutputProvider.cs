using System;
using AsciiArtProject.Interfaces;
using Serilog; 

namespace AsciiArtProject.Services
{
    // Handles the output of the generated ASCII art to the system console.
    public class ConsoleOutputProvider : IOutputProvider
    {
        // Enforces a strict width limit to prevent line-wrapping artifacts in standard terminals
        public int MaxWidth => 50; 

        public void Output(string asciiArt)
        {
            Log.Debug("ConsoleOutputProvider починає вивід. Розмір тексту: {TextLength} символів", asciiArt?.Length ?? 0);

            try
            {
                // Bypassing the Serilog pipeline here to print the raw art without log timestamps
                Console.WriteLine("\n--- ASCII ART (Console View) ---");
                Console.WriteLine(asciiArt);
                Console.WriteLine("--------------------------------\n");

                Log.Information("ASCII-арт успішно відображено на екрані консолі.");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Помилка при спробі надрукувати ASCII-арт у системну консоль.");
                throw;
            }
        }
    }
}