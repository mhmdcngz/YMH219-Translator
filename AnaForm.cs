namespace YMH219_Translator
{
    public partial class AnaForm : Form
    {
        private readonly CeviriServisi _ceviriServisi = new CeviriServisi();
        public AnaForm()
        {
            InitializeComponent();
            DilleriYukle();
        }

        private void DilleriYukle()
        {
            Dil[] diller = Dil.TumDiller();

            cmbKaynak.Items.AddRange(diller);
            cmbHedef.Items.AddRange(diller);

            cmbKaynak.SelectedIndex = 0;
            cmbHedef.SelectedIndex = 1;
        }

        private void btnDegistir_Click(object sender, EventArgs e)
        {
            int geciciIndex = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = geciciIndex;

            if (txtSonuc.Text != "")
            {
                string geciciMetin = txtKaynak.Text;
                txtKaynak.Text = txtSonuc.Text;
                txtSonuc.Text = geciciMetin;
            }
        }

        private async void btnCevir_Click(object sender, EventArgs e)
        {
            Dil kaynakDil = (Dil)cmbKaynak.SelectedItem!;
            Dil hedefDil = (Dil)cmbHedef.SelectedItem!;

            btnCevir.Enabled = false;
            lblDurum.Text = "Çevriliyor";

            txtSonuc.Text = await _ceviriServisi.CevirAsync(txtKaynak.Text, kaynakDil, hedefDil);

            lblDurum.Text = "Hazır";
            btnCevir.Enabled = true;
        }
    }
}
