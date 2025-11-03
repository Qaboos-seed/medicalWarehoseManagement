namespace medicalWarehoseManagement
{
    partial class Login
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
            button1 = new Button();
            textBox2 = new TextBox();
            label4 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panelLogin = new Panel();
            pictureBox1 = new PictureBox();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            panelLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            button1.BackColor = Color.Green;
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(94, 419);
            button1.Name = "button1";
            button1.Size = new Size(470, 41);
            button1.TabIndex = 6;
            button1.Text = "تسجيل الدخول";
            button1.UseVisualStyleBackColor = false;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox2.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(0, 280);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.PasswordChar = '*';
            textBox2.PlaceholderText = "ادخل كلمة السر";
            textBox2.RightToLeft = RightToLeft.Yes;
            textBox2.Size = new Size(564, 42);
            textBox2.TabIndex = 5;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(624, 280);
            label4.Name = "label4";
            label4.Size = new Size(107, 36);
            label4.TabIndex = 4;
            label4.Text = "كلمة السر";
            label4.Click += label4_Click;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(3, 195);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "ادخل البريد الالكتروني";
            textBox1.RightToLeft = RightToLeft.Yes;
            textBox1.Size = new Size(561, 47);
            textBox1.TabIndex = 3;
            textBox1.Tag = "";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(583, 195);
            label3.Name = "label3";
            label3.Size = new Size(174, 36);
            label3.TabIndex = 2;
            label3.Text = "البريد الالكتروني";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(104, 91);
            label2.Name = "label2";
            label2.Size = new Size(543, 41);
            label2.TabIndex = 1;
            label2.Text = "مرحبا فيك ادخل معلوماتك لتسجيل الدخول ";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(278, 24);
            label1.Name = "label1";
            label1.Size = new Size(228, 45);
            label1.TabIndex = 0;
            label1.Text = "تسجيل الدخول ";
            label1.Click += label1_Click;
            // 
            // panelLogin
            // 
            panelLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelLogin.BackColor = Color.DeepSkyBlue;
            panelLogin.Controls.Add(label2);
            panelLogin.Controls.Add(textBox1);
            panelLogin.Controls.Add(label1);
            panelLogin.Controls.Add(button1);
            panelLogin.Controls.Add(label3);
            panelLogin.Controls.Add(textBox2);
            panelLogin.Controls.Add(label4);
            panelLogin.Location = new Point(942, 197);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(770, 474);
            panelLogin.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.nano_banana_2025_10_09T16_36_57;
            pictureBox1.Location = new Point(286, 197);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(653, 474);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Verdana", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label14.Location = new Point(848, 871);
            label14.Name = "label14";
            label14.Size = new Size(184, 28);
            label14.TabIndex = 15;
            label14.Text = "اشراف : م. عبدالسلام";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Verdana", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label13.Location = new Point(636, 812);
            label13.Name = "label13";
            label13.Size = new Size(596, 28);
            label13.TabIndex = 14;
            label13.Text = "اعداد : عبدالملك احمد -قابوس سعيد - موفق عبدالباري - عبدالله محمد عبده ";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Verdana", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.Location = new Point(693, 760);
            label12.Name = "label12";
            label12.Size = new Size(503, 28);
            label12.TabIndex = 13;
            label12.Text = "© 2025 جميع الحقوق محفوظة - نظام إدارة المخازن الطبية";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(14F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(1902, 1033);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(pictureBox1);
            Controls.Add(panelLogin);
            Font = new Font("Verdana", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(5, 4, 5, 4);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول ";
            Load += Login_Load;
            Resize += Login_Resize;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Label label2;
        private Button button1;
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox1;
        private Label label3;
        private Panel panelLogin;
        private PictureBox pictureBox1;
        private Label label14;
        private Label label13;
        private Label label12;
    }
}
