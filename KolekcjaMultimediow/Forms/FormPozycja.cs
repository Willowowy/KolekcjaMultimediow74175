using KolekcjaMultimediow.Models;
using KolekcjaMultimediow.Services;

namespace KolekcjaMultimediow.Forms;

public class FormPozycja : Form
{
    private readonly TextBox _txtTytul = new() { Width = 300 };
    private readonly ComboBox _cmbTyp = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cmbFormat = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtTworca = new() { Width = 300 };
    private readonly TextBox _txtGatunek = new() { Width = 300 };
    private readonly CheckBox _chkRok = new() { Text = "podaj", AutoSize = true };
    private readonly NumericUpDown _numRok = new() { Width = 80 };
    private readonly CheckBox _chkOcena = new() { Text = "oceń", AutoSize = true };
    private readonly NumericUpDown _numOcena = new() { Width = 80, Minimum = 1, Maximum = 5, Value = 3 };
    private readonly TextBox _txtRecenzja = new() { Width = 300, Height = 110, Multiline = true, ScrollBars = ScrollBars.Vertical };

    public Pozycja Pozycja { get; }

    public FormPozycja(Pozycja? istniejaca = null)
    {
        Pozycja = istniejaca ?? new Pozycja();

        Text = istniejaca is null ? "Nowa pozycja" : "Edycja pozycji";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);

        _cmbTyp.Items.AddRange(Enum.GetNames<TypPozycji>());
        _cmbFormat.Items.AddRange(Enum.GetNames<FormatPozycji>());
        _numRok.Minimum = WalidatorDanych.MinimalnyRok;
        _numRok.Maximum = DateTime.Today.Year + 1;
        _numRok.Value = DateTime.Today.Year;

        _chkRok.CheckedChanged += (_, _) => _numRok.Enabled = _chkRok.Checked;
        _chkOcena.CheckedChanged += (_, _) => _numOcena.Enabled = _chkOcena.Checked;

        ZbudujUklad();
        WczytajDane();
    }

    private void ZbudujUklad()
    {
        var tabela = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Fill };

        void Wiersz(string etykieta, Control kontrolka)
        {
            tabela.Controls.Add(new Label { Text = etykieta, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 6, 12, 3) });
            tabela.Controls.Add(kontrolka);
        }

        Control Para(Control a, Control b)
        {
            var panel = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = Padding.Empty };
            b.Margin = new Padding(8, 5, 3, 3);
            panel.Controls.Add(a);
            panel.Controls.Add(b);
            return panel;
        }

        Wiersz("Tytuł *", _txtTytul);
        Wiersz("Typ", _cmbTyp);
        Wiersz("Format", _cmbFormat);
        Wiersz("Twórca", _txtTworca);
        Wiersz("Gatunek", _txtGatunek);
        Wiersz("Rok wydania", Para(_numRok, _chkRok));
        Wiersz("Ocena (1-5)", Para(_numOcena, _chkOcena));
        Wiersz("Recenzja", _txtRecenzja);

        var btnZapisz = new Button { Text = "Zapisz", AutoSize = true, MinimumSize = new Size(90, 0) };
        var btnAnuluj = new Button { Text = "Anuluj", AutoSize = true, MinimumSize = new Size(90, 0), DialogResult = DialogResult.Cancel };
        btnZapisz.Click += (_, _) => Zapisz();
        AcceptButton = btnZapisz;
        CancelButton = btnAnuluj;

        var przyciski = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Anchor = AnchorStyles.Right, Margin = new Padding(0, 8, 0, 0) };
        przyciski.Controls.Add(btnAnuluj);
        przyciski.Controls.Add(btnZapisz);
        tabela.Controls.Add(new Label());
        tabela.Controls.Add(przyciski);

        Controls.Add(tabela);
    }

    private void WczytajDane()
    {
        _txtTytul.Text = Pozycja.Tytul;
        _cmbTyp.SelectedIndex = (int)Pozycja.Typ;
        _cmbFormat.SelectedIndex = (int)Pozycja.Format;
        _txtTworca.Text = Pozycja.Tworca;
        _txtGatunek.Text = Pozycja.Gatunek;

        _chkRok.Checked = Pozycja.RokWydania.HasValue;
        _numRok.Enabled = _chkRok.Checked;
        if (Pozycja.RokWydania is int rok)
            _numRok.Value = Math.Clamp(rok, (int)_numRok.Minimum, (int)_numRok.Maximum);

        _chkOcena.Checked = Pozycja.Ocena.HasValue;
        _numOcena.Enabled = _chkOcena.Checked;
        if (Pozycja.Ocena is int ocena)
            _numOcena.Value = ocena;

        _txtRecenzja.Text = Pozycja.Recenzja;

        _cmbFormat.Enabled = !Pozycja.CzyWypozyczona;
    }

    private void Zapisz()
    {
        var kandydat = new Pozycja
        {
            Id = Pozycja.Id,
            Tytul = _txtTytul.Text,
            Typ = (TypPozycji)_cmbTyp.SelectedIndex,
            Format = (FormatPozycji)_cmbFormat.SelectedIndex,
            Tworca = _txtTworca.Text,
            Gatunek = _txtGatunek.Text,
            RokWydania = _chkRok.Checked ? (int)_numRok.Value : null,
            Ocena = _chkOcena.Checked ? (int)_numOcena.Value : null,
            Recenzja = _txtRecenzja.Text,
            DataDodania = Pozycja.DataDodania,
            CzyWypozyczona = Pozycja.CzyWypozyczona
        };

        var bledy = WalidatorDanych.SprawdzPozycje(kandydat, DateTime.Today);
        if (bledy.Count > 0)
        {
            MessageBox.Show(this, string.Join(Environment.NewLine, bledy), "Popraw dane",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Pozycja.Tytul = kandydat.Tytul.Trim();
        Pozycja.Typ = kandydat.Typ;
        Pozycja.Format = kandydat.Format;
        Pozycja.Tworca = kandydat.Tworca.Trim();
        Pozycja.Gatunek = kandydat.Gatunek.Trim();
        Pozycja.RokWydania = kandydat.RokWydania;
        Pozycja.Ocena = kandydat.Ocena;
        Pozycja.Recenzja = kandydat.Recenzja.Trim();

        DialogResult = DialogResult.OK;
        Close();
    }
}
