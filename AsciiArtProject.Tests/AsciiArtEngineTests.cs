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
            // Arrange
            var mockReader = new Mock<IImageReader>();
            var dummyPixels = new PixelData[1, 1]; 
            mockReader.Setup(r => r.LoadImage("test.jpg", 100)).Returns(dummyPixels);
            var mockConverter = new Mock<IAsciiConverter>();
            string fakeAsciiArt = "FAKE_ART";
            mockConverter.Setup(c => c.ConvertToAscii(dummyPixels)).Returns(fakeAsciiArt);
            var mockProvider = new Mock<IOutputProvider>();
            mockProvider.Setup(p => p.MaxWidth).Returns(100);
            var providers = new List<IOutputProvider> { mockProvider.Object };
            var engine = new AsciiArtEngine(mockReader.Object, mockConverter.Object, providers);
            // Act 
            engine.Run("test.jpg");
            // Assert 
            mockConverter.Verify(c => c.ConvertToAscii(dummyPixels), Times.Once);
            mockProvider.Verify(p => p.Output(fakeAsciiArt), Times.Once);
        }
    }
}