namespace WinFormsApp1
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
            Nameb = new TextBox();
            Ageb = new TextBox();
            Weightb = new TextBox();
            Genderb = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            Patientslist = new ListBox();
            Addbt = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            Doc2 = new Button();
            Doc1 = new Button();
            Doc4 = new Button();
            SuspendLayout();
            // 
            // Nameb
            // 
            Nameb.BackColor = Color.MediumSlateBlue;
            Nameb.Location = new Point(109, 73);
            Nameb.Name = "Nameb";
            Nameb.Size = new Size(125, 27);
            Nameb.TabIndex = 0;
            // 
            // Ageb
            // 
            Ageb.BackColor = Color.MediumSlateBlue;
            Ageb.Location = new Point(353, 73);
            Ageb.Name = "Ageb";
            Ageb.Size = new Size(125, 27);
            Ageb.TabIndex = 1;
            // 
            // Weightb
            // 
            Weightb.BackColor = Color.MediumSlateBlue;
            Weightb.Location = new Point(599, 73);
            Weightb.Name = "Weightb";
            Weightb.Size = new Size(125, 27);
            Weightb.TabIndex = 2;
            // 
            // Genderb
            // 
            Genderb.BackColor = Color.MediumSlateBlue;
            Genderb.Location = new Point(834, 73);
            Genderb.Name = "Genderb";
            Genderb.Size = new Size(125, 27);
            Genderb.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(133, 30);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 4;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(393, 30);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 5;
            label2.Text = "Age";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(628, 37);
            label3.Name = "label3";
            label3.Size = new Size(56, 20);
            label3.TabIndex = 6;
            label3.Text = "Weight";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(865, 39);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 7;
            label4.Text = "Gender";
            // 
            // Patientslist
            // 
            Patientslist.BackColor = Color.PowderBlue;
            Patientslist.FormattingEnabled = true;
            Patientslist.Location = new Point(682, 321);
            Patientslist.Name = "Patientslist";
            Patientslist.Size = new Size(591, 244);
            Patientslist.TabIndex = 8;
            // 
            // Addbt
            // 
            Addbt.BackColor = Color.SteelBlue;
            Addbt.Location = new Point(682, 263);
            Addbt.Name = "Addbt";
            Addbt.Size = new Size(94, 29);
            Addbt.TabIndex = 9;
            Addbt.Text = "Add";
            Addbt.UseVisualStyleBackColor = false;
          //  Addbt.Click += Addbt_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(109, 185);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(353, 185);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 10;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(559, 185);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(109, 150);
            label5.Name = "label5";
            label5.Size = new Size(69, 20);
            label5.TabIndex = 11;
            label5.Text = "Counter1";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(353, 150);
            label6.Name = "label6";
            label6.Size = new Size(84, 23);
            label6.TabIndex = 11;
            label6.Text = "Counter2";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(559, 150);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 11;
            label7.Text = "Counter3";
            // 
            // Doc2
            // 
            Doc2.Location = new Point(353, 225);
            Doc2.Name = "Doc2";
            Doc2.Size = new Size(94, 29);
            Doc2.TabIndex = 12;
            Doc2.Text = "Add";
            Doc2.UseVisualStyleBackColor = true;
            //Doc2.Click += Doc2_Click;
            // 
            // Doc1
            // 
            Doc1.Location = new Point(109, 225);
            Doc1.Name = "Doc1";
            Doc1.Size = new Size(94, 29);
            Doc1.TabIndex = 12;
            Doc1.Text = "Add";
            Doc1.UseVisualStyleBackColor = true;
            //Doc1.Click += Doc1_Click;
            // 
            // Doc4
            // 
            Doc4.Location = new Point(590, 233);
            Doc4.Name = "Doc4";
            Doc4.Size = new Size(94, 29);
            Doc4.TabIndex = 13;
            Doc4.Text = "Add";
            Doc4.UseVisualStyleBackColor = true;
            //Doc4.Click += Doc4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(1285, 706);
            Controls.Add(Doc4);
            Controls.Add(Doc1);
            Controls.Add(Doc2);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(Addbt);
            Controls.Add(Patientslist);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Genderb);
            Controls.Add(Weightb);
            Controls.Add(Ageb);
            Controls.Add(Nameb);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Nameb;
        private TextBox Ageb;
        private TextBox Weightb;
        private TextBox Genderb;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ListBox Patientslist;
        private Button Addbt;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button Doc3;
        private Button Doc2;
        private Button Doc1;
        private Button Doc4;
    }
}
