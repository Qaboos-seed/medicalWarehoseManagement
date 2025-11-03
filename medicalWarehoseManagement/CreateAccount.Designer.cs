namespace medicalWarehoseManagement
{
    partial class CreateAccount
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelCreate = new Panel();
            selectDepartment = new ComboBox();
            label10 = new Label();
            selectTypeUser = new ComboBox();
            txtConfirmPassword = new TextBox();
            txtPassword = new TextBox();
            txtPhone = new TextBox();
            txtEamil = new TextBox();
            txtSurname = new TextBox();
            txtName = new TextBox();
            btnCreate = new Button();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            panelCreate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelCreate
            // 
            panelCreate.BackColor = Color.DeepSkyBlue;
            panelCreate.Controls.Add(selectDepartment);
            panelCreate.Controls.Add(label10);
            panelCreate.Controls.Add(selectTypeUser);
            panelCreate.Controls.Add(txtConfirmPassword);
            panelCreate.Controls.Add(txtPassword);
            panelCreate.Controls.Add(txtPhone);
            panelCreate.Controls.Add(txtEamil);
            panelCreate.Controls.Add(txtSurname);
            panelCreate.Controls.Add(txtName);
            panelCreate.Controls.Add(btnCreate);
            panelCreate.Controls.Add(label9);
            panelCreate.Controls.Add(label8);
            panelCreate.Controls.Add(label7);
            panelCreate.Controls.Add(label6);
            panelCreate.Controls.Add(label5);
            panelCreate.Controls.Add(label4);
            panelCreate.Controls.Add(label3);
            panelCreate.Controls.Add(label2);
            panelCreate.Controls.Add(label1);
            panelCreate.Location = new Point(894, 56);
            panelCreate.Margin = new Padding(5, 4, 5, 4);
            panelCreate.Name = "panelCreate";
            panelCreate.Size = new Size(793, 776);
            panelCreate.TabIndex = 0;
            // 
            // selectDepartment
            // 
            selectDepartment.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectDepartment.FormattingEnabled = true;
            selectDepartment.Items.AddRange(new object[] { "المخزن الرئيسي", "الادارة" });
            selectDepartment.Location = new Point(4, 497);
            selectDepartment.Name = "selectDepartment";
            selectDepartment.RightToLeft = RightToLeft.Yes;
            selectDepartment.Size = new Size(598, 40);
            selectDepartment.TabIndex = 17;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.Location = new Point(659, 497);
            label10.Name = "label10";
            label10.Size = new Size(65, 34);
            label10.TabIndex = 18;
            label10.Text = "القسم";
            // 
            // selectTypeUser
            // 
            selectTypeUser.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            selectTypeUser.FormattingEnabled = true;
            selectTypeUser.Items.AddRange(new object[] { "مسؤول النظام", "مدير المخزن", "مشرف المخزن", "موظف المخزن" });
            selectTypeUser.Location = new Point(4, 435);
            selectTypeUser.Name = "selectTypeUser";
            selectTypeUser.RightToLeft = RightToLeft.Yes;
            selectTypeUser.Size = new Size(598, 40);
            selectTypeUser.TabIndex = 1;
            selectTypeUser.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.Location = new Point(4, 629);
            txtConfirmPassword.Multiline = true;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.PlaceholderText = "تاكيد كلمة السر ";
            txtConfirmPassword.RightToLeft = RightToLeft.Yes;
            txtConfirmPassword.Size = new Size(598, 42);
            txtConfirmPassword.TabIndex = 16;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(0, 560);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "ادخل كلمة السر";
            txtPassword.RightToLeft = RightToLeft.Yes;
            txtPassword.Size = new Size(602, 44);
            txtPassword.TabIndex = 15;
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPhone.Location = new Point(2, 360);
            txtPhone.Multiline = true;
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "ادخل رقم الهاتف";
            txtPhone.RightToLeft = RightToLeft.Yes;
            txtPhone.Size = new Size(600, 48);
            txtPhone.TabIndex = 13;
            // 
            // txtEamil
            // 
            txtEamil.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEamil.Location = new Point(3, 290);
            txtEamil.Multiline = true;
            txtEamil.Name = "txtEamil";
            txtEamil.PlaceholderText = "ادخل البريد الالكتروني";
            txtEamil.RightToLeft = RightToLeft.Yes;
            txtEamil.Size = new Size(599, 43);
            txtEamil.TabIndex = 12;
            // 
            // txtSurname
            // 
            txtSurname.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSurname.Location = new Point(4, 222);
            txtSurname.Multiline = true;
            txtSurname.Name = "txtSurname";
            txtSurname.PlaceholderText = "ادخل اللقب";
            txtSurname.RightToLeft = RightToLeft.Yes;
            txtSurname.Size = new Size(598, 44);
            txtSurname.TabIndex = 11;
            // 
            // txtName
            // 
            txtName.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(3, 160);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.PlaceholderText = "ادخل الاسم الثلاثي";
            txtName.RightToLeft = RightToLeft.Yes;
            txtName.Size = new Size(599, 44);
            txtName.TabIndex = 10;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.Green;
            btnCreate.Cursor = Cursors.Hand;
            btnCreate.FlatStyle = FlatStyle.Popup;
            btnCreate.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(112, 701);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(540, 50);
            btnCreate.TabIndex = 9;
            btnCreate.Text = "انشاء حساب";
            btnCreate.UseVisualStyleBackColor = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(618, 629);
            label9.Name = "label9";
            label9.Size = new Size(157, 34);
            label9.TabIndex = 8;
            label9.Text = "تاكيد كلمة السر";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(627, 570);
            label8.Name = "label8";
            label8.Size = new Size(107, 34);
            label8.TabIndex = 7;
            label8.Text = "كلمة السر";
            label8.Click += label8_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(618, 438);
            label7.Name = "label7";
            label7.Size = new Size(143, 34);
            label7.TabIndex = 6;
            label7.Text = "نوع المستخدم";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(641, 374);
            label6.Name = "label6";
            label6.Size = new Size(116, 34);
            label6.TabIndex = 5;
            label6.Text = "رقم الهاتف";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(618, 290);
            label5.Name = "label5";
            label5.Size = new Size(171, 34);
            label5.TabIndex = 4;
            label5.Text = "البريد الالكتروني";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(660, 222);
            label4.Name = "label4";
            label4.Size = new Size(64, 34);
            label4.TabIndex = 3;
            label4.Text = "اللقب";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(618, 160);
            label3.Name = "label3";
            label3.Size = new Size(155, 34);
            label3.TabIndex = 2;
            label3.Text = "الاسم الثلاثي  ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(251, 81);
            label2.Name = "label2";
            label2.Size = new Size(385, 41);
            label2.TabIndex = 1;
            label2.Text = "ادخل المعلومات لانشاء حساب";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(326, 19);
            label1.Name = "label1";
            label1.Size = new Size(190, 45);
            label1.TabIndex = 0;
            label1.Text = "انشاء حساب";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.nano_banana_2025_10_09T16_36_57;
            pictureBox1.Location = new Point(264, 56);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(628, 776);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Verdana", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label14.Location = new Point(903, 947);
            label14.Name = "label14";
            label14.Size = new Size(184, 28);
            label14.TabIndex = 15;
            label14.Text = "اشراف : م. عبدالسلام";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Verdana", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label13.Location = new Point(691, 888);
            label13.Name = "label13";
            label13.Size = new Size(596, 28);
            label13.TabIndex = 14;
            label13.Text = "اعداد : عبدالملك احمد -قابوس سعيد - موفق عبدالباري - عبدالله محمد عبده ";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Verdana", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.Location = new Point(748, 836);
            label12.Name = "label12";
            label12.Size = new Size(503, 28);
            label12.TabIndex = 13;
            label12.Text = "© 2025 جميع الحقوق محفوظة - نظام إدارة المخازن الطبية";
            // 
            // CreateAccount
            // 
            AutoScaleDimensions = new SizeF(14F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(1902, 1033);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(pictureBox1);
            Controls.Add(panelCreate);
            Font = new Font("Verdana", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(5, 4, 5, 4);
            Name = "CreateAccount";
            Text = "انشاء حساب";
            Load += CreateAccount_Load;
            Resize += CreateAccount_Resize;
            panelCreate.ResumeLayout(false);
            panelCreate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelCreate;
        private Label label2;
        private Label label1;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtConfirmPassword;
        private TextBox txtPassword;
        private TextBox txtPhone;
        private TextBox txtEamil;
        private TextBox txtSurname;
        private TextBox txtName;
        private Button btnCreate;
        private ComboBox selectTypeUser;
        private ComboBox selectDepartment;
        private Label label10;
        private PictureBox pictureBox1;
        private Label label14;
        private Label label13;
        private Label label12;
    }
}