namespace KolekcjaMultimediow.Models;

public class Wypozyczenie
{
    public int Id { get; set; }
    public int PozycjaId { get; set; }

    public string TytulPozycji { get; set; } = "";

    public string Osoba { get; set; } = "";
    public DateTime DataWypozyczenia { get; set; } = DateTime.Today;
    public DateTime? PlanowanyZwrot { get; set; }
    public DateTime? DataZwrotu { get; set; }

    public bool CzyAktywne => DataZwrotu is null;

    public bool CzyPoTerminie(DateTime dzis) =>
        CzyAktywne && PlanowanyZwrot is DateTime p && p.Date < dzis.Date;

    public string Status(DateTime dzis) =>
        !CzyAktywne ? "Zwrócono" : CzyPoTerminie(dzis) ? "PO TERMINIE" : "Pożyczona";
}
