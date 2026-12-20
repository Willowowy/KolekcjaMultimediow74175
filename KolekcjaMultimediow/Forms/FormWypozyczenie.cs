using KolekcjaMultimediow.Models;
using KolekcjaMultimediow.Services;

namespace KolekcjaMultimediow.Forms;

public class FormWypozyczenie : Form
{
    private readonly Pozycja _pozycja;
    private readonly TextBox _txtOsoba = new() { Width = 220 };
    private readonly DateTimePicker _dtpData = new() { Width = 220, Format = DateTimePickerFormat.Short };
    private readonly CheckBox _chkPlan = new() { Text = "ustal termin zwrotu", AutoSize = true, Checked = true };
    private readonly DateTimePicker _dtpPlan = new() { Width = 220, Format = DateTimePickerFormat.Short };

    public Wypozyczenie Wypozyczenie { get; private set; } = new();

    public FormWypozyczenie(Pozycja pozycja, IEnumerable<string> znaneOsoby)
    {
        _pozycja = pozycja;

        Text = "Pożycz: " + pozycja.Tytul;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(12);

        _txtOsoba.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        _txtOsoba.AutoCompleteSource = AutoCompleteSource.CustomSource;
        _txtOsoba.AutoCompleteCustomSource.AddRange(znaneOsoby.Distinct().ToArray());

        _dtpData.Value = DateTime.Today;
        _dtpData.MaxDate = DateTime.Today;
        _dtpPlan.Value = DateTime.Today.AddDays(14);
        _chkPlan.CheckedChanged += (_, _) => _dtpPlan.Enabled = _chkPlan.Checked;

        var tabela = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Dock = DockStyle.Fill };
        void Wiersz(string etykieta, Control kontrolka)
        {
            tabela.Controls.Add(new Label { Text = etykieta, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(3, 6, 12, 3) });
            tabela.Controls.Add(kontrolka);
        }

        Wiersz("Komu *", _txtOsoba);
        Wiersz("Data wypożyczenia", _dtpData);
        Wiersz("", _chkPlan);
        Wiersz("Planowany zwrot", _dtpPlan);

        var btnOk = new Button { Text = "Pożycz", AutoSize = true, MinimumSize = new Size(90, 0) };
        var btnAnuluj = new Button { Text = "Anuluj", AutoSize = true, MinimumSize = new Size(90, 0), DialogResult = DialogResult.Cancel };
        btnOk.Click += (_, _) => Zatwierdz();
        AcceptButton = btnOk;
        CancelButton = btnAnuluj;

        var przyciski = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Anchor = AnchorStyles.Right, Margin = new Padding(0, 8, 0, 0) };
        przyciski.Controls.Add(btnAnuluj);
        przyciski.Controls.Add(btnOk);
        tabela.Controls.Add(new Label());
        tabela.Controls.Add(przyciski);

        Controls.Add(tabela);
    }

    private void Zatwierdz()
    {
        var w = new Wypozyczenie
        {
            PozycjaId = _pozycja.Id,
            TytulPozycji = _pozycja.Tytul,
            Osoba = _txtOsoba.Text.Trim(),
            DataWypozyczenia = _dtpData.Value.Date,
            PlanowanyZwrot = _chkPlan.Checked ? _dtpPlan.Value.Date : null
        };

        var bledy = WalidatorDanych.SprawdzWypozyczenie(_pozycja, w, DateTime.Today);
        if (bledy.Count > 0)
        {
            MessageBox.Show(this, string.Join(Environment.NewLine, bledy), "Popraw dane",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Wypozyczenie = w;
        DialogResult = DialogResult.OK;
        Close();
    }
}
