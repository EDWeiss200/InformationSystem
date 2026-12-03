using Task1;

namespace TestFromFuel
{
    public class UnitTest1
    {
        [Theory]
        [InlineData("OIL \"ДТ\" 2007.08.08 70,75")]
        [InlineData("OIL \"АИ-95\" 2021.08.08 70,75")]
        public void ParseLine_ValidOilString_ReturnsOilCost(string line)
        {
            var parser = new FuelParser();

            var result = parser.ParseLine(line);

            Assert.IsType<OilCost>(result);
        }

        [Theory]
        [InlineData("OPTOIL \"ДТ\" 2020.08.08 60,75 100 314")]
        [InlineData("OPTOIL \"АИ-92\" 2025.08.08 100 150 30")]
        public void ParseLine_ValidOptOilString_ReturnsOptFuelPrice(string line)
        {
            var parser = new FuelParser();

            var result = parser.ParseLine(line);

            Assert.IsType<OptFuelPrice>(result);
        }

        [Theory]
        [InlineData("STATIONOIL \"АИ-95\" 2025.08.08 70,75 \"Роснефть\" false")]
        [InlineData("STATIONOIL \"ДТ\" 2020.08.08 100 \"Газпром\" true")]
        public void ParseLine_ValidStationOilString_ReturnsStationFuelPrice(string line)
        {
            var parser = new FuelParser();

            var result = parser.ParseLine(line);

            Assert.IsType<StationFuelPrice>(result);
        }

        [Theory]
        [InlineData("GNOM \"АИ-95\" 2025.08.08 70,75 \"Роснефть\" false")]
        [InlineData("STATIONOIL \"ДТ\" 2020.08.08 100 \"Газпром\"")]
        [InlineData("")]
        [InlineData("STATIONOIL \"ДТ\" \"Газпром\" true")]
        [InlineData("STATIONOIL \"ДТ\"")]
        public void ParseLine_InvalidStructure_ThrowsFormatException(string line)
        {
            var parser = new FuelParser();

            Assert.Throws<FormatException>(() => parser.ParseLine(line));
        }

        [Theory]
        [InlineData("OIL \"ДТ\" 2020-08-08 70.75")]
        [InlineData("OIL \"ДТ\" 2020.08.08 СЕМЬДЕСЯТ")]
        [InlineData("OPTOIL \"ДТ\" 2020.08.08 60.75 сто 10")]
        public void ParseLine_InvalidDataType_ThrowsFormatException(string line)
        {
            var parser = new FuelParser();

            Assert.Throws<FormatException>(() => parser.ParseLine(line));
        }

        [Theory]
        [InlineData("АИ-95")]
        [InlineData("2023.10.25")]
        [InlineData("55,5")]
        public void OilCost_ToString_ContainsExpectedPart(string expectedPart)
        {
            var oil = new OilCost("АИ-95", new DateTime(2023, 10, 25), 55.5);

            string result = oil.ToString();

            Assert.Contains(expectedPart, result);
        }

        [Fact]
        public void ReadLines_FileNotExist_ThrowsException()
        {
            var fileHandler = new FileHandler();
            string fakePath = "C:\\fake_path\\no_such_file.txt";

            Assert.Throws<Exception>(() => fileHandler.ReadLines(fakePath));
        }

        [Fact]
        public void ReadLines_FileNotExist_ReturnsErrorMessage()
        {
            var fileHandler = new FileHandler();
            string fakePath = "C:\\fake_path\\no_such_file.txt";

            var exception = Record.Exception(() => fileHandler.ReadLines(fakePath));

            Assert.Contains("Ошибка: Файл не найден", exception?.Message);
        }

        [Fact]
        public void ReadLines_ValidFile_ReturnsExpectedLines()
        {
            var fileHandler = new FileHandler();
            var expectedLines = new[] { "Строка 1", "Строка 2" };
            string tempFilePath = Path.GetTempFileName();
            File.WriteAllLines(tempFilePath, expectedLines);

            try
            {
                var result = fileHandler.ReadLines(tempFilePath);

                Assert.Equal(expectedLines, result);
            }
            finally
            {
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
        }
    }
}