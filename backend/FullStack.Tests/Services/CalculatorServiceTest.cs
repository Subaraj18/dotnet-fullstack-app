using FluentAssertions;
using FullStack.Tests.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Xunit;

namespace FullStack.Tests.Services
{
    public class CalculatorServiceTests
    {
        [Fact]
        public void Add_WhenValidNumbers_ReturnsSum()
        {
            // Arrange
            var service = new CalculatorService();

            // Act
            var result = service.Add(2, 3);

            // Assert
            result.Should().Be(5);
        }

        [Fact]
        public void Add_WhenNegativeNumber_ThrowsException()
        {
            // Arrange
            var service = new CalculatorService();

            // Act
            Action act = () => service.Add(-1, 3);

            // Assert
            act.Should().Throw<ArgumentException>();
        }
    }
}




