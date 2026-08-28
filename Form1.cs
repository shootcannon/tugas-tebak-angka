using System;
using System.Windows.Forms;

namespace TebakAngka
{
    public partial class Form1 : Form
    {
        int[] rahasia = new int[4];
        int percobaan = 0;
        int maks = 10;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MulaiGame();
        }

        private void MulaiGame()
        {
            for (int i = 0; i < 4; i++)
            {
                int angka = rnd.Next(1, 10);
                bool kembar = true;

                while (kembar)
                {
                    kembar = false;

                    for (int j = 0; j < i; j++)
                    {
                        if (rahasia[j] == angka)
                        {
                            kembar = true;
                        }
                    }

                    if (kembar)
                    {
                        angka = rnd.Next(1, 10);
                    }
                }

                rahasia[i] = angka;
            }

            percobaan = 0;

            txtAngka1.Text = "";
            txtAngka2.Text = "";
            txtAngka3.Text = "";
            txtAngka4.Text = "";

            lblHasil.Text = "Masukkan 4 angka (1-9) lalu tekan Cek";
            lblPercobaan.Text = "Percobaan: 0 / " + maks;
            btnCek.Enabled = true;
            txtAngka1.Focus();
        }

        private void btnCek_Click(object sender, EventArgs e)
        {
            if (txtAngka1.Text == "" || txtAngka2.Text == "" || txtAngka3.Text == "" || txtAngka4.Text == "")
            {
                MessageBox.Show("Semua kotak harus diisi!", "Salah Isi");
                return;
            }

            int a1;
            int a2;
            int a3;
            int a4;

            try
            {
                a1 = Convert.ToInt32(txtAngka1.Text);
                a2 = Convert.ToInt32(txtAngka2.Text);
                a3 = Convert.ToInt32(txtAngka3.Text);
                a4 = Convert.ToInt32(txtAngka4.Text);
            }
            catch
            {
                MessageBox.Show("Isinya harus angka!", "Salah Isi");
                return;
            }

            if (a1 < 1 || a1 > 9 || a2 < 1 || a2 > 9 || a3 < 1 || a3 > 9 || a4 < 1 || a4 > 9)
            {
                MessageBox.Show("Angka harus 1 sampai 9!", "Salah Isi");
                return;
            }

            int[] tebakan = new int[4];
            tebakan[0] = a1;
            tebakan[1] = a2;
            tebakan[2] = a3;
            tebakan[3] = a4;

            for (int i = 0; i < 4; i++)
            {
                for (int j = i + 1; j < 4; j++)
                {
                    if (tebakan[i] == tebakan[j])
                    {
                        MessageBox.Show("Angka tidak boleh kembar!", "Salah Isi");
                        return;
                    }
                }
            }

            percobaan = percobaan + 1;
            lblPercobaan.Text = "Percobaan: " + percobaan + " / " + maks;

            int benar = 0;
            int pelet = 0;

            for (int i = 0; i < 4; i++)
            {
                if (tebakan[i] == rahasia[i])
                {
                    benar = benar + 1;
                }
                else
                {
                    for (int j = 0; j < 4; j++)
                    {
                        if (tebakan[i] == rahasia[j])
                        {
                            pelet = pelet + 1;
                        }
                    }
                }
            }

            if (benar == 4)
            {
                lblHasil.Text = "SELAMAT! Tebakan kamu benar dalam " + percobaan + " kali";
                btnCek.Enabled = false;
            }
            else if (percobaan >= maks)
            {
                lblHasil.Text = "YA LOSE! Jawabannya: " + rahasia[0] + " " + rahasia[1] + " " + rahasia[2] + " " + rahasia[3];
                btnCek.Enabled = false;
            }
            else
            {
                lblHasil.Text = pelet + " pelet, " + benar + " benar";
            }
        }

        private void btnUlang_Click(object sender, EventArgs e)
        {
            MulaiGame();
        }
    }
}
