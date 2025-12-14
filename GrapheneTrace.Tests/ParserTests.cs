using Xunit;
using GrapheneTrace.Services;
using System.IO;
using System.Text;
using System.Linq;

namespace GrapheneTrace.Tests
{
    public class ParserTests
    {
        private readonly CsvPressureParser _parser;

        public ParserTests()
        {
            _parser = new CsvPressureParser();
        }

        [Fact]
        public void Parse_ValidInput_Returns1024Values()
        {
            // Arrange: Create a fake CSV file in memory
            var sb = new StringBuilder();
            for (int i = 0; i < 32; i++)
            {
                // Create a line of 32 numbers (e.g., "1, 1, 1...")
                var line = string.Join(",", Enumerable.Repeat("1", 32));
                sb.AppendLine(line);
            }
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(sb.ToString()));

            // Act: Call the NEW method name "Parse"
            int[] result = _parser.Parse(stream);

            // Assert: Check if it worked
            Assert.NotNull(result);
            Assert.Equal(1024, result.Length); // 32x32 = 1024
            Assert.Equal(1, result[0]); // First value should be 1
        }

        [Fact]
        public void Parse_EmptyFile_ReturnsZeros()
        {
            // Arrange: Empty stream
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(""));

            // Act
            int[] result = _parser.Parse(stream);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1024, result.Length);
            Assert.Equal(0, result[0]); // Should be 0 (padded)
        }
    }
}