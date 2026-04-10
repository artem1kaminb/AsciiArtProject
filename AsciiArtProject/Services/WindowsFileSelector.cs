using System;
using System.Windows.Forms;
using AsciiArtProject.Interfaces;
using AsciiArtProject.UI; // Підключаємо нашу нову папку

namespace AsciiArtProject.Services
{
    public class WindowsFileSelector : IFileSelector
    {
        public string GetFilePath()
        {
            // Цей рядок робить так, щоб кнопки виглядали сучасно (як у Windows 10/11), а не як у Windows 98
            Application.EnableVisualStyles();

            Console.WriteLine("Відкриваємо вікно попереднього перегляду...");

            // Створюємо і показуємо наше власне вікно
            using (ImagePreviewForm previewForm = new ImagePreviewForm())
            {
                // Якщо користувач вибрав фото і натиснув "Конвертувати!"
                if (previewForm.ShowDialog() == DialogResult.OK)
                {
                    return previewForm.SelectedFilePath;
                }
            }

            // Якщо користувач просто закрив вікно на "хрестик"
            return null; 
        }
    }
}