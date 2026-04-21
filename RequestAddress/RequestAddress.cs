namespace RequestAddress;

using Microsoft.Data.Sqlite;

class RequestAddress
{
    public string СonnectionString { get; init; }

    RequestAddress(string connectionString)
    {
        СonnectionString = connectionString;
    }

    public void AddAddress(string city, string street, string houseNumber, int personId)
    {
        using var connection = new SqliteConnection(СonnectionString);
        connection.Open();

        const string sql = """
                           INSERT INTO table_adress (City, Street, House_number, Person_id, Is_delete)
                           VALUES ($city, $street, $houseNumber, $personId, 0)
                           """;
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("$city", city);
        command.Parameters.AddWithValue("$street", street);
        command.Parameters.AddWithValue("$houseNumber", houseNumber);
        command.Parameters.AddWithValue("$personId", personId);

        command.ExecuteNonQuery();
    }
    
    
}