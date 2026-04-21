namespace RequestAddress;

using Microsoft.Data.Sqlite;

class RequestAddres
{
    public string СonnectionString { get;}

    public RequestAddres(string connectionString)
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

    public bool UpdateAddressById(int addressId, string city, string street, string houseNumber, bool isDeleted = false)
    {
        using var connection = new SqliteConnection(СonnectionString);
        connection.Open();

        const string sql = """
                           UPDATE table_adress
                           SET
                               City = $city,
                               Street = $street,
                               House_number = $houseNumber,
                               Is_delete = $isDeleted
                           WHERE id = $id
                           """;

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("$id", addressId);
        command.Parameters.AddWithValue("$city", city.Trim());
        command.Parameters.AddWithValue("$street", street.Trim());
        command.Parameters.AddWithValue("$houseNumber", houseNumber.Trim());
        command.Parameters.AddWithValue("$isDeleted", isDeleted ? 1 : 0);

        if (command.ExecuteNonQuery() > 0)
            return true;
        return false;
    }

    public bool SoftDeleteAddressById(int addressId)
    {
        using var connection = new SqliteConnection(СonnectionString);
        connection.Open();

        const string sql = """
                           UPDATE table_adress
                           SET Is_delete = 1
                           WHERE id = $id
                           """;

        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddWithValue("$id", addressId);

        return command.ExecuteNonQuery() > 0;
    }
}