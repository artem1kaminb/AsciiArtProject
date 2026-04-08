
using AsciiArtProject.Interfaces;

namespace AsciiArtProject.Services
{
    public class WindowsFileSelector : IFileSelector
    {
        public string GetFilePath()
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Виберіть зображення для ASCII art";
                openFileDialog.Filter = "Зображення (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Всі файли (*.*)|*.*";
                
                Console.WriteLine("Відкриваємо вікно вибору файлу...");
                
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    return openFileDialog.FileName;
                }
                
                return null; 
            }
        }
    }
}