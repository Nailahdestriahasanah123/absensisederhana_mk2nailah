namespace UH1_MK_2
{
    partial class Form1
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
            label2 = new Label();
            groupBox1 = new GroupBox();
            gb_listabsensi = new GroupBox();
            btn_close = new Button();
            btn_submit = new Button();
            rb_sakit = new RadioButton();
            rb_izin = new RadioButton();
            rb_hadir = new RadioButton();
            txt_absen = new TextBox();
            txt_kelas = new TextBox();
            txt_nama = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(288, 96);
            label2.Name = "label2";
            label2.Size = new Size(0, 25);
            label2.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(gb_listabsensi);
            groupBox1.Controls.Add(btn_close);
            groupBox1.Controls.Add(btn_submit);
            groupBox1.Controls.Add(rb_sakit);
            groupBox1.Controls.Add(rb_izin);
            groupBox1.Controls.Add(rb_hadir);
            groupBox1.Controls.Add(txt_absen);
            groupBox1.Controls.Add(txt_kelas);
            groupBox1.Controls.Add(txt_nama);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(119, 37);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(643, 286);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Aplikasi Absensi Sederhana";
            // 
            // gb_listabsensi
            // 
            gb_listabsensi.Location = new Point(419, 30);
            gb_listabsensi.Name = "gb_listabsensi";
            gb_listabsensi.Size = new Size(204, 222);
            gb_listabsensi.TabIndex = 11;
            gb_listabsensi.TabStop = false;
            gb_listabsensi.Text = "List Absensi";
            gb_listabsensi.Enter += gb_listabsensi_Enter;
            // 
            // btn_close
            // 
            btn_close.Location = new Point(291, 20);
            btn_close.Name = "btn_close";
            btn_close.Size = new Size(81, 31);
            btn_close.TabIndex = 10;
            btn_close.Text = "Close";
            btn_close.UseVisualStyleBackColor = true;
            btn_close.Click += btn_close_Click;
            // 
            // btn_submit
            // 
            btn_submit.Location = new Point(291, 218);
            btn_submit.Name = "btn_submit";
            btn_submit.Size = new Size(98, 34);
            btn_submit.TabIndex = 9;
            btn_submit.Text = "Submit";
            btn_submit.UseVisualStyleBackColor = true;
            btn_submit.Click += btn_submit_Click;
            // 
            // rb_sakit
            // 
            rb_sakit.AutoSize = true;
            rb_sakit.Location = new Point(199, 223);
            rb_sakit.Name = "rb_sakit";
            rb_sakit.Size = new Size(75, 29);
            rb_sakit.TabIndex = 8;
            rb_sakit.TabStop = true;
            rb_sakit.Text = "Sakit";
            rb_sakit.UseVisualStyleBackColor = true;
            // 
            // rb_izin
            // 
            rb_izin.AutoSize = true;
            rb_izin.Location = new Point(118, 223);
            rb_izin.Name = "rb_izin";
            rb_izin.Size = new Size(64, 29);
            rb_izin.TabIndex = 7;
            rb_izin.TabStop = true;
            rb_izin.Text = "Izin";
            rb_izin.UseVisualStyleBackColor = true;
            rb_izin.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rb_hadir
            // 
            rb_hadir.AutoSize = true;
            rb_hadir.Location = new Point(18, 223);
            rb_hadir.Name = "rb_hadir";
            rb_hadir.Size = new Size(80, 29);
            rb_hadir.TabIndex = 6;
            rb_hadir.TabStop = true;
            rb_hadir.Text = "Hadir";
            rb_hadir.UseVisualStyleBackColor = true;
            // 
            // txt_absen
            // 
            txt_absen.Location = new Point(124, 140);
            txt_absen.Name = "txt_absen";
            txt_absen.Size = new Size(161, 31);
            txt_absen.TabIndex = 5;
            txt_absen.TextChanged += txt_absen_TextChanged;
            // 
            // txt_kelas
            // 
            txt_kelas.Location = new Point(124, 95);
            txt_kelas.Name = "txt_kelas";
            txt_kelas.Size = new Size(161, 31);
            txt_kelas.TabIndex = 4;
            // 
            // txt_nama
            // 
            txt_nama.Location = new Point(124, 49);
            txt_nama.Name = "txt_nama";
            txt_nama.Size = new Size(161, 31);
            txt_nama.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 143);
            label4.Name = "label4";
            label4.Size = new Size(95, 25);
            label4.TabIndex = 2;
            label4.Text = "No Absen:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 95);
            label3.Name = "label3";
            label3.Size = new Size(56, 25);
            label3.TabIndex = 1;
            label3.Text = "Kelas:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 49);
            label1.Name = "label1";
            label1.Size = new Size(63, 25);
            label1.TabIndex = 0;
            label1.Text = "Nama:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label1;
        private TextBox txt_absen;
        private TextBox txt_kelas;
        private TextBox txt_nama;
        private RadioButton rb_izin;
        private RadioButton rb_hadir;
        private RadioButton rb_sakit;
        private Button btn_submit;
        private Button btn_close;
        private GroupBox gb_listabsensi;
    }
}
