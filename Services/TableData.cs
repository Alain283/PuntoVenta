using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace PuntoVenta.Services;

public static class TableData
{
    public static string[] Query(string nameTable,  string column)
    {
        List<string> dataList = new List<string>();

        string dbSource = "Data Source=tienda.db";

        using (var myConnection = new SqliteConnection(dbSource))
        {
            myConnection.Open();

            using (var command = myConnection.CreateCommand())
            {
                command.CommandText = $"SELECT {column} FROM {nameTable}";

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    string data = reader.GetValue(0)?.ToString() ?? string.Empty;
                    
                    dataList.Add(data);
                }
            }
        }
        return dataList.ToArray();
    }
}