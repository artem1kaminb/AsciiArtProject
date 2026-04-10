using System.Collections.Generic;
using Moq;
using Xunit;
using AsciiArtProject.Interfaces;
using AsciiArtProject.Models;
using AsciiArtProject.Services;

namespace AsciiArtProject.Tests
{
    public class AsciiArtEngineTests
    {
        [Fact]
        public void Run_WithValidInput_CallsAllDependenciesCorrectly()
        {
            // Arrange (Підготовка "фейкових" залежностей)
            
            // 1. Мокаємо зчитувач зображень
            var mockReader = new Mock<IImageReader>();
            var dummyPixels = new PixelData[1, 1]; // Якась фейкова картинка
            
            // Кажемо: "Коли тебе попросять завантажити 'test.jpg' з шириною 100, поверни dummyPixels"
            mockReader.Setup(r => r.LoadImage("test.jpg", 100)).Returns(dummyPixels);

            // 2. Мокаємо конвертер
            var mockConverter = new Mock<IAsciiConverter>();
            string fakeAsciiArt = "FAKE_ART";
            
            // Кажемо: "Коли тобі дадуть dummyPixels, поверни 'FAKE_ART'"
            mockConverter.Setup(c => c.ConvertToAscii(dummyPixels)).Returns(fakeAsciiArt);

            // 3. Мокаємо провайдер виведення
            var mockProvider = new Mock<IOutputProvider>();
            mockProvider.Setup(p => p.MaxWidth).Returns(100);

            // Збираємо список провайдерів
            var providers = new List<IOutputProvider> { mockProvider.Object };

            // Створюємо сам двигун, передаючи йому наші фейки (.Object витягує згенерований клас)
            var engine = new AsciiArtEngine(mockReader.Object, mockConverter.Object, providers);

            // Act (Виконання)
            engine.Run("test.jpg");

            // Assert (Перевірка поведінки)
            
            // Перевіряємо, що метод ConvertToAscii був викликаний рівно 1 раз із нашими пікселями
            mockConverter.Verify(c => c.ConvertToAscii(dummyPixels), Times.Once);
            
            // Перевіряємо, що двигун віддав готовий текст провайдеру рівно 1 раз
            mockProvider.Verify(p => p.Output(fakeAsciiArt), Times.Once);
        }
    }
}