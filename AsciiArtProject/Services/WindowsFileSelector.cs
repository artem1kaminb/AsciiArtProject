using System;
using System.Windows.Forms;
using AsciiArtProject.Interfaces;
using AsciiArtProject.UI;
using Serilog;

namespace AsciiArtProject.Services
{
    // Provides a Windows Forms graphical interface for the user to select an input image.
    public class WindowsFileSelector : IFileSelector
    {
        // Invokes the custom ImagePreviewForm and waits for user interaction.
        // The absolute path to the selected image, or null if the user cancels.
        public string GetFilePath()
        {

            
            Log.Debug("Спроба відкрити вікно попереднього перегляду (ImagePreviewForm)...");

            try
            {
                // Instantiate and display the custom preview window
                using (ImagePreviewForm previewForm = new ImagePreviewForm())
                {
                    DialogResult result = previewForm.ShowDialog();
                    // Check if the user confirmed the image selection
                    if (result == DialogResult.OK)
                    {
                        Log.Information("Користувач успішно вибрав файл: {SelectedFilePath}", previewForm.SelectedFilePath);
                        return previewForm.SelectedFilePath;
                    }
                    else
                    {
                        Log.Warning("Користувач закрив вікно вибору файлу без результату (Дія скасована).");
                        return null; 
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Критична помилка під час роботи графічного вікна вибору файлу ImagePreviewForm.");
                throw;
            }
        }
    }
}