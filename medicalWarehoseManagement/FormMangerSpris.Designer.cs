namespace medicalWarehoseManagement
{
    partial class FormMangerSpris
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
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            ItemPanel = new Panel();
            panelContinerItem = new Panel();
            panelContinerItem1 = new Panel();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            Column12 = new DataGridViewTextBoxColumn();
            panelTotal = new Label();
            PanelTitel = new Label();
            SearchPanelCatgory = new Panel();
            label1 = new Label();
            button4 = new Button();
            SearchPanelFamly = new Panel();
            button5 = new Button();
            lbSearchFamli = new Label();
            SearchPanelName = new Panel();
            button2 = new Button();
            BoxSearchName = new TextBox();
            lbSearchName = new Label();
            SearchPanelIP = new Panel();
            button1 = new Button();
            BoxSearchID = new TextBox();
            lbSearchId = new Label();
            lbTitel1 = new Label();
            lbTitel = new Label();
            ItemPanel.SuspendLayout();
            panelContinerItem.SuspendLayout();
            panelContinerItem1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SearchPanelCatgory.SuspendLayout();
            SearchPanelFamly.SuspendLayout();
            SearchPanelName.SuspendLayout();
            SearchPanelIP.SuspendLayout();
            SuspendLayout();
            // 
            // ItemPanel
            // 
            ItemPanel.BackColor = Color.DeepSkyBlue;
            ItemPanel.BorderStyle = BorderStyle.FixedSingle;
            ItemPanel.Controls.Add(panelContinerItem);
            ItemPanel.Controls.Add(SearchPanelCatgory);
            ItemPanel.Controls.Add(SearchPanelFamly);
            ItemPanel.Controls.Add(SearchPanelName);
            ItemPanel.Controls.Add(SearchPanelIP);
            ItemPanel.Controls.Add(lbTitel1);
            ItemPanel.Controls.Add(lbTitel);
            ItemPanel.Font = new Font("Segoe UI", 14F);
            ItemPanel.Location = new Point(-8, -19);
            ItemPanel.Name = "ItemPanel";
            ItemPanel.Size = new Size(1249, 583);
            ItemPanel.TabIndex = 2;
            // 
            // panelContinerItem
            // 
            panelContinerItem.BackColor = Color.LightCyan;
            panelContinerItem.Controls.Add(panelContinerItem1);
            panelContinerItem.Controls.Add(panelTotal);
            panelContinerItem.Controls.Add(PanelTitel);
            panelContinerItem.Location = new Point(3, 241);
            panelContinerItem.Name = "panelContinerItem";
            panelContinerItem.Size = new Size(1237, 315);
            panelContinerItem.TabIndex = 2;
            // 
            // panelContinerItem1
            // 
            panelContinerItem1.BackColor = Color.LightSkyBlue;
            panelContinerItem1.Controls.Add(dataGridView1);
            panelContinerItem1.Location = new Point(16, 64);
            panelContinerItem1.Name = "panelContinerItem1";
            panelContinerItem1.Size = new Size(1218, 233);
            panelContinerItem1.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = Color.LightSkyBlue;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.LightSkyBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column9, Column10, Column12 });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1212, 230);
            dataGridView1.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "رقم المورد";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "اسم المورد";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "جهة التواصل";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "العنوان";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "البريد الالكتروني";
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "رقم الهاتف";
            Column6.Name = "Column6";
            // 
            // Column9
            // 
            Column9.HeaderText = "ملاحظات";
            Column9.Name = "Column9";
            // 
            // Column10
            // 
            Column10.HeaderText = "تعديل ";
            Column10.Name = "Column10";
            // 
            // Column12
            // 
            Column12.HeaderText = "حذف";
            Column12.Name = "Column12";
            // 
            // panelTotal
            // 
            panelTotal.AutoSize = true;
            panelTotal.Font = new Font("Segoe UI", 12F);
            panelTotal.Location = new Point(156, 30);
            panelTotal.Name = "panelTotal";
            panelTotal.Size = new Size(0, 21);
            panelTotal.TabIndex = 0;
            // 
            // PanelTitel
            // 
            PanelTitel.AutoSize = true;
            PanelTitel.Font = new Font("Segoe UI", 12F);
            PanelTitel.Location = new Point(1008, 30);
            PanelTitel.Name = "PanelTitel";
            PanelTitel.Size = new Size(150, 21);
            PanelTitel.TabIndex = 0;
            PanelTitel.Text = "قائمة  بيانات الموردين";
            // 
            // SearchPanelCatgory
            // 
            SearchPanelCatgory.BackColor = Color.LightSkyBlue;
            SearchPanelCatgory.BorderStyle = BorderStyle.Fixed3D;
            SearchPanelCatgory.Controls.Add(label1);
            SearchPanelCatgory.Controls.Add(button4);
            SearchPanelCatgory.Location = new Point(40, 105);
            SearchPanelCatgory.Name = "SearchPanelCatgory";
            SearchPanelCatgory.Size = new Size(244, 100);
            SearchPanelCatgory.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(84, 0);
            label1.Name = "label1";
            label1.Size = new Size(116, 21);
            label1.TabIndex = 4;
            label1.Text = "العمليات الرئسية";
            // 
            // button4
            // 
            button4.BackColor = Color.Blue;
            button4.BackgroundImageLayout = ImageLayout.Zoom;
            button4.Location = new Point(3, 56);
            button4.Name = "button4";
            button4.Size = new Size(234, 42);
            button4.TabIndex = 2;
            button4.Text = "تحديث بيانات مورد جديد";
            button4.UseVisualStyleBackColor = false;
            // 
            // SearchPanelFamly
            // 
            SearchPanelFamly.BackColor = Color.LightSkyBlue;
            SearchPanelFamly.BorderStyle = BorderStyle.Fixed3D;
            SearchPanelFamly.Controls.Add(button5);
            SearchPanelFamly.Controls.Add(lbSearchFamli);
            SearchPanelFamly.Location = new Point(348, 105);
            SearchPanelFamly.Name = "SearchPanelFamly";
            SearchPanelFamly.Size = new Size(244, 100);
            SearchPanelFamly.TabIndex = 1;
            // 
            // button5
            // 
            button5.BackColor = Color.Blue;
            button5.BackgroundImageLayout = ImageLayout.Zoom;
            button5.Location = new Point(-2, 51);
            button5.Name = "button5";
            button5.Size = new Size(234, 42);
            button5.TabIndex = 3;
            button5.Text = "اضافة مورد جديد\r\n";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // lbSearchFamli
            // 
            lbSearchFamli.AutoSize = true;
            lbSearchFamli.Font = new Font("Segoe UI", 12F);
            lbSearchFamli.Location = new Point(43, 0);
            lbSearchFamli.Name = "lbSearchFamli";
            lbSearchFamli.Size = new Size(116, 21);
            lbSearchFamli.TabIndex = 0;
            lbSearchFamli.Text = "العمليات الرئسية";
            // 
            // SearchPanelName
            // 
            SearchPanelName.BackColor = Color.LightSkyBlue;
            SearchPanelName.BorderStyle = BorderStyle.Fixed3D;
            SearchPanelName.Controls.Add(button2);
            SearchPanelName.Controls.Add(BoxSearchName);
            SearchPanelName.Controls.Add(lbSearchName);
            SearchPanelName.Location = new Point(656, 105);
            SearchPanelName.Name = "SearchPanelName";
            SearchPanelName.Size = new Size(251, 100);
            SearchPanelName.TabIndex = 1;
            // 
            // button2
            // 
            button2.BackColor = Color.Blue;
            button2.BackgroundImageLayout = ImageLayout.Zoom;
            button2.Location = new Point(3, 56);
            button2.Name = "button2";
            button2.Size = new Size(75, 42);
            button2.TabIndex = 2;
            button2.Text = "بحث";
            button2.UseVisualStyleBackColor = false;
            // 
            // BoxSearchName
            // 
            BoxSearchName.BorderStyle = BorderStyle.None;
            BoxSearchName.Cursor = Cursors.IBeam;
            BoxSearchName.Location = new Point(84, 63);
            BoxSearchName.Multiline = true;
            BoxSearchName.Name = "BoxSearchName";
            BoxSearchName.Size = new Size(153, 30);
            BoxSearchName.TabIndex = 1;
            BoxSearchName.TextAlign = HorizontalAlignment.Right;
            // 
            // lbSearchName
            // 
            lbSearchName.AutoSize = true;
            lbSearchName.Font = new Font("Segoe UI", 12F);
            lbSearchName.Location = new Point(27, 10);
            lbSearchName.Name = "lbSearchName";
            lbSearchName.Size = new Size(182, 21);
            lbSearchName.TabIndex = 0;
            lbSearchName.Text = "بحث باستخدام   اسم المورد";
            // 
            // SearchPanelIP
            // 
            SearchPanelIP.BackColor = Color.LightSkyBlue;
            SearchPanelIP.BorderStyle = BorderStyle.Fixed3D;
            SearchPanelIP.Controls.Add(button1);
            SearchPanelIP.Controls.Add(BoxSearchID);
            SearchPanelIP.Controls.Add(lbSearchId);
            SearchPanelIP.Location = new Point(964, 105);
            SearchPanelIP.Name = "SearchPanelIP";
            SearchPanelIP.Size = new Size(244, 100);
            SearchPanelIP.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.Blue;
            button1.BackgroundImageLayout = ImageLayout.Zoom;
            button1.Location = new Point(3, 56);
            button1.Name = "button1";
            button1.Size = new Size(75, 42);
            button1.TabIndex = 2;
            button1.Text = "بحث";
            button1.UseVisualStyleBackColor = false;
            // 
            // BoxSearchID
            // 
            BoxSearchID.BorderStyle = BorderStyle.None;
            BoxSearchID.Cursor = Cursors.IBeam;
            BoxSearchID.Location = new Point(84, 63);
            BoxSearchID.Multiline = true;
            BoxSearchID.Name = "BoxSearchID";
            BoxSearchID.Size = new Size(153, 30);
            BoxSearchID.TabIndex = 1;
            BoxSearchID.TextAlign = HorizontalAlignment.Right;
            // 
            // lbSearchId
            // 
            lbSearchId.AutoSize = true;
            lbSearchId.Font = new Font("Segoe UI", 12F);
            lbSearchId.Location = new Point(53, 10);
            lbSearchId.Name = "lbSearchId";
            lbSearchId.Size = new Size(171, 21);
            lbSearchId.TabIndex = 0;
            lbSearchId.Text = "بحث باستخدام رقم المورد";
            // 
            // lbTitel1
            // 
            lbTitel1.AutoSize = true;
            lbTitel1.Font = new Font("Segoe UI", 12F);
            lbTitel1.Location = new Point(1050, 58);
            lbTitel1.Name = "lbTitel1";
            lbTitel1.Size = new Size(182, 21);
            lbTitel1.TabIndex = 0;
            lbTitel1.Tag = " ا";
            lbTitel1.Text = "تتبع حركات بيانات الموردين";
            // 
            // lbTitel
            // 
            lbTitel.AutoSize = true;
            lbTitel.Font = new Font("Segoe UI", 19F);
            lbTitel.Location = new Point(1084, 13);
            lbTitel.Name = "lbTitel";
            lbTitel.Size = new Size(163, 36);
            lbTitel.TabIndex = 0;
            lbTitel.Text = "ادارة الموردين";
            // 
            // FormMangerSpris
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSkyBlue;
            ClientSize = new Size(1233, 544);
            Controls.Add(ItemPanel);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "FormMangerSpris";
            RightToLeft = RightToLeft.Yes;
            Load += FormMangerSpris_Load;
            ItemPanel.ResumeLayout(false);
            ItemPanel.PerformLayout();
            panelContinerItem.ResumeLayout(false);
            panelContinerItem.PerformLayout();
            panelContinerItem1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            SearchPanelCatgory.ResumeLayout(false);
            SearchPanelCatgory.PerformLayout();
            SearchPanelFamly.ResumeLayout(false);
            SearchPanelFamly.PerformLayout();
            SearchPanelName.ResumeLayout(false);
            SearchPanelName.PerformLayout();
            SearchPanelIP.ResumeLayout(false);
            SearchPanelIP.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel ItemPanel;
        private Panel panelContinerItem;
        private Panel panelContinerItem1;
        private DataGridView dataGridView1;
        private Label panelTotal;
        private Label PanelTitel;
        private Panel SearchPanelCatgory;
        private Button button4;
        private Panel SearchPanelFamly;
        private Label lbSearchFamli;
        private Panel SearchPanelName;
        private Button button2;
        private TextBox BoxSearchName;
        private Label lbSearchName;
        private Panel SearchPanelIP;
        private Button button1;
        private TextBox BoxSearchID;
        private Label lbSearchId;
        private Label lbTitel1;
        private Label lbTitel;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column12;
        private Label label1;
        private Button button5;
    }
}