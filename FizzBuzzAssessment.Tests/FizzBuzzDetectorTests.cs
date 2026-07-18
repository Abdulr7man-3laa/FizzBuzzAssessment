using FizzBuzzAssessment;

namespace FizzBuzzAssessment.Tests
{
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

        [Fact]
        public void GetOverlappings_ReplacesTaskExample_AndCountsNine()
        {
            string input = """
            Mary had a little lamb
            Little lamb, little lamb
            Mary had a little lamb
            It's fleece was white as snow
            """;

            string expected = """
            Mary had Fizz little Buzz
            Fizz lamb, little Fizz
            Buzz had Fizz little lamb
            FizzBuzz fleece was Fizz as Buzz
            """;

            var actual = _detector.GetOverlappings(input);

            Assert.Equal(expected, actual.Output);
            Assert.Equal(9, actual.Count);
        }

        [Fact]
        public void GetOverlappings_ReplacesThirdWord_WithFizz()
        {
            var actual = _detector.GetOverlappings("one two three four");

            Assert.Equal("one two Fizz four", actual.Output);
            Assert.Equal(1, actual.Count);
        }

        [Fact]
        public void GetOverlappings_ReplacesFifthWord_WithBuzz()
        {
            var actual = _detector.GetOverlappings("one two four seven five");

            Assert.Equal("one two Fizz seven Buzz", actual.Output);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void GetOverlappings_ReplacesFifteenthWord_WithFizzBuzz()
        {
            string input = "a b c d e f g h i j k l m n o";

            string expected = "a b Fizz d Buzz Fizz g h Fizz Buzz k Fizz m n FizzBuzz";

            var actual = _detector.GetOverlappings(input);

            Assert.Equal(expected, actual.Output);
            Assert.Equal(7, actual.Count);
        }

        [Fact]
        public void GetOverlappings_SkipsSymbol_WithoutCountingThem()
        {
            var actual = _detector.GetOverlappings("one two , three four five");

            Assert.Equal("one two , Fizz four Buzz", actual.Output);
            Assert.Equal(2, actual.Count);
        }

        [Fact]
        public void GetOverlappings_CountsFizzBuzzAsSingleCoincidence()
        {
            var actual = _detector.GetOverlappings("a b c d e f g h i j k l m n o");

            // Fizz at words 3, 6, 9, 12; Buzz at 5, 10; FizzBuzz at 15 -> 7 total.
            Assert.Equal(7, actual.Count);
        }

        [Fact]
        public void GetOverlappings_ThrowsArgumentNullException_WhenInputIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null!));
        }

        [Theory]
        [InlineData("hello")] // 5 characters, < 7 characters
        [InlineData("one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen")] // 106 characters, > 100
        public void GetOverlappings_ThrowsArgumentException_WhenLengthOutOfRange(string input)
        {
            Assert.Throws<ArgumentException>(() => _detector.GetOverlappings(input));
        }
    }
}
