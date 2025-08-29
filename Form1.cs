namespace UH1_MK_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btn_submit_Click(object sender, EventArgs e)
        {
            String hasil = "/Nama" + txt_nama.Text +
                           "/kelas" + txt_kelas.Text +
                           "/Absen" + txt_absen.Text;

            //Radio Buton Absen
            if (rb_hadir.Checked)
                hasil += "/Hadir";
            if (rb_izin.Checked)
                hasil += "/Izin";
            if (rb_sakit.Checked)
                hasil += "/Sakit";
            else
                hasil += " ";


            gb_listabsensi.Text = hasil;
        }

        private void gb_listabsensi_Enter(object sender, EventArgs e)
        {

        }

        private void txt_absen_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
