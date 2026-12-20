using System.Globalization;

namespace UnitTest;

[TestFixture]
public class Tests
{
    private TextReader _originalInput = null!;
    private TextWriter _originalOutput = null!;
    private StringWriter _output = null!;

    [SetUp]
    public void SetUp()
    {
        _originalInput = Console.In;
        _originalOutput = Console.Out;
        _output = new StringWriter();
        Console.SetOut(_output);
    }

    [TearDown]
    public void TearDown()
    {
        Console.SetIn(_originalInput);
        Console.SetOut(_originalOutput);
        _output.Dispose();
    }

    [Test]
    public void GetNumberInput_ReturnsCorrectValue()
    {
        Console.SetIn(new StringReader("42\n"));

        var input = Program.GetNumberInput("Enter a number: ");

        Assert.That(input, Is.EqualTo(42));
    }

    [Test]
    public void GetNumberInput_RetriesInvalidValues()
    {
        Console.SetIn(new StringReader("not-a-number\n-5\n7\n"));

        var input = Program.GetNumberInput("Enter a number: ");

        Assert.That(input, Is.EqualTo(7));
        Assert.That(_output.ToString(), Does.Contain("Invalid number"));
    }

    [Test]
    public void GetDateInput_ReturnsValidDate()
    {
        Console.SetIn(new StringReader("31-12-23\n"));

        var date = Program.GetDateInput();

        Assert.That(date, Is.EqualTo("31-12-23"));
    }

    [Test]
    public void GetDateInput_RetriesInvalidDate()
    {
        Console.SetIn(new StringReader("invalid\n01-01-24\n"));

        var date = Program.GetDateInput();

        Assert.That(date, Is.EqualTo("01-01-24"));
        Assert.That(_output.ToString(), Does.Contain("Invalid date"));
    }

    [Test]
    public void GetDateInput_TodayOptionReturnsCurrentDate()
    {
        Console.SetIn(new StringReader("1\n"));

        var date = Program.GetDateInput();
        var expected = DateTime.Now.ToString("dd-MM-yy", CultureInfo.InvariantCulture);

        Assert.That(date, Is.EqualTo(expected));
    }

    [Test]
    public void DrinkingWaterRecord_StoresValues()
    {
        var record = new DrinkingWaterRecord
        {
            Id = 3,
            Date = new DateTime(2024, 1, 2),
            Quantity = 8

        };

        Assert.That(record.Id, Is.EqualTo(3));
        Assert.That(record.Date, Is.EqualTo(new DateTime(2024, 1, 2)));
        Assert.That(record.Quantity, Is.EqualTo(8));

    }

    [Test]
    public void CreateDatabaseAndTable_AddsSeedDataToEmptyDatabase()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
        var connectionString = $"Data Source={databasePath};Pooling=False";

        try
        {
            Program.CreateDatabaseAndTable(connectionString);

            long count;
            using (var connection = new Microsoft.Data.Sqlite.SqliteConnection(connectionString))
            {
                connection.Open();

                var countCommand = connection.CreateCommand();
                countCommand.CommandText = "SELECT COUNT(*) FROM drinking_water;";
                count = Convert.ToInt64(countCommand.ExecuteScalar());
            }

            Assert.That(count, Is.EqualTo(100));
        }
        finally
        {
            if (File.Exists(databasePath))
                File.Delete(databasePath);
        }
    }

    [Test]
    public void SeedDatabase_DoesNotDuplicateExistingRecords()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
        var connectionString = $"Data Source={databasePath};Pooling=False";

        try
        {
            using (var connection = new Microsoft.Data.Sqlite.SqliteConnection(connectionString))
            {
                connection.Open();

                var setupCommand = connection.CreateCommand();
                setupCommand.CommandText =
                    """
                    CREATE TABLE drinking_water (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Date TEXT,
                        Quantity INTEGER NOT NULL
                    );

                    INSERT INTO drinking_water (Date, Quantity) VALUES
                        ('01-01-26', 1),
                        ('02-01-26', 2),
                        ('03-01-26', 3),
                        ('04-01-26', 4),
                        ('05-01-26', 5),
                        ('06-01-26', 6),
                        ('07-01-26', 7);
                    """;
                setupCommand.ExecuteNonQuery();
            }

            Program.SeedDatabase(connectionString);

            long count;
            using (var connection = new Microsoft.Data.Sqlite.SqliteConnection(connectionString))
            {
                connection.Open();

                var countCommand = connection.CreateCommand();
                countCommand.CommandText = "SELECT COUNT(*) FROM drinking_water;";
                count = Convert.ToInt64(countCommand.ExecuteScalar());
            }

            Assert.That(count, Is.EqualTo(7));
        }
        finally
        {
            if (File.Exists(databasePath))
                File.Delete(databasePath);
        }
    }
}
