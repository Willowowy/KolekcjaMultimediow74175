using KolekcjaMultimediow.Database;
using KolekcjaMultimediow.Models;
using KolekcjaMultimediow.Services;

namespace KolekcjaMultimediow.Forms;

public class FormGlowny : Form
{
    private readonly BazaKolekcji _baza;
    private List<Pozycja> _pozycje = new();

    private readonly TextBox _txtSzukaj = new() { Width = 220, PlaceholderText = "Szukaj (tytuł, twórca, gatunek)" };
    private readonly ComboBox _cmbTyp = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox _chkTylkoPozyczone = new() { Text = "tylko pożyczone", AutoSize = true };
    private readonly DataGridView _gridPozycje = UtworzSiatke();
    private readonly TextBox _txtPodgladRecenzji = new()
    {
        Dock = DockStyle.Bottom, Height = 70, Multiline = true, ReadOnly = true,
        ScrollBars = ScrollBars.Vertical, PlaceholderText = "Recenzja zaznaczonej pozycji"
    };

    private readonly CheckBox _chkHistoria = new() { Text = "pokaż także zwrócone (historia)", AutoSize = true };
    private readonly DataGridView _gridWypozyczenia = UtworzSiatke();

    private readonly ToolStripStatusLabel _lblStatus = new();

    public FormGlowny()
    {
        _baza = new BazaKolekcji(Path.Combine(AppContext.BaseDirectory, "kolekcja.db"));

        Text = "Menedżer kolekcji multimediów";
        ClientSize = new Size(1000, 600);
        MinimumSize = new Size(800, 450);
        StartPosition = FormStartPosition.CenterScreen;

        var zakladki = new TabControl { Dock = DockStyle.Fill };
        zakladki.TabPages.Add(ZbudujZakladkeKolekcji());
        zakladki.TabPages.Add(ZbudujZakladkeWypozyczen());

        var pasekStatusu = new StatusStrip();
        pasekStatusu.Items.Add(_lblStatus);

        Controls.Add(zakladki);
        Controls.Add(pasekStatusu);

        Load += (_, _) => OdswiezWszystko();
    }

    private static DataGridView UtworzSiatke() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        RowHeadersVisible = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = SystemColors.Window
    };

    private TabPage ZbudujZakladkeKolekcji()
    {
        var strona = new TabPage("Kolekcja");

        _cmbTyp.Items.Add("Wszystkie");
        _cmbTyp.Items.AddRange(Enum.GetNames<TypPozycji>());
        _cmbTyp.SelectedIndex = 0;

        _txtSzukaj.TextChanged += (_, _) => PokazPozycje();
        _cmbTyp.SelectedIndexChanged += (_, _) => PokazPozycje();
        _chkTylkoPozyczone.CheckedChanged += (_, _) => PokazPozycje();

        var btnDodaj = new Button { Text = "Dodaj", AutoSize = true };
        var btnEdytuj = new Button { Text = "Edytuj", AutoSize = true };
        var btnUsun = new Button { Text = "Usuń", AutoSize = true };
        var btnPozycz = new Button { Text = "Pożycz znajomemu", AutoSize = true };
        btnDodaj.Click += (_, _) => DodajPozycje();
        btnEdytuj.Click += (_, _) => EdytujPozycje();
        btnUsun.Click += (_, _) => UsunPozycje();
        btnPozycz.Click += (_, _) => PozyczPozycje();

        var pasek = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4), WrapContents = true };
        pasek.Controls.AddRange(new Control[] { _txtSzukaj, _cmbTyp, _chkTylkoPozyczone, btnDodaj, btnEdytuj, btnUsun, btnPozycz });
        _chkTylkoPozyczone.Margin = new Padding(8, 6, 16, 3);

        _gridPozycje.Columns.Add("Tytul", "Tytuł");
        _gridPozycje.Columns.Add("Typ", "Typ");
        _gridPozycje.Columns.Add("Format", "Format");
        _gridPozycje.Columns.Add("Tworca", "Twórca");
        _gridPozycje.Columns.Add("Gatunek", "Gatunek");
        _gridPozycje.Columns.Add("Rok", "Rok");
        _gridPozycje.Columns.Add("Ocena", "Ocena");
        _gridPozycje.Columns.Add("Status", "Status");
        _gridPozycje.Columns["Tytul"]!.FillWeight = 220;
        _gridPozycje.Columns["Tworca"]!.FillWeight = 150;
        _gridPozycje.Columns["Rok"]!.FillWeight = 60;

        _gridPozycje.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) EdytujPozycje(); };
        _gridPozycje.SelectionChanged += (_, _) => PokazRecenzje();

        strona.Controls.Add(_gridPozycje);
        strona.Controls.Add(_txtPodgladRecenzji);
        strona.Controls.Add(pasek);
        return strona;
    }

    private TabPage ZbudujZakladkeWypozyczen()
    {
        var strona = new TabPage("Wypożyczenia");

        var btnZwrot = new Button { Text = "Oznacz zwrot", AutoSize = true };
        btnZwrot.Click += (_, _) => OznaczZwrot();
        _chkHistoria.CheckedChanged += (_, _) => PokazWypozyczenia();
        _chkHistoria.Margin = new Padding(12, 6, 3, 3);

        var pasek = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(4) };
        pasek.Controls.Add(btnZwrot);
        pasek.Controls.Add(_chkHistoria);

        _gridWypozyczenia.Columns.Add("Tytul", "Pozycja");
        _gridWypozyczenia.Columns.Add("Osoba", "Komu");
        _gridWypozyczenia.Columns.Add("Od", "Pożyczono");
        _gridWypozyczenia.Columns.Add("Plan", "Planowany zwrot");
        _gridWypozyczenia.Columns.Add("Zwrot", "Zwrócono");
        _gridWypozyczenia.Columns.Add("Status", "Status");
        _gridWypozyczenia.Columns["Tytul"]!.FillWeight = 200;

        strona.Controls.Add(_gridWypozyczenia);
        strona.Controls.Add(pasek);
        return strona;
    }

    private void OdswiezWszystko()
    {
        try
        {
            _pozycje = _baza.PobierzPozycje();
            PokazPozycje();
            PokazWypozyczenia();
        }
        catch (Exception ex)
        {
            PokazBlad("Nie udało się odczytać bazy danych.", ex);
        }
    }

    private void PokazPozycje()
    {
        int? zaznaczoneId = ZaznaczonaPozycja()?.Id;
        TypPozycji? typ = _cmbTyp.SelectedIndex > 0 ? (TypPozycji)(_cmbTyp.SelectedIndex - 1) : null;
        var widoczne = FiltrKolekcji.Filtruj(_pozycje, _txtSzukaj.Text, typ, _chkTylkoPozyczone.Checked);

        _gridPozycje.Rows.Clear();
        foreach (var p in widoczne)
        {
            string status = p.CzyWypozyczona ? "Pożyczona" : p.Format == FormatPozycji.Cyfrowy ? "Cyfrowa" : "Na półce";
            int i = _gridPozycje.Rows.Add(p.Tytul, p.Typ, p.Format, p.Tworca, p.Gatunek,
                p.RokWydania?.ToString() ?? "", p.OcenaGwiazdki, status);
            _gridPozycje.Rows[i].Tag = p;
            if (p.CzyWypozyczona)
                _gridPozycje.Rows[i].DefaultCellStyle.ForeColor = Color.DarkOrange;
            if (p.Id == zaznaczoneId)
                _gridPozycje.Rows[i].Selected = true;
        }

        PokazRecenzje();
        _lblStatus.Text = FiltrKolekcji.Podsumowanie(_pozycje);
    }

    private void PokazWypozyczenia()
    {
        var dzis = DateTime.Today;
        var lista = _baza.PobierzWypozyczenia(tylkoAktywne: !_chkHistoria.Checked);

        _gridWypozyczenia.Rows.Clear();
        foreach (var w in lista)
        {
            int i = _gridWypozyczenia.Rows.Add(w.TytulPozycji, w.Osoba,
                w.DataWypozyczenia.ToShortDateString(),
                w.PlanowanyZwrot?.ToShortDateString() ?? "-",
                w.DataZwrotu?.ToShortDateString() ?? "",
                w.Status(dzis));
            _gridWypozyczenia.Rows[i].Tag = w;

            if (w.CzyPoTerminie(dzis))
                _gridWypozyczenia.Rows[i].DefaultCellStyle.ForeColor = Color.Firebrick;
            else if (!w.CzyAktywne)
                _gridWypozyczenia.Rows[i].DefaultCellStyle.ForeColor = Color.Gray;
        }
    }

    private void PokazRecenzje()
    {
        var p = ZaznaczonaPozycja();
        _txtPodgladRecenzji.Text = p is null ? "" : p.Recenzja.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
    }

    private Pozycja? ZaznaczonaPozycja() =>
        _gridPozycje.SelectedRows.Count > 0 ? _gridPozycje.SelectedRows[0].Tag as Pozycja : null;

    private Wypozyczenie? ZaznaczoneWypozyczenie() =>
        _gridWypozyczenia.SelectedRows.Count > 0 ? _gridWypozyczenia.SelectedRows[0].Tag as Wypozyczenie : null;

    private void DodajPozycje()
    {
        using var okno = new FormPozycja();
        if (okno.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _baza.DodajPozycje(okno.Pozycja);
            OdswiezWszystko();
        }
        catch (Exception ex) { PokazBlad("Nie udało się dodać pozycji.", ex); }
    }

    private void EdytujPozycje()
    {
        var p = ZaznaczonaPozycja();
        if (p is null) { Info("Zaznacz pozycję do edycji."); return; }

        using var okno = new FormPozycja(p);
        if (okno.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _baza.AktualizujPozycje(okno.Pozycja);
            OdswiezWszystko();
        }
        catch (Exception ex) { PokazBlad("Nie udało się zapisać zmian.", ex); }
    }

    private void UsunPozycje()
    {
        var p = ZaznaczonaPozycja();
        if (p is null) { Info("Zaznacz pozycję do usunięcia."); return; }
        if (p.CzyWypozyczona) { Info("Nie można usunąć pozycji, która jest pożyczona. Najpierw oznacz zwrot."); return; }

        var odp = MessageBox.Show(this, $"Czy na pewno usunąć {p.Tytul}?", "Potwierdź",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (odp != DialogResult.Yes) return;

        try
        {
            _baza.UsunPozycje(p.Id);
            OdswiezWszystko();
        }
        catch (Exception ex) { PokazBlad("Nie udało się usunąć pozycji.", ex); }
    }

    private void PozyczPozycje()
    {
        var p = ZaznaczonaPozycja();
        if (p is null) { Info("Zaznacz pozycję, którą chcesz pożyczyć."); return; }
        if (!p.MoznaWypozyczyc)
        {
            Info(p.CzyWypozyczona ? "Ta pozycja jest już pożyczona." : "Pozycji cyfrowej nie można pożyczyć.");
            return;
        }

        var znaneOsoby = _baza.PobierzWypozyczenia(tylkoAktywne: false).Select(w => w.Osoba);
        using var okno = new FormWypozyczenie(p, znaneOsoby);
        if (okno.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _baza.DodajWypozyczenie(okno.Wypozyczenie);
            OdswiezWszystko();
        }
        catch (Exception ex) { PokazBlad("Nie udało się zapisać wypożyczenia.", ex); }
    }

    private void OznaczZwrot()
    {
        var w = ZaznaczoneWypozyczenie();
        if (w is null) { Info("Zaznacz wypożyczenie."); return; }
        if (!w.CzyAktywne) { Info("Ta pozycja została już zwrócona."); return; }

        var odp = MessageBox.Show(this, $"Oznaczyć {w.TytulPozycji} jako zwrócone?", "Zwrot",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (odp != DialogResult.Yes) return;

        try
        {
            _baza.OznaczZwrot(w.Id, DateTime.Today);
            OdswiezWszystko();
        }
        catch (Exception ex) { PokazBlad("Nie udało się zapisać zwrotu.", ex); }
    }

    private void Info(string tekst) =>
        MessageBox.Show(this, tekst, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void PokazBlad(string tekst, Exception ex) =>
        MessageBox.Show(this, tekst + Environment.NewLine + Environment.NewLine + ex.Message, "Błąd",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
