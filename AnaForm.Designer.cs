namespace YMH219_Translator
{
    partial class AnaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblKaynak = new Label();
            cmbKaynak = new ComboBox();
            btnDegistir = new Button();
            lblHedef = new Label();
            cmbHedef = new ComboBox();
            txtKaynak = new TextBox();
            txtSonuc = new TextBox();
            btnCevir = new Button();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // lblKaynak
            // 
            lblKaynak.AutoSize = true;
            lblKaynak.Location = new Point(20, 20);
            lblKaynak.Name = "lblKaynak";
            lblKaynak.Size = new Size(64, 15);
            lblKaynak.TabIndex = 0;
            lblKaynak.Text = "Kaynak dil:";
            // 
            // cmbKaynak
            // 
            cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKaynak.FormattingEnabled = true;
            cmbKaynak.Location = new Point(20, 42);
            cmbKaynak.Name = "cmbKaynak";
            cmbKaynak.Size = new Size(300, 23);
            cmbKaynak.TabIndex = 1;
            // 
            // btnDegistir
            // 
            btnDegistir.Location = new Point(372, 41);
            btnDegistir.Name = "btnDegistir";
            btnDegistir.Size = new Size(40, 25);
            btnDegistir.TabIndex = 2;
            btnDegistir.Text = "⇄";
            btnDegistir.UseVisualStyleBackColor = true;
            btnDegistir.Click += btnDegistir_Click;
            // 
            // lblHedef
            // 
            lblHedef.AutoSize = true;
            lblHedef.Location = new Point(414, 20);
            lblHedef.Name = "lblHedef";
            lblHedef.Size = new Size(58, 15);
            lblHedef.TabIndex = 3;
            lblHedef.Text = "Hedef dil:";
            // 
            // cmbHedef
            // 
            cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHedef.FormattingEnabled = true;
            cmbHedef.Location = new Point(414, 42);
            cmbHedef.Name = "cmbHedef";
            cmbHedef.Size = new Size(300, 23);
            cmbHedef.TabIndex = 4;
            // 
            // txtKaynak
            // 
            txtKaynak.Location = new Point(20, 80);
            txtKaynak.MaxLength = 500;
            txtKaynak.Multiline = true;
            txtKaynak.Name = "txtKaynak";
            txtKaynak.ScrollBars = ScrollBars.Vertical;
            txtKaynak.Size = new Size(350, 250);
            txtKaynak.TabIndex = 5;
            // 
            // txtSonuc
            // 
            txtSonuc.Location = new Point(414, 80);
            txtSonuc.Multiline = true;
            txtSonuc.Name = "txtSonuc";
            txtSonuc.ReadOnly = true;
            txtSonuc.ScrollBars = ScrollBars.Vertical;
            txtSonuc.Size = new Size(350, 250);
            txtSonuc.TabIndex = 6;
            // 
            // btnCevir
            // 
            btnCevir.Location = new Point(332, 345);
            btnCevir.Name = "btnCevir";
            btnCevir.Size = new Size(120, 35);
            btnCevir.TabIndex = 7;
            btnCevir.Text = "Çevir";
            btnCevir.UseVisualStyleBackColor = true;
            btnCevir.Click += btnCevir_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(20, 385);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(34, 15);
            lblDurum.TabIndex = 8;
            lblDurum.Text = "Hazır";
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 411);
            Controls.Add(lblDurum);
            Controls.Add(btnCevir);
            Controls.Add(txtSonuc);
            Controls.Add(txtKaynak);
            Controls.Add(cmbHedef);
            Controls.Add(lblHedef);
            Controls.Add(btnDegistir);
            Controls.Add(cmbKaynak);
            Controls.Add(lblKaynak);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Çeviri Uygulaması";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKaynak;
        private ComboBox cmbKaynak;
        private Button btnDegistir;
        private Label lblHedef;
        private ComboBox cmbHedef;
        private TextBox txtKaynak;
        private TextBox txtSonuc;
        private Button btnCevir;
        private Label lblDurum;
    }
}
