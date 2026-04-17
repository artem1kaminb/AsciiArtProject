using System;
using System.Text;
using AsciiArtProject.Interfaces;
using AsciiArtProject.Models;
using Serilog; 

namespace AsciiArtProject.Services
{

    // Service responsible for mapping pixel RGB data to ASCII characters based on luminance.
    public class AsciiConverter : IAsciiConverter
    {
        // Character palette ordered from darkest to lightest
        private readonly char[] _asciiChars = { '@', '%', '#', '*', '+', '=', '-', ':', '.', ' ' };
        
        /// Converts a 2D array of PixelData into a formatted ASCII string.
        //"pixels" 2D array containing RGB color data
        // A single string containing the ASCII art with proper line breaks.
        public string ConvertToAscii(PixelData[,] pixels)
        {
            // Guard clause to prevent NullReferenceExceptions
            if (pixels == null)
            {
                Log.Error("AsciiConverter отримав порожній масив пікселів (null)!");
                throw new ArgumentNullException(nameof(pixels), "Масив пікселів не може бути порожнім");
            }

            int width = pixels.GetLength(0);
            int height = pixels.GetLength(1);
            
            Log.Debug("Початок генерації ASCII-арту. Вхідна матриця: {Width}x{Height} пікселів", width, height);

            try
            {
                // Using StringBuilder for memory-efficient string concatenation
                StringBuilder asciiArt = new StringBuilder();

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        PixelData pixel = pixels[x, y];
                        
                        // Calculate relative luminance using the standard photometric formula
                        double luminance = (0.299 * pixel.R) + (0.587 * pixel.G) + (0.114 * pixel.B);
                        
                        // Map the luminance (0-255) to the character palette index
                        int index = (int)(luminance * (_asciiChars.Length - 1) / 255);
                        
                        asciiArt.Append(_asciiChars[index]);
                    }
                    // Append a line break at the end of each pixel row
                    asciiArt.AppendLine(); 
                }

                string result = asciiArt.ToString();
                Log.Debug("Конвертацію пікселів у текст успішно завершено. Довжина рядка: {TextLength} символів", result.Length);
                
                return result;
            }
            catch (Exception ex)
            {
                // Логуємо, якщо щось зламалося в математиці або виділенні пам'яті
                Log.Error(ex, "Критична помилка всередині алгоритму конвертації пікселів у символи.");
                throw;
            }
        }
    }
}