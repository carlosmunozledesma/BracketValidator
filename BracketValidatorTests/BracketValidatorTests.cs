using Xunit;

namespace BracketValidator.Tests
{
    public class BracketValidatorTests
    {
        [Theory]
        [InlineData("([]){}", true)]
        [InlineData("([)]", false)]
        [InlineData("(((", false)]
        // angle brackets
        [InlineData("<[]>", true)]
        [InlineData("<{[()]}>", true)]
        [InlineData("<(>)", false)]
        // mixed with other characters (non-bracket characters ignored)
        [InlineData("a(b)c", true)]
        [InlineData("<div>(test)</div>", true)]
        // whitespace / empty / null
        [InlineData("", true)]
        [InlineData("   ", true)]
        public void IsBalanced_VariousInputs_ReturnsExpected(string input, bool expected)
        {
            // Act
            bool result = BracketValidator.IsBalanced(input);

            // Assert
            Assert.Equal(expected, result);
        }

        [Fact]
        public void IsBalanced_NullInput_ReturnsFalse()
        {
            // Arrange
            string input = null;

            // Act
            bool result = BracketValidator.IsBalanced(input);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData("(]", false)]
        [InlineData(")<", false)]
        [InlineData("><", false)] // closing before opening
        [InlineData("([{}])", true)]
        [InlineData("([{}])<[]>", true)]
        public void IsBalanced_MoreCases(string input, bool expected)
        {
            // Act
            bool result = BracketValidator.IsBalanced(input);

            // Assert
            Assert.Equal(expected, result);
        }
    }
}
