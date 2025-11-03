namespace medicalWarehoseManagement
{
    partial class FormMnegerStoring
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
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
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            Column11 = new DataGridViewTextBoxColumn();
            Column12 = new DataGridViewTextBoxColumn();
            panelTotal = new Label();
            PanelTitel = new Label();
            SearchPanelCatgory = new Panel();
            button4 = new Button();
            BoxSearchCatgory = new TextBox();
            lbSearchCatgory = new Label();
            SearchPanelFamly = new Panel();
            button3 = new Button();
            BoxSearchFamli = new TextBox();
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
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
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
            ItemPanel.TabIndex = 1;
            // 
            // panelContinerItem
            // 
            panelContinerItem.BackColor = Color.LightCyan;
            panelContinerItem.Controls.Add(button7);
            panelContinerItem.Controls.Add(button5);
            panelContinerItem.Controls.Add(button6);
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
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedHeaders;
            dataGridView1.BackgroundColor = Color.LightSkyBlue;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.LightSkyBlue;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9, Column10, Column11, Column12 });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1212, 230);
            dataGridView1.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "الرقم المخزني";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "اسم الصنف ";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "الكمية";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "السعر";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "الوحدة";
            Column5.Name = "Column5";
            // 
            // Column6
            // 
            Column6.HeaderText = "الحد الادني";
            Column6.Name = "Column6";
            // 
            // Column7
            // 
            Column7.HeaderText = "حالة التوريد";
            Column7.Name = "Column7";
            // 
            // Column8
            // 
            Column8.HeaderText = "تاريخ الانتهاء";
            Column8.Name = "Column8";
            // 
            // Column9
            // 
            Column9.HeaderText = "الوصف المخزني";
            Column9.Name = "Column9";
            // 
            // Column10
            // 
            Column10.HeaderText = "تعديل ";
            Column10.Name = "Column10";
            // 
            // Column11
            // 
            Column11.HeaderText = "مرجوع";
            Column11.Name = "Column11";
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
            panelTotal.Size = new Size(145, 21);
            panelTotal.TabIndex = 0;
            panelTotal.Text = "اجمالي الاصناف :1250";
            // 
            // PanelTitel
            // 
            PanelTitel.AutoSize = true;
            PanelTitel.Font = new Font("Segoe UI", 12F);
            PanelTitel.Location = new Point(1008, 30);
            PanelTitel.Name = "PanelTitel";
            PanelTitel.Size = new Size(150, 21);
            PanelTitel.TabIndex = 0;
            PanelTitel.Text = "قائمة الاصناف الحالية ";
            // 
            // SearchPanelCatgory
            // 
            SearchPanelCatgory.BackColor = Color.LightSkyBlue;
            SearchPanelCatgory.BorderStyle = BorderStyle.Fixed3D;
            SearchPanelCatgory.Controls.Add(button4);
            SearchPanelCatgory.Controls.Add(BoxSearchCatgory);
            SearchPanelCatgory.Controls.Add(lbSearchCatgory);
            SearchPanelCatgory.Location = new Point(40, 105);
            SearchPanelCatgory.Name = "SearchPanelCatgory";
            SearchPanelCatgory.Size = new Size(244, 100);
            SearchPanelCatgory.TabIndex = 1;
            // 
            // button4
            // 
            button4.BackColor = Color.Blue;
            button4.BackgroundImageLayout = ImageLayout.Zoom;
            button4.Location = new Point(3, 56);
            button4.Name = "button4";
            button4.Size = new Size(75, 42);
            button4.TabIndex = 2;
            button4.Text = "بحث";
            button4.UseVisualStyleBackColor = false;
            // 
            // BoxSearchCatgory
            // 
            BoxSearchCatgory.BorderStyle = BorderStyle.None;
            BoxSearchCatgory.Cursor = Cursors.IBeam;
            BoxSearchCatgory.Location = new Point(84, 63);
            BoxSearchCatgory.Multiline = true;
            BoxSearchCatgory.Name = "BoxSearchCatgory";
            BoxSearchCatgory.Size = new Size(153, 30);
            BoxSearchCatgory.TabIndex = 1;
            BoxSearchCatgory.TextAlign = HorizontalAlignment.Right;
            // 
            // lbSearchCatgory
            // 
            lbSearchCatgory.AutoSize = true;
            lbSearchCatgory.Font = new Font("Segoe UI", 12F);
            lbSearchCatgory.Location = new Point(55, 10);
            lbSearchCatgory.Name = "lbSearchCatgory";
            lbSearchCatgory.Size = new Size(182, 21);
            lbSearchCatgory.TabIndex = 0;
            lbSearchCatgory.Text = "بحث باستخدم  تاريخ التوريد";
            // 
            // SearchPanelFamly
            // 
            SearchPanelFamly.BackColor = Color.LightSkyBlue;
            SearchPanelFamly.BorderStyle = BorderStyle.Fixed3D;
            SearchPanelFamly.Controls.Add(button3);
            SearchPanelFamly.Controls.Add(BoxSearchFamli);
            SearchPanelFamly.Controls.Add(lbSearchFamli);
            SearchPanelFamly.Location = new Point(348, 105);
            SearchPanelFamly.Name = "SearchPanelFamly";
            SearchPanelFamly.Size = new Size(244, 100);
            SearchPanelFamly.TabIndex = 1;
            // 
            // button3
            // 
            button3.BackColor = Color.Blue;
            button3.BackgroundImageLayout = ImageLayout.Zoom;
            button3.Location = new Point(3, 56);
            button3.Name = "button3";
            button3.Size = new Size(75, 42);
            button3.TabIndex = 2;
            button3.Text = "بحث";
            button3.UseVisualStyleBackColor = false;
            // 
            // BoxSearchFamli
            // 
            BoxSearchFamli.BorderStyle = BorderStyle.None;
            BoxSearchFamli.Cursor = Cursors.IBeam;
            BoxSearchFamli.Location = new Point(84, 63);
            BoxSearchFamli.Multiline = true;
            BoxSearchFamli.Name = "BoxSearchFamli";
            BoxSearchFamli.Size = new Size(153, 30);
            BoxSearchFamli.TabIndex = 1;
            BoxSearchFamli.TextAlign = HorizontalAlignment.Right;
            // 
            // lbSearchFamli
            // 
            lbSearchFamli.AutoSize = true;
            lbSearchFamli.Font = new Font("Segoe UI", 12F);
            lbSearchFamli.Location = new Point(43, 0);
            lbSearchFamli.Name = "lbSearchFamli";
            lbSearchFamli.Size = new Size(194, 21);
            lbSearchFamli.TabIndex = 0;
            lbSearchFamli.Text = "بحث ب استخدام اسم الصنف";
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
            lbSearchName.Size = new Size(208, 21);
            lbSearchName.TabIndex = 0;
            lbSearchName.Text = "بحث باستخدام   الكمية المتوفره";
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
            lbSearchId.Size = new Size(183, 21);
            lbSearchId.TabIndex = 0;
            lbSearchId.Text = "بحث باستخدام رقم المخزون";
            // 
            // lbTitel1
            // 
            lbTitel1.AutoSize = true;
            lbTitel1.Font = new Font("Segoe UI", 12F);
            lbTitel1.Location = new Point(1003, 49);
            lbTitel1.Name = "lbTitel1";
            lbTitel1.Size = new Size(224, 21);
            lbTitel1.TabIndex = 0;
            lbTitel1.Tag = " ا";
            lbTitel1.Text = "تتبع حركات اصناف المخزون العام ";
            // 
            // lbTitel
            // 
            lbTitel.AutoSize = true;
            lbTitel.Font = new Font("Segoe UI", 19F);
            lbTitel.Location = new Point(1084, 13);
            lbTitel.Name = "lbTitel";
            lbTitel.Size = new Size(156, 36);
            lbTitel.TabIndex = 0;
            lbTitel.Text = "ادارة المخزون";
            // 
            // button5
            // 
            button5.BackColor = Color.Blue;
            button5.BackgroundImageLayout = ImageLayout.Zoom;
            button5.Location = new Point(483, 0);
            button5.Name = "button5";
            button5.Size = new Size(75, 42);
            button5.TabIndex = 3;
            button5.Text = "تحديث";
            button5.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            button6.BackColor = Color.Blue;
            button6.BackgroundImageLayout = ImageLayout.Zoom;
            button6.Location = new Point(587, 0);
            button6.Name = "button6";
            button6.Size = new Size(75, 42);
            button6.TabIndex = 4;
            button6.Text = "اضافة";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.Crimson;
            button7.BackgroundImageLayout = ImageLayout.Zoom;
            button7.Location = new Point(367, 0);
            button7.Name = "button7";
            button7.Size = new Size(75, 42);
            button7.TabIndex = 3;
            button7.Text = "حدف";
            button7.UseVisualStyleBackColor = false;
            // 
            // FormMnegerStoring
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1233, 544);
            Controls.Add(ItemPanel);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "FormMnegerStoring";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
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
        private Label panelTotal;
        private Label PanelTitel;
        private Panel SearchPanelCatgory;
        private Button button4;
        private TextBox BoxSearchCatgory;
        private Label lbSearchCatgory;
        private Panel SearchPanelFamly;
        private Button button3;
        private TextBox BoxSearchFamli;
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
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column11;
        private DataGridViewTextBoxColumn Column12;
        private Button button7;
        private Button button5;
        private Button button6;
    }
}