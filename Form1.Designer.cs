namespace TebakAngka
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblAngka1;
        private System.Windows.Forms.Label lblAngka2;
        private System.Windows.Forms.Label lblAngka3;
        private System.Windows.Forms.Label lblAngka4;
        private System.Windows.Forms.TextBox txtAngka1;
        private System.Windows.Forms.TextBox txtAngka2;
        private System.Windows.Forms.TextBox txtAngka3;
        private System.Windows.Forms.TextBox txtAngka4;
        private System.Windows.Forms.Button btnCek;
        private System.Windows.Forms.Button btnUlang;
        private System.Windows.Forms.Label lblHasil;
        private System.Windows.Forms.Label lblPercobaan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAngka1 = new System.Windows.Forms.Label();
            this.lblAngka2 = new System.Windows.Forms.Label();
            this.lblAngka3 = new System.Windows.Forms.Label();
            this.lblAngka4 = new System.Windows.Forms.Label();
            this.txtAngka1 = new System.Windows.Forms.TextBox();
            this.txtAngka2 = new System.Windows.Forms.TextBox();
            this.txtAngka3 = new System.Windows.Forms.TextBox();
            this.txtAngka4 = new System.Windows.Forms.TextBox();
            this.btnCek = new System.Windows.Forms.Button();
            this.btnUlang = new System.Windows.Forms.Button();
            this.lblHasil = new System.Windows.Forms.Label();
            this.lblPercobaan = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblAngka1
            //
            this.lblAngka1.AutoSize = true;
            this.lblAngka1.Location = new System.Drawing.Point(30, 25);
            this.lblAngka1.Name = "lblAngka1";
            this.lblAngka1.Size = new System.Drawing.Size(48, 15);
            this.lblAngka1.Text = "Angka 1";
            //
            // lblAngka2
            //
            this.lblAngka2.AutoSize = true;
            this.lblAngka2.Location = new System.Drawing.Point(110, 25);
            this.lblAngka2.Name = "lblAngka2";
            this.lblAngka2.Size = new System.Drawing.Size(48, 15);
            this.lblAngka2.Text = "Angka 2";
            //
            // lblAngka3
            //
            this.lblAngka3.AutoSize = true;
            this.lblAngka3.Location = new System.Drawing.Point(190, 25);
            this.lblAngka3.Name = "lblAngka3";
            this.lblAngka3.Size = new System.Drawing.Size(48, 15);
            this.lblAngka3.Text = "Angka 3";
            //
            // lblAngka4
            //
            this.lblAngka4.AutoSize = true;
            this.lblAngka4.Location = new System.Drawing.Point(270, 25);
            this.lblAngka4.Name = "lblAngka4";
            this.lblAngka4.Size = new System.Drawing.Size(48, 15);
            this.lblAngka4.Text = "Angka 4";
            //
            // txtAngka1
            //
            this.txtAngka1.Location = new System.Drawing.Point(30, 45);
            this.txtAngka1.MaxLength = 1;
            this.txtAngka1.Name = "txtAngka1";
            this.txtAngka1.Size = new System.Drawing.Size(50, 23);
            this.txtAngka1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txtAngka2
            //
            this.txtAngka2.Location = new System.Drawing.Point(110, 45);
            this.txtAngka2.MaxLength = 1;
            this.txtAngka2.Name = "txtAngka2";
            this.txtAngka2.Size = new System.Drawing.Size(50, 23);
            this.txtAngka2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txtAngka3
            //
            this.txtAngka3.Location = new System.Drawing.Point(190, 45);
            this.txtAngka3.MaxLength = 1;
            this.txtAngka3.Name = "txtAngka3";
            this.txtAngka3.Size = new System.Drawing.Size(50, 23);
            this.txtAngka3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // txtAngka4
            //
            this.txtAngka4.Location = new System.Drawing.Point(270, 45);
            this.txtAngka4.MaxLength = 1;
            this.txtAngka4.Name = "txtAngka4";
            this.txtAngka4.Size = new System.Drawing.Size(50, 23);
            this.txtAngka4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            //
            // btnCek
            //
            this.btnCek.Location = new System.Drawing.Point(30, 90);
            this.btnCek.Name = "btnCek";
            this.btnCek.Size = new System.Drawing.Size(100, 30);
            this.btnCek.Text = "Cek";
            this.btnCek.Click += new System.EventHandler(this.btnCek_Click);
            //
            // btnUlang
            //
            this.btnUlang.Location = new System.Drawing.Point(140, 90);
            this.btnUlang.Name = "btnUlang";
            this.btnUlang.Size = new System.Drawing.Size(100, 30);
            this.btnUlang.Text = "Main Lagi";
            this.btnUlang.Click += new System.EventHandler(this.btnUlang_Click);
            //
            // lblHasil
            //
            this.lblHasil.AutoSize = true;
            this.lblHasil.Location = new System.Drawing.Point(30, 135);
            this.lblHasil.Name = "lblHasil";
            this.lblHasil.Size = new System.Drawing.Size(200, 15);
            this.lblHasil.Text = "Masukkan 4 angka lalu tekan Cek";
            //
            // lblPercobaan
            //
            this.lblPercobaan.AutoSize = true;
            this.lblPercobaan.Location = new System.Drawing.Point(30, 160);
            this.lblPercobaan.Name = "lblPercobaan";
            this.lblPercobaan.Size = new System.Drawing.Size(100, 15);
            this.lblPercobaan.Text = "Percobaan: 0 / 10";
            //
            // Form1
            //
            this.ClientSize = new System.Drawing.Size(370, 200);
            this.Controls.Add(this.lblAngka1);
            this.Controls.Add(this.lblAngka2);
            this.Controls.Add(this.lblAngka3);
            this.Controls.Add(this.lblAngka4);
            this.Controls.Add(this.txtAngka1);
            this.Controls.Add(this.txtAngka2);
            this.Controls.Add(this.txtAngka3);
            this.Controls.Add(this.txtAngka4);
            this.Controls.Add(this.btnCek);
            this.Controls.Add(this.btnUlang);
            this.Controls.Add(this.lblHasil);
            this.Controls.Add(this.lblPercobaan);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Tebak 4 Angka";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
