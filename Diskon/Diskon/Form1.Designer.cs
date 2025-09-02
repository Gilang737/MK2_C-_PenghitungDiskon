namespace Diskon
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
            Judul = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txt_harga = new TextBox();
            txt_diskon = new TextBox();
            label6 = new Label();
            txt_setelahdiskon = new TextBox();
            label7 = new Label();
            label8 = new Label();
            btn_diskon = new Button();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txt_bayar = new TextBox();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            txt_kembali = new TextBox();
            label15 = new Label();
            label16 = new Label();
            btn_kembali = new Button();
            label17 = new Label();
            txt_nilaidiskon = new TextBox();
            label19 = new Label();
            label18 = new Label();
            label20 = new Label();
            label21 = new Label();
            btn_reset = new Button();
            SuspendLayout();
            // 
            // Judul
            // 
            Judul.AutoSize = true;
            Judul.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Judul.ForeColor = SystemColors.Desktop;
            Judul.Location = new Point(231, 31);
            Judul.Name = "Judul";
            Judul.Size = new Size(268, 38);
            Judul.TabIndex = 0;
            Judul.Text = "Penghitung Diskon";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(90, 129);
            label2.Name = "label2";
            label2.Size = new Size(69, 28);
            label2.TabIndex = 1;
            label2.Text = "Harga";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(90, 176);
            label3.Name = "label3";
            label3.Size = new Size(77, 28);
            label3.TabIndex = 2;
            label3.Text = "Diskon";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(229, 129);
            label4.Name = "label4";
            label4.Size = new Size(17, 28);
            label4.TabIndex = 3;
            label4.Text = ":";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(229, 176);
            label5.Name = "label5";
            label5.Size = new Size(17, 28);
            label5.TabIndex = 4;
            label5.Text = ":";
            // 
            // txt_harga
            // 
            txt_harga.Location = new Point(325, 129);
            txt_harga.Name = "txt_harga";
            txt_harga.Size = new Size(194, 31);
            txt_harga.TabIndex = 5;
            txt_harga.TextChanged += txt_harga_TextChanged;
            // 
            // txt_diskon
            // 
            txt_diskon.Location = new Point(325, 176);
            txt_diskon.Name = "txt_diskon";
            txt_diskon.Size = new Size(62, 31);
            txt_diskon.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(393, 176);
            label6.Name = "label6";
            label6.Size = new Size(29, 28);
            label6.TabIndex = 7;
            label6.Text = "%";
            // 
            // txt_setelahdiskon
            // 
            txt_setelahdiskon.BackColor = SystemColors.Window;
            txt_setelahdiskon.Location = new Point(418, 319);
            txt_setelahdiskon.Name = "txt_setelahdiskon";
            txt_setelahdiskon.Size = new Size(194, 31);
            txt_setelahdiskon.TabIndex = 10;
            txt_setelahdiskon.TextChanged += txt_setelahdiskon_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(362, 319);
            label7.Name = "label7";
            label7.Size = new Size(17, 28);
            label7.TabIndex = 9;
            label7.Text = ":";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(90, 319);
            label8.Name = "label8";
            label8.Size = new Size(211, 28);
            label8.TabIndex = 8;
            label8.Text = "Harga setelah diskon";
            label8.Click += label8_Click;
            // 
            // btn_diskon
            // 
            btn_diskon.BackColor = Color.FromArgb(255, 128, 0);
            btn_diskon.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_diskon.Location = new Point(216, 224);
            btn_diskon.Name = "btn_diskon";
            btn_diskon.Size = new Size(192, 34);
            btn_diskon.TabIndex = 11;
            btn_diskon.Text = "Hitung Diskon";
            btn_diskon.UseVisualStyleBackColor = false;
            btn_diskon.Click += button1_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(292, 129);
            label9.Name = "label9";
            label9.Size = new Size(37, 28);
            label9.TabIndex = 12;
            label9.Text = "Rp";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(385, 319);
            label10.Name = "label10";
            label10.Size = new Size(37, 28);
            label10.TabIndex = 13;
            label10.Text = "Rp";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(292, 430);
            label11.Name = "label11";
            label11.Size = new Size(37, 28);
            label11.TabIndex = 17;
            label11.Text = "Rp";
            // 
            // txt_bayar
            // 
            txt_bayar.Location = new Point(325, 430);
            txt_bayar.Name = "txt_bayar";
            txt_bayar.Size = new Size(194, 31);
            txt_bayar.TabIndex = 16;
            txt_bayar.TextChanged += txt_bayar_TextChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(229, 430);
            label12.Name = "label12";
            label12.Size = new Size(17, 28);
            label12.TabIndex = 15;
            label12.Text = ":";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(90, 430);
            label13.Name = "label13";
            label13.Size = new Size(66, 28);
            label13.TabIndex = 14;
            label13.Text = "Bayar";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(292, 531);
            label14.Name = "label14";
            label14.Size = new Size(37, 28);
            label14.TabIndex = 21;
            label14.Text = "Rp";
            // 
            // txt_kembali
            // 
            txt_kembali.Location = new Point(325, 531);
            txt_kembali.Name = "txt_kembali";
            txt_kembali.Size = new Size(194, 31);
            txt_kembali.TabIndex = 20;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(229, 531);
            label15.Name = "label15";
            label15.Size = new Size(17, 28);
            label15.TabIndex = 19;
            label15.Text = ":";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(90, 531);
            label16.Name = "label16";
            label16.Size = new Size(89, 28);
            label16.TabIndex = 18;
            label16.Text = "Kembali";
            // 
            // btn_kembali
            // 
            btn_kembali.BackColor = Color.FromArgb(255, 128, 0);
            btn_kembali.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_kembali.Location = new Point(216, 482);
            btn_kembali.Name = "btn_kembali";
            btn_kembali.Size = new Size(192, 34);
            btn_kembali.TabIndex = 22;
            btn_kembali.Text = "Hitung Kembalian";
            btn_kembali.UseVisualStyleBackColor = false;
            btn_kembali.Click += button2_Click;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(385, 272);
            label17.Name = "label17";
            label17.Size = new Size(37, 28);
            label17.TabIndex = 26;
            label17.Text = "Rp";
            // 
            // txt_nilaidiskon
            // 
            txt_nilaidiskon.BackColor = SystemColors.Window;
            txt_nilaidiskon.Location = new Point(418, 272);
            txt_nilaidiskon.Name = "txt_nilaidiskon";
            txt_nilaidiskon.Size = new Size(194, 31);
            txt_nilaidiskon.TabIndex = 25;
            txt_nilaidiskon.TextChanged += txt_nilaidiskon_TextChanged;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.Location = new Point(90, 272);
            label19.Name = "label19";
            label19.Size = new Size(279, 28);
            label19.TabIndex = 23;
            label19.Text = "Selamat, kamu dapat diskon";
            label19.Click += label19_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(362, 272);
            label18.Name = "label18";
            label18.Size = new Size(17, 28);
            label18.TabIndex = 27;
            label18.Text = ":";
            // 
            // label20
            // 
            label20.BackColor = Color.Black;
            label20.Location = new Point(76, 80);
            label20.Name = "label20";
            label20.Size = new Size(571, 3);
            label20.TabIndex = 28;
            // 
            // label21
            // 
            label21.BackColor = Color.Black;
            label21.Location = new Point(54, 392);
            label21.Name = "label21";
            label21.Size = new Size(632, 3);
            label21.TabIndex = 29;
            // 
            // btn_reset
            // 
            btn_reset.Location = new Point(686, 587);
            btn_reset.Name = "btn_reset";
            btn_reset.Size = new Size(62, 38);
            btn_reset.TabIndex = 30;
            btn_reset.Text = "Reset";
            btn_reset.TextAlign = ContentAlignment.MiddleRight;
            btn_reset.UseVisualStyleBackColor = true;
            btn_reset.Click += btn_reset_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(771, 637);
            Controls.Add(btn_reset);
            Controls.Add(label21);
            Controls.Add(label20);
            Controls.Add(label18);
            Controls.Add(label17);
            Controls.Add(txt_nilaidiskon);
            Controls.Add(label19);
            Controls.Add(btn_kembali);
            Controls.Add(label14);
            Controls.Add(txt_kembali);
            Controls.Add(label15);
            Controls.Add(label16);
            Controls.Add(label11);
            Controls.Add(txt_bayar);
            Controls.Add(label12);
            Controls.Add(label13);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(btn_diskon);
            Controls.Add(txt_setelahdiskon);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(txt_diskon);
            Controls.Add(txt_harga);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Judul);
            ForeColor = SystemColors.Desktop;
            KeyPreview = true;
            Name = "Form1";
            Text = "la";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Judul;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txt_harga;
        private TextBox txt_diskon;
        private Label label6;
        private TextBox txt_setelahdiskon;
        private Label label7;
        private Label label8;
        private Button btn_diskon;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txt_bayar;
        private Label label12;
        private Label label13;
        private Label label14;
        private TextBox txt_kembali;
        private Label label15;
        private Label label16;
        private Button btn_kembali;
        private Label label17;
        private TextBox txt_nilaidiskon;
        private Label label19;
        private Label label18;
        private Label label20;
        private Label label21;
        private Button btn_reset;
    }
}
