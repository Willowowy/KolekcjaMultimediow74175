using KolekcjaMultimediow.Models;

namespace KolekcjaMultimediow.Services;

public static class FiltrKolekcji
{
    public static List<Pozycja> Filtruj(IEnumerable<Pozycja> pozycje, string? fraza, TypPozycji? typ, bool tylkoPozyczone)
    {
        var zapytanie = pozycje;

        if (!string.IsNullOrWhiteSpace(fraza))
        {
            var f = fraza.Trim();
            zapytanie = zapytanie.Where(p =>
                p.Tytul.Contains(f, StringComparison.CurrentCultureIgnoreCase) ||
                p.Tworca.Contains(f, StringComparison.CurrentCultureIgnoreCase) ||
                p.Gatunek.Contains(f, StringComparison.CurrentCultureIgnoreCase));
        }

        if (typ is TypPozycji t)
            zapytanie = zapytanie.Where(p => p.Typ == t);

        if (tylkoPozyczone)
            zapytanie = zapytanie.Where(p => p.CzyWypozyczona);

        return zapytanie.ToList();
    }

    public static string Podsumowanie(IReadOnlyCollection<Pozycja> pozycje)
    {
        int filmy = pozycje.Count(p => p.Typ == TypPozycji.Film);
        int muzyka = pozycje.Count(p => p.Typ == TypPozycji.Muzyka);
        int gry = pozycje.Count(p => p.Typ == TypPozycji.Gra);
        int pozyczone = pozycje.Count(p => p.CzyWypozyczona);

        var ocenione = pozycje.Where(p => p.Ocena.HasValue).Select(p => p.Ocena!.Value).ToList();
        string srednia = ocenione.Count > 0 ? ocenione.Average().ToString("0.0") : "-";

        return $"Pozycji: {pozycje.Count}  |  Filmy: {filmy}  Muzyka: {muzyka}  Gry: {gry}  |  " +
               $"Pożyczone: {pozyczone}  |  Średnia ocena: {srednia}";
    }
}
