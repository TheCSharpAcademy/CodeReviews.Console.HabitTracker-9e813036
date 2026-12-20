using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Data.Sqlite;

public class Program
{
    static string connectionString = @"Data Source=habit-Tracker.db";
    static void Main(string[] args)
    {

        CreateDatabaseAndTable();
        GetUserInput();
    }

    static void CreateDatabaseAndTable()
    {
        CreateDatabaseAndTable(connectionString);
    }

    public static void CreateDatabaseAndTable(string databaseConnectionString)
    {
        using (var connection = new SqliteConnection(databaseConnectionString))
        {
            connection.Open();
            var tableCmd = connection.CreateCommand();
            tableCmd.CommandText =
            @"
        CREATE TABLE IF NOT EXISTS drinking_water (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Date TEXT,
            Quantity INTEGER NOT NULL
            
        );
    ";
            tableCmd.ExecuteNonQuery();
        }

        SeedDatabase(databaseConnectionString);
    }

    public static void SeedDatabase(string databaseConnectionString)
    {
        using (var connection = new SqliteConnection(databaseConnectionString))
        {
            connection.Open();

            var countCmd = connection.CreateCommand();
            countCmd.CommandText = "SELECT COUNT(*) FROM drinking_water;";
            long recordCount = Convert.ToInt64(countCmd.ExecuteScalar());

            if (recordCount > 0)
                return;

            using (var transaction = connection.BeginTransaction())
            {
                Random rnd = new Random();
                int[] quantities = new int[100];
                var fechas = new List<DateTime>();
                DateTime fechaInicio = new DateTime(2026, 1, 1);
                for (int i = 0; i < quantities.Length; i++)
                {
                    quantities[i] = rnd.Next(0, 100);
                    DateTime fecha = fechaInicio.AddDays(quantities[i]);
                    fechas.Add(fecha);
                }
                for (int index = 0; index < quantities.Length; index++)
                {
                    var insertCmd = connection.CreateCommand();
                    insertCmd.Transaction = transaction;
                    insertCmd.CommandText =
                        "INSERT INTO drinking_water (Date, Quantity) VALUES ($date, $quantity);";
                    insertCmd.Parameters.AddWithValue(
                        "$date",
                        fechas[index].ToString("dd-MM-yy"));
                    insertCmd.Parameters.AddWithValue("$quantity", quantities[index]);
                    insertCmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
        }
    }
    static void GetUserInput()
    {
        bool closeApp = false;
        while (closeApp == false)
        {
            Console.WriteLine("\n\nMAIN MENU");
            Console.WriteLine("\n\nWhat would you like to do?");
            Console.WriteLine("\n\nType 0 to close the application");
            Console.WriteLine("\n\nType 1 to view all Records");
            Console.WriteLine("\n\nType 2 to insert record");
            Console.WriteLine("\n\nType 3 to Delete record");
            Console.WriteLine("\n\nType 4 to update record");
            Console.WriteLine("---------------------------\n");

            string command = Console.ReadLine();
            switch (command)
            {
                case "0":
                    Console.WriteLine("\nGoodbye!\n");
                    closeApp = true;
                    Environment.Exit(0);
                    break;
                case "1":
                    getAllRecords();
                    break;
                case "2":
                    InsertRecord();
                    break;
                case "3":
                    DeleteRecord();
                    break;
                case "4":
                    UpdateRecord();
                    break;
                default:
                    Console.WriteLine("Invalid command. Please try again.");
                    break;
            }

        }
    }

    static void UpdateRecord()
    {
        getAllRecords();
        var recordId = GetNumberInput("\n\nPlease type Id of the record would like to update. Type 0 to return to main manu.\n\n");

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();

            var checkCmd = connection.CreateCommand();
            checkCmd.CommandText = $"SELECT EXISTS(SELECT 1 FROM drinking_water WHERE Id = {recordId})";
            int checkQuery = Convert.ToInt32(checkCmd.ExecuteScalar());

            if (checkQuery == 0)
            {
                Console.WriteLine($"\n\nRecord with Id {recordId} doesn't exist.\n\n");
                connection.Close();
                UpdateRecord();
            }

            string date = GetDateInput();

            int quantity = GetNumberInput("\n\nPlease insert number of glasses or other measure of your choice (no decimals allowed)\n\n");

            var tableCmd = connection.CreateCommand();
            tableCmd.CommandText = $"UPDATE drinking_water SET date = '{date}', quantity = {quantity} WHERE Id = {recordId}";

            tableCmd.ExecuteNonQuery();

            connection.Close();
            Console.WriteLine("Record updated successfully.");
        }
        getAllRecords();

    }

    static void DeleteRecord()
    {
        getAllRecords();
        var idToDelete = GetNumberInput("\n\nPlease type the Id of the record you want to delete or type 0 to go back to Main Menu\n\n");
        if (idToDelete == 0) GetUserInput();
        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            var tableCmd = connection.CreateCommand();

            tableCmd.CommandText = $"DELETE from drinking_water WHERE Id = '{idToDelete}'";

            int rowCount = tableCmd.ExecuteNonQuery();

            if (rowCount == 0)
            {
                Console.WriteLine($"\n\nRecord with Id {idToDelete} doesn't exist. \n\n");
                DeleteRecord();
                Console.WriteLine("Record deleted successfully.");
            }

        }

        Console.WriteLine($"\n\nRecord with Id {idToDelete} was deleted. \n\n");

        GetUserInput();
    }

    public static int GetNumberInput(string message)
    {
        Console.WriteLine(message);

        string numberInput = Console.ReadLine();

        if (numberInput == "0") GetUserInput();

        while (!Int32.TryParse(numberInput, out _) || Convert.ToInt32(numberInput) < 0)
        {
            Console.WriteLine("\n\nInvalid number. Try again.\n\n");
            numberInput = Console.ReadLine();
        }

        int finalInput = Convert.ToInt32(numberInput);

        return finalInput;
    }


    private static void getAllRecords()
    {


        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            var selectCmd = connection.CreateCommand();
            selectCmd.CommandText = "SELECT * FROM drinking_water;";
            List<DrinkingWaterRecord> tableData = new();
            SqliteDataReader reader = selectCmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    tableData.Add(new
                    DrinkingWaterRecord
                    {
                        Id = reader.GetInt32(0),
                        Date = DateTime.ParseExact(reader.GetString(1), "dd-MM-yy", new CultureInfo("en-US")),
                        Quantity = reader.GetInt32(2)

                    });

                }
            }
            else Console.WriteLine("No records found.");

            connection.Close();
            Console.WriteLine("------------------------------------------\n");
            foreach (var dw in tableData)
            {
                Console.WriteLine($"{dw.Id} - {dw.Date.ToString("dd-MM-yy")} - Quantity: {dw.Quantity}");
            }
            Console.WriteLine("------------------------------------------\n");

        }

    }

    static void InsertRecord()
    {

        string date = GetDateInput();


        var quantity = GetNumberInput("Enter the quantity of glasses of water consumed: ");

        using (var connection = new SqliteConnection(connectionString))
        {
            connection.Open();
            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText =
            @"
            INSERT INTO drinking_water (Date, Quantity)
            VALUES ($date, $quantity);
        ";
            insertCmd.Parameters.AddWithValue("$date", date);
            insertCmd.Parameters.AddWithValue("$quantity", quantity);
            insertCmd.ExecuteNonQuery();
            connection.Close();

            Console.WriteLine("Record inserted successfully.");
        }
    }

    public static string GetDateInput()
    {
        Console.Write("\n\nEnter the date (dd-MM-yy) - To select today's date type 1 - To go back to the menu please type 0:");
        string dateInput = Console.ReadLine();
        if (dateInput == "1") dateInput = DateTime.Now.ToString("dd-MM-yy");
        if (dateInput == "0") GetUserInput();
        while (!DateTime.TryParseExact(dateInput, "dd-MM-yy", new CultureInfo("en-US"), DateTimeStyles.None, out _))
        {
            Console.WriteLine("\n\nInvalid date. (Format: dd-mm-yy). To select today's date type 1 - Type 0 to return to main manu or try again:\n\n");
            dateInput = Console.ReadLine();
            if (dateInput == "1") dateInput = DateTime.Now.ToString("dd-MM-yy");
            if (dateInput == "0") GetUserInput();
        }

        return dateInput;

    }
}

public class DrinkingWaterRecord
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int Quantity { get; set; }
}