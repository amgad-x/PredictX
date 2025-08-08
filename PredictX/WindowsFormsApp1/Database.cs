using Microsoft.Data.Sqlite;
using System;
using System.Data;

public class Database
{
    private const string ConnectionString = "Data Source=benutzer.db";

    
    public static void Init()
    {
        using var con = new SqliteConnection(ConnectionString);
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Suchverlauf (
                VerlaufID INTEGER PRIMARY KEY AUTOINCREMENT,
                Benutzername TEXT NOT NULL,
                AktieSymbol TEXT NOT NULL,
                Preis DECIMAL(18,4),
                Zeitpunkt DATETIME DEFAULT CURRENT_TIMESTAMP
            );
        ";
        cmd.ExecuteNonQuery();
    }

   
    public static void VerlaufEintrag(string benutzername, string symbol, decimal preis)
    {
        using var con = new SqliteConnection(ConnectionString);
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Suchverlauf (Benutzername, AktieSymbol, Preis)
            VALUES ($user, $symbol, $preis);
        ";
        cmd.Parameters.AddWithValue("$user", benutzername);
        cmd.Parameters.AddWithValue("$symbol", symbol);
        cmd.Parameters.AddWithValue("$preis", preis);
        cmd.ExecuteNonQuery();
    }


    public static DataTable HoleVerlauf(string benutzername)
    {
        using var con = new SqliteConnection("Data Source=benutzer.db");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
        SELECT AktieSymbol, Preis, Zeitpunkt
        FROM Suchverlauf
        WHERE Benutzername = $user
        ORDER BY Zeitpunkt DESC;
    ";
        cmd.Parameters.AddWithValue("$user", benutzername);

        using var reader = cmd.ExecuteReader();
        var table = new DataTable();
        table.Load(reader); 
        return table;
    }
    public static void VerlaufSpeichern(string symbol, decimal preis)
    {
        using var con = new SqliteConnection("Data Source=benutzer.db");
        con.Open();

        var cmd = con.CreateCommand();
        cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS Suchverlauf (
            ID INTEGER PRIMARY KEY AUTOINCREMENT,
            Symbol TEXT NOT NULL,
            Preis DECIMAL(18,4),
            Zeitpunkt DATETIME DEFAULT CURRENT_TIMESTAMP
        );
    ";
        cmd.ExecuteNonQuery(); // falls Tabelle noch nicht existiert

        var insertCmd = con.CreateCommand();
        insertCmd.CommandText = @"
        INSERT INTO Suchverlauf (Symbol, Preis)
        VALUES ($symbol, $preis);
    ";
        insertCmd.Parameters.AddWithValue("$symbol", symbol);
        insertCmd.Parameters.AddWithValue("$preis", preis);
        insertCmd.ExecuteNonQuery();
    }
}