namespace WFA25092901;

public partial class FrmOsztok : Form
{
    public FrmOsztok()
    {
        InitializeComponent();
        btnOsztok.Click += BtnOsztokClick;
    }

    private void BtnOsztokClick(object? sender, EventArgs e)
    {
        lsbxOsztok.Items.Clear();

        if (!int.TryParse(txtSzam.Text, out int szam))
        {
            _ = MessageBox.Show(
                caption: "HIBA!",
                text: "nem megfelelõ számformátum!",
                icon: MessageBoxIcon.Error,
                buttons: MessageBoxButtons.OK);

            txtSzam.Text = string.Empty;
            txtSzam.Focus();

            return;
        }

        if (szam <= 0) return;

        lsbxOsztok.Items.Add(1);

        if (szam == 1) return;

        for (int i = 2; i <= szam / 2; i++)
            if (szam % i == 0) lsbxOsztok.Items.Add(i);

        lsbxOsztok.Items.Add(szam);
    }
}
