namespace KolekcjaMultimediow.Models;

public class Pozycja
{
    public int Id { get; set; }
    public string Tytul { get; set; } = "";
    public TypPozycji Typ { get; set; } = TypPozycji.Film;
    public FormatPozycji Format { get; set; } = FormatPozycji.Fizyczny;
    public string Tworca { get; set; } = "";
    public string Gatunek { get; set; } = "";
    public int? RokWydania { get; set; }
    public int? Ocena { get; set; }
    public string Recenzja { get; set; } = "";
    public DateTime DataDodania { get; set; } = DateTime.Today;
    public bool CzyWypozyczona { get; set; }

    public bool MoznaWypozyczyc => Format == FormatPozycji.Fizyczny && !CzyWypozyczona;

    public string OcenaGwiazdki => Ocena is int o ? new string('★', o) + new string('☆', 5 - o) : "-";

    public override string ToString() => $"{Tytul} ({Typ}{(RokWydania is int r ? ", " + r : "")})";
}
