using Xunit;
using AsciiArtProject.Models;
using AsciiArtProject.Services;

namespace AsciiArtProject.Tests
{
    public class AsciiConverterTests
    {
        private readonly AsciiConverter _converter;

        public AsciiConverterTests()
        {
            _converter = new AsciiConverter();
        }

        [Fact]
        public void ConvertToAscii_AbsolutelyBlackPixel_ReturnsDarkestCharacter()
        {
            // Arrange
            var pixels = new PixelData[1, 1];
            pixels[0, 0] = new PixelData { R = 0, G = 0, B = 0 }; // Чорний
            
            // Найтемніший символ у короткій палітрі
            char expectedChar = '@'; 

            // Act
            string result = _converter.ConvertToAscii(pixels);

            // Assert
            // Просто беремо перший символ з результату
            Assert.Equal(expectedChar, result[0]); 
        }

        [Fact]
        public void ConvertToAscii_AbsolutelyWhitePixel_ReturnsLightestCharacter()
        {
            // Arrange
            var pixels = new PixelData[1, 1];
            pixels[0, 0] = new PixelData { R = 255, G = 255, B = 255 }; // Білий
            
            char expectedChar = ' '; 

            // Act
            string result = _converter.ConvertToAscii(pixels);

            // Assert
            Assert.Equal(expectedChar, result[0]); 
        }
    }
}