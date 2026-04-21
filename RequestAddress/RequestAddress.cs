namespace RequestAddress;

using Microsoft.Data.Sqlite;

class RequestAddress
{
    public string СonnectionString { get; init; }

    RequestAddress(string connectionString)
    {
        СonnectionString = connectionString;
    }

    public bool AddAddress(string city, string street, string houseNumber)
    {
        using var connection = new SqliteConnection(СonnectionString);
        connection.Open();
        const string sql = """
                           INSERT INTO table_adress (City, Street, House_number,  Is_delete)
                           VALUES ($city, $street, $houseNumber, 0)
                           """;
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("$city", city.Trim());
        command.Parameters.AddWithValue("$street", street.Trim());
        command.Parameters.AddWithValue("$houseNumber", houseNumber.Trim());

        if (command.ExecuteNonQuery() > 0)
            return true;
        return false;
    }
}