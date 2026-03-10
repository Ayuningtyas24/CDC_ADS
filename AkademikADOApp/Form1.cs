using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AkademikADOApp
{
    public partial class Form1 : Form
    {
        string connectionString = "Data Source=AYUNINGTYAS\\AYUNINGTYAS;Initial Catalog=AkademikDB;Integrated Security=True";

        SqlConnection conn;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                conn = new SqlConnection(connectionString);

                conn.Open();

                lblStatus.Text = "Status : Database Connected";

                MessageBox.Show("Koneksi ke database berhasil!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koneksi gagal: " + ex.Message);
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                    lblStatus.Text = "Status : Database Disconnected";
                    MessageBox.Show("Koneksi ke database berhasil diputus!");
                }
                else
                {
                    MessageBox.Show("Koneksi sudah dalam keadaan tertutup.");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memutus koneksi: " + ex.Message);
            }
        }
    }
}
