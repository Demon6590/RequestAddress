using Microsoft.Data.Sqlite;




const string CONNECTION_STRING = @"Data Source=C:\Users\college\RiderProjects\RequestAddress\address.db;";


using (var db = new SqliteConnection(CONNECTION_STRING))
{
    db.Open();
}