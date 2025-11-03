namespace medicalWarehoseManagement
{
    partial class FormAddStore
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
            panel1 = new Panel();
            button6 = new Button();
            button5 = new Button();
            panelContinerItem = new Panel();
            panelContinerItem1 = new Panel();
            textBox1 = new TextBox();
            label1 = new Label();
            dateTimePickerExprity = new DateTimePicker();
            CboxState = new ComboBox();
            boxDescrption = new TextBox();
            boxName = new TextBox();
            boxMainLimt = new TextBox();
            boxPrice = new TextBox();
            boxCountity = new TextBox();
            boxId = new TextBox();
            lbMainLimt = new Label();
            lbState = new Label();
            lbPrice = new Label();
            lbExprityDate = new Label();
            lbDescrpption = new Label();
            lbCountity = new Label();
            lbID = new Label();
            lbName = new Label();
            lbTitel1 = new Label();
            lbTitel = new Label();
            panel1.SuspendLayout();
            panelContinerItem.SuspendLayout();
            panelContinerItem1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DeepSkyBlue;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(panelContinerItem);
            panel1.Controls.Add(lbTitel);
            panel1.Font = new Font("Segoe UI", 14F);
            panel1.Location = new Point(-8, -19);
            panel1.Name = "panel1";
            panel1.Size = new Size(1249, 583);
            panel1.TabIndex = 2;
            panel1.Paint += panel1_Paint;
            // 
            // button6
            // 
            button6.BackColor = Color.DeepSkyBlue;
            button6.Location = new Point(642, 465);
            button6.Name = "button6";
            button6.Size = new Size(75, 39);
            button6.TabIndex = 9;
            button6.Text = "Save";
            button6.UseVisualStyleBackColor = false;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(255, 128, 255);
            button5.Location = new Point(561, 462);
            button5.Name = "button5";
            button5.Size = new Size(75, 42);
            button5.TabIndex = 8;
            button5.Text = "Rest";
            button5.UseVisualStyleBackColor = false;
            // 
            // panelContinerItem
            // 
            panelContinerItem.BackColor = Color.LightCyan;
            panelContinerItem.Controls.Add(panelContinerItem1);
            panelContinerItem.Controls.Add(lbTitel1);
            panelContinerItem.Location = new Point(38, 68);
            panelContinerItem.Name = "panelContinerItem";
            panelContinerItem.Size = new Size(1181, 372);
            panelContinerItem.TabIndex = 2;
            // 
            // panelContinerItem1
            // 
            panelContinerItem1.BackColor = Color.LightSkyBlue;
            panelContinerItem1.Controls.Add(textBox1);
            panelContinerItem1.Controls.Add(label1);
            panelContinerItem1.Controls.Add(dateTimePickerExprity);
            panelContinerItem1.Controls.Add(CboxState);
            panelContinerItem1.Controls.Add(boxDescrption);
            panelContinerItem1.Controls.Add(boxName);
            panelContinerItem1.Controls.Add(boxMainLimt);
            panelContinerItem1.Controls.Add(boxPrice);
            panelContinerItem1.Controls.Add(boxCountity);
            panelContinerItem1.Controls.Add(boxId);
            panelContinerItem1.Controls.Add(lbMainLimt);
            panelContinerItem1.Controls.Add(lbState);
            panelContinerItem1.Controls.Add(lbPrice);
            panelContinerItem1.Controls.Add(lbExprityDate);
            panelContinerItem1.Controls.Add(lbDescrpption);
            panelContinerItem1.Controls.Add(lbCountity);
            panelContinerItem1.Controls.Add(lbID);
            panelContinerItem1.Controls.Add(lbName);
            panelContinerItem1.Location = new Point(16, 41);
            panelContinerItem1.Name = "panelContinerItem1";
            panelContinerItem1.Size = new Size(1149, 252);
            panelContinerItem1.TabIndex = 1;
            // 
            // textBox1
            // 
            textBox1.CharacterCasing = CharacterCasing.Upper;
            textBox1.Cursor = Cursors.IBeam;
            textBox1.Location = new Point(852, 177);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(209, 30);
            textBox1.TabIndex = 6;
            textBox1.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(975, 153);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 5;
            label1.Text = "الوحدة";
            // 
            // dateTimePickerExprity
            // 
            dateTimePickerExprity.Format = DateTimePickerFormat.Short;
            dateTimePickerExprity.Location = new Point(466, 177);
            dateTimePickerExprity.Name = "dateTimePickerExprity";
            dateTimePickerExprity.Size = new Size(209, 32);
            dateTimePickerExprity.TabIndex = 4;
            // 
            // CboxState
            // 
            CboxState.Font = new Font("Segoe UI", 14F);
            CboxState.FormattingEnabled = true;
            CboxState.Items.AddRange(new object[] { "متاح", "قيد الطلب ", "موقف" });
            CboxState.Location = new Point(80, 105);
            CboxState.Name = "CboxState";
            CboxState.Size = new Size(209, 33);
            CboxState.TabIndex = 3;
            CboxState.Text = "اختر الحالة";
            // 
            // boxDescrption
            // 
            boxDescrption.CharacterCasing = CharacterCasing.Upper;
            boxDescrption.Cursor = Cursors.IBeam;
            boxDescrption.Location = new Point(80, 177);
            boxDescrption.Multiline = true;
            boxDescrption.Name = "boxDescrption";
            boxDescrption.Size = new Size(209, 30);
            boxDescrption.TabIndex = 1;
            boxDescrption.TextAlign = HorizontalAlignment.Right;
            // 
            // boxName
            // 
            boxName.CharacterCasing = CharacterCasing.Upper;
            boxName.Cursor = Cursors.IBeam;
            boxName.Location = new Point(852, 105);
            boxName.Multiline = true;
            boxName.Name = "boxName";
            boxName.Size = new Size(209, 30);
            boxName.TabIndex = 1;
            boxName.TextAlign = HorizontalAlignment.Right;
            // 
            // boxMainLimt
            // 
            boxMainLimt.CharacterCasing = CharacterCasing.Upper;
            boxMainLimt.Cursor = Cursors.IBeam;
            boxMainLimt.Location = new Point(466, 108);
            boxMainLimt.Multiline = true;
            boxMainLimt.Name = "boxMainLimt";
            boxMainLimt.Size = new Size(209, 30);
            boxMainLimt.TabIndex = 1;
            boxMainLimt.TextAlign = HorizontalAlignment.Right;
            // 
            // boxPrice
            // 
            boxPrice.CharacterCasing = CharacterCasing.Upper;
            boxPrice.Cursor = Cursors.IBeam;
            boxPrice.Location = new Point(80, 39);
            boxPrice.Multiline = true;
            boxPrice.Name = "boxPrice";
            boxPrice.Size = new Size(209, 30);
            boxPrice.TabIndex = 1;
            boxPrice.TextAlign = HorizontalAlignment.Right;
            boxPrice.Visible = false;
            // 
            // boxCountity
            // 
            boxCountity.CharacterCasing = CharacterCasing.Upper;
            boxCountity.Cursor = Cursors.IBeam;
            boxCountity.Location = new Point(466, 39);
            boxCountity.Multiline = true;
            boxCountity.Name = "boxCountity";
            boxCountity.Size = new Size(209, 30);
            boxCountity.TabIndex = 1;
            boxCountity.TextAlign = HorizontalAlignment.Right;
            // 
            // boxId
            // 
            boxId.CharacterCasing = CharacterCasing.Upper;
            boxId.Cursor = Cursors.IBeam;
            boxId.Location = new Point(852, 39);
            boxId.Multiline = true;
            boxId.Name = "boxId";
            boxId.Size = new Size(209, 30);
            boxId.TabIndex = 1;
            boxId.TextAlign = HorizontalAlignment.Right;
            // 
            // lbMainLimt
            // 
            lbMainLimt.AutoSize = true;
            lbMainLimt.FlatStyle = FlatStyle.Flat;
            lbMainLimt.Font = new Font("Segoe UI", 12F);
            lbMainLimt.Location = new Point(596, 81);
            lbMainLimt.Name = "lbMainLimt";
            lbMainLimt.Size = new Size(79, 21);
            lbMainLimt.TabIndex = 0;
            lbMainLimt.Text = "الحد الادنى";
            // 
            // lbState
            // 
            lbState.AutoSize = true;
            lbState.FlatStyle = FlatStyle.Flat;
            lbState.Font = new Font("Segoe UI", 12F);
            lbState.Location = new Point(244, 81);
            lbState.Name = "lbState";
            lbState.Size = new Size(45, 21);
            lbState.TabIndex = 0;
            lbState.Text = "الحالة";
            // 
            // lbPrice
            // 
            lbPrice.AutoSize = true;
            lbPrice.FlatStyle = FlatStyle.Flat;
            lbPrice.Font = new Font("Segoe UI", 12F);
            lbPrice.Location = new Point(190, 15);
            lbPrice.Name = "lbPrice";
            lbPrice.Size = new Size(99, 21);
            lbPrice.TabIndex = 0;
            lbPrice.Text = "السعر للواحدة";
            // 
            // lbExprityDate
            // 
            lbExprityDate.AutoSize = true;
            lbExprityDate.FlatStyle = FlatStyle.Flat;
            lbExprityDate.Font = new Font("Segoe UI", 12F);
            lbExprityDate.Location = new Point(588, 153);
            lbExprityDate.Name = "lbExprityDate";
            lbExprityDate.Size = new Size(87, 21);
            lbExprityDate.TabIndex = 0;
            lbExprityDate.Text = "تاريخ الانتهاء";
            // 
            // lbDescrpption
            // 
            lbDescrpption.AutoSize = true;
            lbDescrpption.FlatStyle = FlatStyle.Flat;
            lbDescrpption.Font = new Font("Segoe UI", 12F);
            lbDescrpption.Location = new Point(183, 153);
            lbDescrpption.Name = "lbDescrpption";
            lbDescrpption.Size = new Size(106, 21);
            lbDescrpption.TabIndex = 0;
            lbDescrpption.Text = "وصف تفصيلي";
            // 
            // lbCountity
            // 
            lbCountity.AutoSize = true;
            lbCountity.FlatStyle = FlatStyle.Flat;
            lbCountity.Font = new Font("Segoe UI", 12F);
            lbCountity.Location = new Point(579, 15);
            lbCountity.Name = "lbCountity";
            lbCountity.Size = new Size(53, 21);
            lbCountity.TabIndex = 0;
            lbCountity.Text = "الكمية ";
            // 
            // lbID
            // 
            lbID.AutoSize = true;
            lbID.FlatStyle = FlatStyle.Flat;
            lbID.Font = new Font("Segoe UI", 12F);
            lbID.Location = new Point(975, 15);
            lbID.Name = "lbID";
            lbID.Size = new Size(97, 21);
            lbID.TabIndex = 0;
            lbID.Text = "الرقم المخزني";
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.FlatStyle = FlatStyle.Flat;
            lbName.Font = new Font("Segoe UI", 12F);
            lbName.Location = new Point(975, 81);
            lbName.Name = "lbName";
            lbName.Size = new Size(86, 21);
            lbName.TabIndex = 0;
            lbName.Text = "اسم الصنف";
            // 
            // lbTitel1
            // 
            lbTitel1.AutoSize = true;
            lbTitel1.Font = new Font("Segoe UI", 12F);
            lbTitel1.Location = new Point(921, 17);
            lbTitel1.Name = "lbTitel1";
            lbTitel1.Size = new Size(257, 21);
            lbTitel1.TabIndex = 0;
            lbTitel1.Tag = " ا";
            lbTitel1.Text = "املا البيانات التالية لحفظ المخزون العام ";
            // 
            // lbTitel
            // 
            lbTitel.AutoSize = true;
            lbTitel.Font = new Font("Segoe UI", 19F);
            lbTitel.Location = new Point(1027, 13);
            lbTitel.Name = "lbTitel";
            lbTitel.Size = new Size(214, 36);
            lbTitel.TabIndex = 0;
            lbTitel.Text = "اضافة مخزون جديد";
            // 
            // FormAddStore
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1233, 544);
            Controls.Add(panel1);
            Name = "FormAddStore";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelContinerItem.ResumeLayout(false);
            panelContinerItem.PerformLayout();
            panelContinerItem1.ResumeLayout(false);
            panelContinerItem1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button6;
        private Button button5;
        private Panel panelContinerItem;
        private Panel panelContinerItem1;
        private DateTimePicker dateTimePickerExprity;
        private ComboBox CboxState;
        private TextBox boxDescrption;
        private TextBox boxName;
        private TextBox boxMainLimt;
        private TextBox boxPrice;
        private TextBox boxCountity;
        private TextBox boxId;
        private Label lbMainLimt;
        private Label lbState;
        private Label lbPrice;
        private Label lbExprityDate;
        private Label lbDescrpption;
        private Label lbCountity;
        private Label lbID;
        private Label lbName;
        private Label lbTitel1;
        private Label lbTitel;
        private TextBox textBox1;
        private Label label1;
    }
}