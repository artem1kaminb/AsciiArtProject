using System;
using System.Drawing;
using AsciiArtProject.Interfaces;
using AsciiArtProject.Models;
using Serilog; 

namespace AsciiArtProject.Services
{
    // Responsible for loading an image from disk, resizing it to fit the target width, 
    // and extracting its pixel data into a structured matrix.
    public class BitmapImageReader : IImageReader
    {
        // Loads and resizes the image, adjusting the height to account for terminal font proportions.
        // <param name="path">Path to the source image.
        // maxWidth The maximum allowed width (in characters/pixels) for the output.
        // A 2D array of extracted pixel data.
        public PixelData[,] LoadImage(string path, int maxWidth) 
        {
            Log.Debug("Спроба відкрити зображення: {Path}. Запитувана ширина: {MaxWidth}", path, maxWidth);

            try
            {
                using (Bitmap originalBitmap = new Bitmap(path))
                {
                    Log.Debug("Оригінальне зображення завантажено успішно. Початковий розмір: {OriginalWidth}x{OriginalHeight}", originalBitmap.Width, originalBitmap.Height);

                    int newWidth = maxWidth; 
                    double ratio = (double)originalBitmap.Height / originalBitmap.Width;
                    
                    // Multiply by 0.5 to compensate for the vertical stretching of standard console fonts
                    int calculatedHeight = (int)(newWidth * ratio * 0.5);
                    int newHeight = Math.Max(1, calculatedHeight); 
                    newWidth = Math.Max(1, newWidth); 

                    Log.Debug("Обчислено новий розмір для ASCII-пропорцій: {NewWidth}x{NewHeight}", newWidth, newHeight);
                    
                    using (Bitmap resizedBitmap = new Bitmap(newWidth, newHeight))
                    {
                        using (Graphics g = Graphics.FromImage(resizedBitmap))
                        {
                            // Опціонально: тут можна було б задати g.InterpolationMode, але базовий теж працює добре
                            g.DrawImage(originalBitmap, 0, 0, newWidth, newHeight);
                        }

                        Log.Debug("Зображення стиснуто. Починаємо вилучення RGB даних пікселів...");

                        PixelData[,] pixels = new PixelData[resizedBitmap.Width, resizedBitmap.Height];
                        
                        for (int y = 0; y < resizedBitmap.Height; y++)
                        {
                            for (int x = 0; x < resizedBitmap.Width; x++)
                            {
                                Color color = resizedBitmap.GetPixel(x, y);
                                pixels[x, y] = new PixelData { R = color.R, G = color.G, B = color.B };
                            }
                        }
                        
                        Log.Debug("Матриця пікселів успішно сформована!");
                        return pixels;
                    }
                }
            }
            catch (ArgumentException ex) // Типова помилка для битих зображень у .NET
            {
                Log.Error(ex, "Формат файлу {Path} не підтримується або файл пошкоджено.", path);
                throw new InvalidOperationException($"Неможливо прочитати зображення: {path}. Файл пошкоджений або має невірний формат.", ex);
            }
            catch (Exception ex)
            {
                // Перехоплюємо всі інші можливі помилки (наприклад, OutOfMemoryException)
                Log.Error(ex, "Критична помилка при читанні або зміні розміру зображення {Path}", path);
                throw;
            }
        }
    }
}