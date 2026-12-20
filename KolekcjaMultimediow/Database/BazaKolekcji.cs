using System.Globalization;
using KolekcjaMultimediow.Models;
using Microsoft.Data.Sqlite;

namespace KolekcjaMultimediow.Database;

public class BazaKolekcji
{
    private const string FormatDaty = "yyyy-MM-dd";
    private readonly string _connectionString;

    public BazaKolekcji(string sciezkaPliku = "kolekcja.db")
    {
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = sciezkaPliku,
            ForeignKeys = true
        }.ToString();

        UtworzTabele();
    }

    private SqliteConnection Polacz()
    {
        var polaczenie = new SqliteConnection(_connectionString);
        polaczenie.Open();
        return polaczenie;
    }

    private void UtworzTabele()
    {
        using var polaczenie = Polacz();
        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Pozycje (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                Tytul       TEXT    NOT NULL,
                Typ         INTEGER NOT NULL,
                Format      INTEGER NOT NULL,
                Tworca      TEXT    NOT NULL DEFAULT '',
                Gatunek     TEXT    NOT NULL DEFAULT '',
                RokWydania  INTEGER NULL,
                Ocena       INTEGER NULL CHECK (Ocena BETWEEN 1 AND 5),
                Recenzja    TEXT    NOT NULL DEFAULT '',
                DataDodania TEXT    NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Wypozyczenia (
                Id               INTEGER PRIMARY KEY AUTOINCREMENT,
                PozycjaId        INTEGER NOT NULL REFERENCES Pozycje(Id) ON DELETE CASCADE,
                Osoba            TEXT    NOT NULL,
                DataWypozyczenia TEXT    NOT NULL,
                PlanowanyZwrot   TEXT    NULL,
                DataZwrotu       TEXT    NULL
            );

            CREATE INDEX IF NOT EXISTS IX_Wypozyczenia_PozycjaId ON Wypozyczenia(PozycjaId);
            """;
        cmd.ExecuteNonQuery();
    }

    public List<Pozycja> PobierzPozycje()
    {
        using var polaczenie = Polacz();
        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = """
            SELECT p.Id, p.Tytul, p.Typ, p.Format, p.Tworca, p.Gatunek, p.RokWydania,
                   p.Ocena, p.Recenzja, p.DataDodania,
                   EXISTS (SELECT 1 FROM Wypozyczenia w
                           WHERE w.PozycjaId = p.Id AND w.DataZwrotu IS NULL) AS CzyWypozyczona
            FROM Pozycje p
            ORDER BY p.Tytul COLLATE NOCASE;
            """;

        var wynik = new List<Pozycja>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            wynik.Add(new Pozycja
            {
                Id = r.GetInt32(0),
                Tytul = r.GetString(1),
                Typ = (TypPozycji)r.GetInt32(2),
                Format = (FormatPozycji)r.GetInt32(3),
                Tworca = r.GetString(4),
                Gatunek = r.GetString(5),
                RokWydania = r.IsDBNull(6) ? null : r.GetInt32(6),
                Ocena = r.IsDBNull(7) ? null : r.GetInt32(7),
                Recenzja = r.GetString(8),
                DataDodania = CzytajDate(r.GetString(9)),
                CzyWypozyczona = r.GetInt32(10) == 1
            });
        }
        return wynik;
    }

    public int DodajPozycje(Pozycja p)
    {
        using var polaczenie = Polacz();
        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Pozycje (Tytul, Typ, Format, Tworca, Gatunek, RokWydania, Ocena, Recenzja, DataDodania)
            VALUES ($tytul, $typ, $format, $tworca, $gatunek, $rok, $ocena, $recenzja, $data);
            SELECT last_insert_rowid();
            """;
        UstawParametryPozycji(cmd, p);
        cmd.Parameters.AddWithValue("$data", p.DataDodania.ToString(FormatDaty, CultureInfo.InvariantCulture));
        p.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return p.Id;
    }

    public void AktualizujPozycje(Pozycja p)
    {
        using var polaczenie = Polacz();
        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = """
            UPDATE Pozycje SET
                Tytul = $tytul, Typ = $typ, Format = $format, Tworca = $tworca, Gatunek = $gatunek,
                RokWydania = $rok, Ocena = $ocena, Recenzja = $recenzja
            WHERE Id = $id;
            """;
        UstawParametryPozycji(cmd, p);
        cmd.Parameters.AddWithValue("$id", p.Id);
        cmd.ExecuteNonQuery();
    }

    public void UsunPozycje(int id)
    {
        using var polaczenie = Polacz();
        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = "DELETE FROM Pozycje WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    private static void UstawParametryPozycji(SqliteCommand cmd, Pozycja p)
    {
        cmd.Parameters.AddWithValue("$tytul", p.Tytul.Trim());
        cmd.Parameters.AddWithValue("$typ", (int)p.Typ);
        cmd.Parameters.AddWithValue("$format", (int)p.Format);
        cmd.Parameters.AddWithValue("$tworca", p.Tworca.Trim());
        cmd.Parameters.AddWithValue("$gatunek", p.Gatunek.Trim());
        cmd.Parameters.AddWithValue("$rok", (object?)p.RokWydania ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$ocena", (object?)p.Ocena ?? DBNull.Value);
        cmd.Parameters.AddWithValue("$recenzja", p.Recenzja.Trim());
    }

    public List<Wypozyczenie> PobierzWypozyczenia(bool tylkoAktywne)
    {
        using var polaczenie = Polacz();
        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = $"""
            SELECT w.Id, w.PozycjaId, p.Tytul, w.Osoba, w.DataWypozyczenia, w.PlanowanyZwrot, w.DataZwrotu
            FROM Wypozyczenia w
            JOIN Pozycje p ON p.Id = w.PozycjaId
            {(tylkoAktywne ? "WHERE w.DataZwrotu IS NULL" : "")}
            ORDER BY w.DataZwrotu IS NOT NULL, w.DataWypozyczenia DESC, w.Id DESC;
            """;

        var wynik = new List<Wypozyczenie>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            wynik.Add(new Wypozyczenie
            {
                Id = r.GetInt32(0),
                PozycjaId = r.GetInt32(1),
                TytulPozycji = r.GetString(2),
                Osoba = r.GetString(3),
                DataWypozyczenia = CzytajDate(r.GetString(4)),
                PlanowanyZwrot = r.IsDBNull(5) ? null : CzytajDate(r.GetString(5)),
                DataZwrotu = r.IsDBNull(6) ? null : CzytajDate(r.GetString(6))
            });
        }
        return wynik;
    }

    public void DodajWypozyczenie(Wypozyczenie w)
    {
        using var polaczenie = Polacz();
        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Wypozyczenia (PozycjaId, Osoba, DataWypozyczenia, PlanowanyZwrot)
            VALUES ($pozycja, $osoba, $data, $plan);
            """;
        cmd.Parameters.AddWithValue("$pozycja", w.PozycjaId);
        cmd.Parameters.AddWithValue("$osoba", w.Osoba.Trim());
        cmd.Parameters.AddWithValue("$data", w.DataWypozyczenia.ToString(FormatDaty, CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$plan",
            w.PlanowanyZwrot is DateTime p ? p.ToString(FormatDaty, CultureInfo.InvariantCulture) : DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void OznaczZwrot(int wypozyczenieId, DateTime dataZwrotu)
    {
        using var polaczenie = Polacz();
        using var cmd = polaczenie.CreateCommand();
        cmd.CommandText = "UPDATE Wypozyczenia SET DataZwrotu = $data WHERE Id = $id AND DataZwrotu IS NULL;";
        cmd.Parameters.AddWithValue("$data", dataZwrotu.ToString(FormatDaty, CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$id", wypozyczenieId);
        cmd.ExecuteNonQuery();
    }

    private static DateTime CzytajDate(string tekst) =>
        DateTime.ParseExact(tekst, FormatDaty, CultureInfo.InvariantCulture);
}
