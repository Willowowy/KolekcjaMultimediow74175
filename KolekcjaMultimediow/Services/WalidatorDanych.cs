using KolekcjaMultimediow.Models;

namespace KolekcjaMultimediow.Services;

public static class WalidatorDanych
{
    public const int MinimalnyRok = 1880;

    public static List<string> SprawdzPozycje(Pozycja p, DateTime dzis)
    {
        var bledy = new List<string>();

        if (string.IsNullOrWhiteSpace(p.Tytul))
            bledy.Add("Tytuł nie może być pusty.");
        else if (p.Tytul.Trim().Length > 200)
            bledy.Add("Tytuł może mieć najwyżej 200 znaków.");

        if (p.RokWydania is int rok && (rok < MinimalnyRok || rok > dzis.Year + 1))
            bledy.Add($"Rok wydania musi mieścić się w przedziale {MinimalnyRok}-{dzis.Year + 1}.");

        if (p.Ocena is int ocena && (ocena < 1 || ocena > 5))
            bledy.Add("Ocena musi być w skali 1-5.");

        if (p.Recenzja.Length > 2000)
            bledy.Add("Recenzja może mieć najwyżej 2000 znaków.");

        return bledy;
    }

    public static List<string> SprawdzWypozyczenie(Pozycja pozycja, Wypozyczenie w, DateTime dzis)
    {
        var bledy = new List<string>();

        if (pozycja.Format != FormatPozycji.Fizyczny)
            bledy.Add("Można pożyczać tylko egzemplarze fizyczne.");
        if (pozycja.CzyWypozyczona)
            bledy.Add("Ta pozycja jest już pożyczona.");
        if (string.IsNullOrWhiteSpace(w.Osoba))
            bledy.Add("Podaj, komu pożyczasz pozycję.");
        if (w.DataWypozyczenia.Date > dzis.Date)
            bledy.Add("Data wypożyczenia nie może być z przyszłości.");
        if (w.PlanowanyZwrot is DateTime plan && plan.Date < w.DataWypozyczenia.Date)
            bledy.Add("Planowany zwrot nie może być wcześniejszy niż data wypożyczenia.");

        return bledy;
    }
}
