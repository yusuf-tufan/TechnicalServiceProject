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
            groupBox1 = new GroupBox();
            btnAddOrder = new Button();
            lblPreviewTotal = new Label();
            groupBox3 = new GroupBox();
            chkGlass = new CheckBox();
            chkBackup = new CheckBox();
            groupBox2 = new GroupBox();
            rdoExpress = new RadioButton();
            rdoStandard = new RadioButton();
            txtQuantity = new TextBox();
            label4 = new Label();
            cmbCustomerType = new ComboBox();
            label3 = new Label();
            cmbService = new ComboBox();
            txtCustomer = new TextBox();
            label2 = new Label();
            label1 = new Label();
            groupBox4 = new GroupBox();
            btnSortOrders = new Button();
            btnUndoDelete = new Button();
            btnDeleteOrder = new Button();
            lstOrders = new ListBox();
            txtSearch = new TextBox();
            label5 = new Label();
            groupBox5 = new GroupBox();
            groupBox6 = new GroupBox();
            btnCalculateStats = new Button();
            lblStats = new Label();
            btnCallNext = new Button();
            lblQueueCount = new Label();
            lblNextCustomer = new Label();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAddOrder);
            groupBox1.Controls.Add(lblPreviewTotal);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(txtQuantity);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(cmbCustomerType);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cmbService);
            groupBox1.Controls.Add(txtCustomer);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(279, 529);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "YENİ İŞ EMRİ GİRİŞİ";
            // 
            // btnAddOrder
            // 
            btnAddOrder.Location = new Point(44, 483);
            btnAddOrder.Name = "btnAddOrder";
            btnAddOrder.Size = new Size(152, 31);
            btnAddOrder.TabIndex = 1;
            btnAddOrder.Text = "İş Emri Ekle";
            btnAddOrder.UseVisualStyleBackColor = true;
            btnAddOrder.Click += btnAddOrder_Click;
            // 
            // lblPreviewTotal
            // 
            lblPreviewTotal.AutoSize = true;
            lblPreviewTotal.Font = new Font("Elephant", 10.1999989F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreviewTotal.ForeColor = SystemColors.MenuHighlight;
            lblPreviewTotal.Location = new Point(6, 449);
            lblPreviewTotal.Name = "lblPreviewTotal";
            lblPreviewTotal.Size = new Size(246, 22);
            lblPreviewTotal.TabIndex = 1;
            lblPreviewTotal.Text = "Tahmini Tutar: 0,00 TL";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(chkGlass);
            groupBox3.Controls.Add(chkBackup);
            groupBox3.Location = new Point(6, 310);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(267, 125);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Ek Hizmetler";
            // 
            // chkGlass
            // 
            chkGlass.AutoSize = true;
            chkGlass.Location = new Point(6, 72);
            chkGlass.Name = "chkGlass";
            chkGlass.Size = new Size(177, 24);
            chkGlass.TabIndex = 2;
            chkGlass.Text = "Koruyucu Cam(+50TL)";
            chkGlass.UseVisualStyleBackColor = true;
            chkGlass.Click += PreviewInput_Changed;
            // 
            // chkBackup
            // 
            chkBackup.AutoSize = true;
            chkBackup.Location = new Point(6, 42);
            chkBackup.Name = "chkBackup";
            chkBackup.Size = new Size(183, 24);
            chkBackup.TabIndex = 1;
            chkBackup.Text = "Veri Yedekleme(+80TL)";
            chkBackup.UseVisualStyleBackColor = true;
            chkBackup.Click += PreviewInput_Changed;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rdoExpress);
            groupBox2.Controls.Add(rdoStandard);
            groupBox2.Location = new Point(6, 207);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(267, 97);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Servis Önceliği";
            // 
            // rdoExpress
            // 
            rdoExpress.AutoSize = true;
            rdoExpress.Location = new Point(129, 45);
            rdoExpress.Name = "rdoExpress";
            rdoExpress.Size = new Size(97, 24);
            rdoExpress.TabIndex = 2;
            rdoExpress.TabStop = true;
            rdoExpress.Text = "Acil Servis";
            rdoExpress.UseVisualStyleBackColor = true;
            rdoExpress.Click += PreviewInput_Changed;
            // 
            // rdoStandard
            // 
            rdoStandard.AutoSize = true;
            rdoStandard.Location = new Point(6, 45);
            rdoStandard.Name = "rdoStandard";
            rdoStandard.Size = new Size(86, 24);
            rdoStandard.TabIndex = 1;
            rdoStandard.TabStop = true;
            rdoStandard.Text = "Standart";
            rdoStandard.UseVisualStyleBackColor = true;
            rdoStandard.Click += PreviewInput_Changed;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(144, 158);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(52, 27);
            txtQuantity.TabIndex = 5;
            txtQuantity.Text = "1";
            txtQuantity.Click += PreviewInput_Changed;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 161);
            label4.Name = "label4";
            label4.Size = new Size(132, 20);
            label4.TabIndex = 1;
            label4.Text = "Parça/İşlem Adedi:";
            // 
            // cmbCustomerType
            // 
            cmbCustomerType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomerType.FormattingEnabled = true;
            cmbCustomerType.Location = new Point(105, 113);
            cmbCustomerType.Name = "cmbCustomerType";
            cmbCustomerType.Size = new Size(168, 28);
            cmbCustomerType.TabIndex = 4;
            cmbCustomerType.Click += PreviewInput_Changed;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 116);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 1;
            label3.Text = "Müşteri Tipi:";
            // 
            // cmbService
            // 
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.FormattingEnabled = true;
            cmbService.Location = new Point(105, 75);
            cmbService.Name = "cmbService";
            cmbService.Size = new Size(168, 28);
            cmbService.TabIndex = 1;
            cmbService.Click += PreviewInput_Changed;
            // 
            // txtCustomer
            // 
            txtCustomer.Location = new Point(105, 39);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.Size = new Size(168, 27);
            txtCustomer.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 78);
            label2.Name = "label2";
            label2.Size = new Size(93, 20);
            label2.TabIndex = 2;
            label2.Text = "Hizmet Türü:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 42);
            label1.Name = "label1";
            label1.Size = new Size(88, 20);
            label1.TabIndex = 1;
            label1.Text = "Müşteri Adı:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnSortOrders);
            groupBox4.Controls.Add(btnUndoDelete);
            groupBox4.Controls.Add(btnDeleteOrder);
            groupBox4.Controls.Add(lstOrders);
            groupBox4.Controls.Add(txtSearch);
            groupBox4.Controls.Add(label5);
            groupBox4.Location = new Point(307, 12);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(386, 529);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Text = "CANLI İŞ EMİRLERİ";
            // 
            // btnSortOrders
            // 
            btnSortOrders.Location = new Point(142, 447);
            btnSortOrders.Name = "btnSortOrders";
            btnSortOrders.Size = new Size(86, 26);
            btnSortOrders.TabIndex = 5;
            btnSortOrders.Text = "Sırala(A-Z)";
            btnSortOrders.UseVisualStyleBackColor = true;
            btnSortOrders.Click += btnSortOrders_Click;
            // 
            // btnUndoDelete
            // 
            btnUndoDelete.Location = new Point(254, 447);
            btnUndoDelete.Name = "btnUndoDelete";
            btnUndoDelete.Size = new Size(90, 26);
            btnUndoDelete.TabIndex = 4;
            btnUndoDelete.Text = "Geri Al";
            btnUndoDelete.UseVisualStyleBackColor = true;
            btnUndoDelete.Click += btnUndoDelete_Click;
            // 
            // btnDeleteOrder
            // 
            btnDeleteOrder.Location = new Point(17, 447);
            btnDeleteOrder.Name = "btnDeleteOrder";
            btnDeleteOrder.Size = new Size(96, 26);
            btnDeleteOrder.TabIndex = 3;
            btnDeleteOrder.Text = "Seçileni Sil";
            btnDeleteOrder.UseVisualStyleBackColor = true;
            btnDeleteOrder.Click += btnDeleteOrder_Click;
            // 
            // lstOrders
            // 
            lstOrders.FormattingEnabled = true;
            lstOrders.Location = new Point(6, 96);
            lstOrders.Name = "lstOrders";
            lstOrders.Size = new Size(374, 324);
            lstOrders.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(152, 35);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(164, 27);
            txtSearch.TabIndex = 1;
            txtSearch.Click += txtSearch_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 42);
            label5.Name = "label5";
            label5.Size = new Size(144, 20);
            label5.TabIndex = 0;
            label5.Text = "Arama (Müşteri adı):";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(groupBox6);
            groupBox5.Controls.Add(btnCallNext);
            groupBox5.Controls.Add(lblQueueCount);
            groupBox5.Controls.Add(lblNextCustomer);
            groupBox5.Location = new Point(699, 12);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(394, 529);
            groupBox5.TabIndex = 2;
            groupBox5.TabStop = false;
            groupBox5.Text = "Müşteri Sırası";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(btnCalculateStats);
            groupBox6.Controls.Add(lblStats);
            groupBox6.Location = new Point(6, 179);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(382, 344);
            groupBox6.TabIndex = 3;
            groupBox6.TabStop = false;
            groupBox6.Text = "İSTATİSTİKLER VE RAPORLAR";
            // 
            // btnCalculateStats
            // 
            btnCalculateStats.Location = new Point(50, 309);
            btnCalculateStats.Name = "btnCalculateStats";
            btnCalculateStats.Size = new Size(213, 29);
            btnCalculateStats.TabIndex = 1;
            btnCalculateStats.Text = "İstatistik ve Hedef Raporu";
            btnCalculateStats.UseVisualStyleBackColor = true;
            btnCalculateStats.Click += btnCalculateStats_Click;
            // 
            // lblStats
            // 
            lblStats.AutoSize = true;
            lblStats.Location = new Point(6, 41);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(15, 20);
            lblStats.TabIndex = 0;
            lblStats.Text = "-";
            // 
            // btnCallNext
            // 
            btnCallNext.Location = new Point(6, 116);
            btnCallNext.Name = "btnCallNext";
            btnCallNext.Size = new Size(225, 29);
            btnCallNext.TabIndex = 2;
            btnCallNext.Text = "Sıradaki Müşteriyi Çağır";
            btnCallNext.UseVisualStyleBackColor = true;
            btnCallNext.Click += btnCallNext_Click;
            // 
            // lblQueueCount
            // 
            lblQueueCount.AutoSize = true;
            lblQueueCount.Location = new Point(6, 83);
            lblQueueCount.Name = "lblQueueCount";
            lblQueueCount.Size = new Size(149, 20);
            lblQueueCount.TabIndex = 1;
            lblQueueCount.Text = "Bekleyen Sayısı: 0 kişi";
            // 
            // lblNextCustomer
            // 
            lblNextCustomer.AutoSize = true;
            lblNextCustomer.Location = new Point(6, 42);
            lblNextCustomer.Name = "lblNextCustomer";
            lblNextCustomer.Size = new Size(128, 20);
            lblNextCustomer.TabIndex = 0;
            lblNextCustomer.Text = "Sıradaki Müşteri: -";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1117, 553);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Teknik Servis Yönetimi";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            Shown += Form1_Shown;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private TextBox txtCustomer;
        private Label label4;
        private ComboBox cmbCustomerType;
        private Label label3;
        private ComboBox cmbService;
        private GroupBox groupBox3;
        private CheckBox chkGlass;
        private CheckBox chkBackup;
        private GroupBox groupBox2;
        private RadioButton rdoExpress;
        private RadioButton rdoStandard;
        private TextBox txtQuantity;
        private Label lblPreviewTotal;
        private Button btnAddOrder;
        private GroupBox groupBox4;
        private Button btnSortOrders;
        private Button btnUndoDelete;
        private Button btnDeleteOrder;
        private ListBox lstOrders;
        private TextBox txtSearch;
        private Label label5;
        private GroupBox groupBox5;
        private Label lblNextCustomer;
        private GroupBox groupBox6;
        private Button btnCalculateStats;
        private Label lblStats;
        private Button btnCallNext;
        private Label lblQueueCount;
    }
}
