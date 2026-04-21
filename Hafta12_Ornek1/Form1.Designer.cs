namespace Hafta12_Ornek1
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label10 = new Label();
            cmbSehir = new ComboBox();
            txtSoyad = new TextBox();
            txtNumara = new TextBox();
            txtAd = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnEkle = new Button();
            tabPage2 = new TabPage();
            button1 = new Button();
            comboBox3 = new ComboBox();
            label9 = new Label();
            btnSil = new Button();
            tabPage3 = new TabPage();
            tabPage4 = new TabPage();
            button2 = new Button();
            listBox7 = new ListBox();
            listBox6 = new ListBox();
            listBox5 = new ListBox();
            listBox1 = new ListBox();
            label7 = new Label();
            label8 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            button3 = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage4.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(50, 28);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(866, 512);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label10);
            tabPage1.Controls.Add(cmbSehir);
            tabPage1.Controls.Add(txtSoyad);
            tabPage1.Controls.Add(txtNumara);
            tabPage1.Controls.Add(txtAd);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(btnEkle);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(858, 484);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Kayıt Ekle";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label10.ForeColor = Color.Red;
            label10.Location = new Point(641, 48);
            label10.Name = "label10";
            label10.Size = new Size(205, 30);
            label10.TabIndex = 9;
            label10.Text = "Aynı Numaradan Var";
            label10.Visible = false;
            // 
            // cmbSehir
            // 
            cmbSehir.BackColor = SystemColors.ActiveCaption;
            cmbSehir.Font = new Font("Segoe UI", 20.25F);
            cmbSehir.FormattingEnabled = true;
            cmbSehir.Items.AddRange(new object[] { "Kastamonu", "Ankara", "İzmir" });
            cmbSehir.Location = new Point(450, 209);
            cmbSehir.Name = "cmbSehir";
            cmbSehir.Size = new Size(202, 45);
            cmbSehir.TabIndex = 4;
            // 
            // txtSoyad
            // 
            txtSoyad.BackColor = SystemColors.ActiveCaption;
            txtSoyad.Font = new Font("Segoe UI", 20.25F);
            txtSoyad.Location = new Point(448, 139);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(181, 43);
            txtSoyad.TabIndex = 3;
            // 
            // txtNumara
            // 
            txtNumara.BackColor = SystemColors.ActiveCaption;
            txtNumara.Font = new Font("Segoe UI", 20.25F);
            txtNumara.Location = new Point(447, 32);
            txtNumara.Name = "txtNumara";
            txtNumara.Size = new Size(181, 43);
            txtNumara.TabIndex = 1;
            txtNumara.TextChanged += txtNumara_TextChanged;
            // 
            // txtAd
            // 
            txtAd.BackColor = SystemColors.ActiveCaption;
            txtAd.Font = new Font("Segoe UI", 20.25F);
            txtAd.Location = new Point(448, 89);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(181, 43);
            txtAd.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label3.Location = new Point(197, 188);
            label3.Name = "label3";
            label3.Size = new Size(207, 45);
            label3.TabIndex = 6;
            label3.Text = "Şehir Seçiniz";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label2.Location = new Point(198, 136);
            label2.Name = "label2";
            label2.Size = new Size(218, 45);
            label2.TabIndex = 5;
            label2.Text = "Soyad Giriniz";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label1.Location = new Point(198, 79);
            label1.Name = "label1";
            label1.Size = new Size(169, 45);
            label1.TabIndex = 4;
            label1.Text = "Ad Giriniz";
            // 
            // btnEkle
            // 
            btnEkle.BackColor = SystemColors.ActiveCaption;
            btnEkle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            btnEkle.Location = new Point(450, 305);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(202, 73);
            btnEkle.TabIndex = 0;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button1);
            tabPage2.Controls.Add(comboBox3);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(btnSil);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(858, 484);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Kayıt Sil";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 15.75F);
            button1.Location = new Point(367, 95);
            button1.Name = "button1";
            button1.Size = new Size(249, 44);
            button1.TabIndex = 3;
            button1.Text = "Numaraları Getir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // comboBox3
            // 
            comboBox3.Font = new Font("Segoe UI", 15.75F);
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(367, 154);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(295, 38);
            comboBox3.TabIndex = 2;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 18F);
            label9.Location = new Point(120, 133);
            label9.Name = "label9";
            label9.Size = new Size(211, 32);
            label9.TabIndex = 1;
            label9.Text = "Silinecek Kayıt No:";
            // 
            // btnSil
            // 
            btnSil.Font = new Font("Segoe UI", 18F);
            btnSil.Location = new Point(367, 214);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(249, 76);
            btnSil.TabIndex = 0;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // tabPage3
            // 
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(858, 484);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Kayıt Güncelle";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(button3);
            tabPage4.Controls.Add(button2);
            tabPage4.Controls.Add(listBox7);
            tabPage4.Controls.Add(listBox6);
            tabPage4.Controls.Add(listBox5);
            tabPage4.Controls.Add(listBox1);
            tabPage4.Controls.Add(label7);
            tabPage4.Controls.Add(label8);
            tabPage4.Controls.Add(label6);
            tabPage4.Controls.Add(label5);
            tabPage4.Controls.Add(label4);
            tabPage4.Location = new Point(4, 24);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(858, 484);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Kayıt Listele";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button2.Location = new Point(638, 419);
            button2.Name = "button2";
            button2.Size = new Size(154, 50);
            button2.TabIndex = 6;
            button2.Text = "Kayıt Ekle";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // listBox7
            // 
            listBox7.Font = new Font("Segoe UI", 18F);
            listBox7.FormattingEnabled = true;
            listBox7.Location = new Point(649, 92);
            listBox7.Name = "listBox7";
            listBox7.Size = new Size(156, 292);
            listBox7.TabIndex = 5;
            // 
            // listBox6
            // 
            listBox6.Font = new Font("Segoe UI", 18F);
            listBox6.FormattingEnabled = true;
            listBox6.Location = new Point(436, 92);
            listBox6.Name = "listBox6";
            listBox6.Size = new Size(156, 292);
            listBox6.TabIndex = 5;
            // 
            // listBox5
            // 
            listBox5.Font = new Font("Segoe UI", 18F);
            listBox5.FormattingEnabled = true;
            listBox5.Location = new Point(244, 92);
            listBox5.Name = "listBox5";
            listBox5.Size = new Size(156, 292);
            listBox5.TabIndex = 5;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Segoe UI", 18F);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(60, 92);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(156, 292);
            listBox1.TabIndex = 5;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15.75F);
            label7.Location = new Point(720, 39);
            label7.Name = "label7";
            label7.Size = new Size(0, 30);
            label7.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 15.75F);
            label8.Location = new Point(720, 39);
            label8.Name = "label8";
            label8.Size = new Size(59, 30);
            label8.TabIndex = 4;
            label8.Text = "Şehir";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F);
            label6.Location = new Point(458, 39);
            label6.Name = "label6";
            label6.Size = new Size(69, 30);
            label6.TabIndex = 4;
            label6.Text = "Soyad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15.75F);
            label5.Location = new Point(221, 39);
            label5.Name = "label5";
            label5.Size = new Size(39, 30);
            label5.TabIndex = 4;
            label5.Text = "Ad";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F);
            label4.Location = new Point(50, 39);
            label4.Name = "label4";
            label4.Size = new Size(88, 30);
            label4.TabIndex = 4;
            label4.Text = "Numara";
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 162);
            button3.Location = new Point(244, 415);
            button3.Name = "button3";
            button3.Size = new Size(147, 54);
            button3.TabIndex = 7;
            button3.Text = "Güncelle";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1043, 598);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox comboBox1;
        private TextBox textBox2;
        private TextBox textBox1;
        private Button btnEkle;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private ListBox listBox4;
        private ListBox listBox3;
        private ListBox listBox2;
        private ComboBox cmbSehir;
        private TextBox txtSoyad;
        private TextBox txtNumara;
        private TextBox txtAd;
        private Label label8;
        private ListBox listBox7;
        private ListBox listBox6;
        private ListBox listBox5;
        private ListBox listBox1;
        private ComboBox comboBox2;
        private Label label9;
        private Button btnSil;
        private Button button1;
        private ComboBox comboBox3;
        private Button button2;
        private Label label10;
        private Button button3;
    }
}
