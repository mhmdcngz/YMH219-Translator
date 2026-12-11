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
            string metin = txtKaynak.Text.Trim();
            Dil kaynakDil = (Dil)cmbKaynak.SelectedItem!;
            Dil hedefDil = (Dil)cmbHedef.SelectedItem!;

            if(metin == "")
            {
                MessageBox.Show("Lütfen çevrilecek metni yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKaynak.Focus();
                return;
            }

            if (kaynakDil.Kod == hedefDil.Kod)
            {
                MessageBox.Show("Kaynak ve hedef dil aynı olamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnCevir.Enabled = false;
            btnDegistir.Enabled = false;
            lblDurum.Text = "Çevriliyor...";
            txtSonuc.Clear();

            try
            {
                txtSonuc.Text = await _ceviriServisi.CevirAsync(metin, kaynakDil, hedefDil);
                lblDurum.Text = "Çeviri tamamlandı";
            }
            catch(CeviriHatasi hata)
            {
                lblDurum.Text = "Çeviri yapılamadı";
                MessageBox.Show(hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
                btnDegistir.Enabled = true;
            }
        }
    }
}
