namespace Finaltest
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
            Load += Form1_Load;
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picEmployee = new PictureBox();
            btnBrowse = new Button();
            btnUpload = new Button();
            btnFirst = new Button();
            btnNext = new Button();
            btnPrev = new Button();
            btnLast = new Button();
            btnNewBlank = new Button();
            btnSaveNew = new Button();
            btnUpdate = new Button();
            panel2 = new Panel();
            dgvTerritories = new DataGridView();
            label1 = new Label();
            lblShow = new Label();
            txtHD = new TextBox();
            label7 = new Label();
            txtBirth = new TextBox();
            txtTitle = new TextBox();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtEmployeeID = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)picEmployee).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTerritories).BeginInit();
            SuspendLayout();
            // 
            // picEmployee
            // 
            picEmployee.BackColor = SystemColors.ActiveCaption;
            picEmployee.Location = new Point(604, 12);
            picEmployee.Name = "picEmployee";
            picEmployee.Size = new Size(202, 211);
            picEmployee.TabIndex = 0;
            picEmployee.TabStop = false;
            // 
            // btnBrowse
            // 
            btnBrowse.Font = new Font("Microsoft JhengHei UI", 16F);
            btnBrowse.Location = new Point(585, 245);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(107, 39);
            btnBrowse.TabIndex = 1;
            btnBrowse.Text = "瀏覽";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnUpload
            // 
            btnUpload.Font = new Font("Microsoft JhengHei UI", 16F);
            btnUpload.Location = new Point(724, 245);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(107, 39);
            btnUpload.TabIndex = 2;
            btnUpload.Text = "上傳";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // btnFirst
            // 
            btnFirst.Font = new Font("Microsoft JhengHei UI", 14F);
            btnFirst.Location = new Point(10, 307);
            btnFirst.Name = "btnFirst";
            btnFirst.Size = new Size(106, 48);
            btnFirst.TabIndex = 3;
            btnFirst.Text = "第一筆";
            btnFirst.UseVisualStyleBackColor = true;
            btnFirst.Click += btnFirst_Click;
            // 
            // btnNext
            // 
            btnNext.Font = new Font("Microsoft JhengHei UI", 14F);
            btnNext.Location = new Point(260, 307);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(106, 48);
            btnNext.TabIndex = 4;
            btnNext.Text = "下一筆";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrev
            // 
            btnPrev.Font = new Font("Microsoft JhengHei UI", 14F);
            btnPrev.Location = new Point(131, 307);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(106, 48);
            btnPrev.TabIndex = 5;
            btnPrev.Text = "上一筆";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnLast
            // 
            btnLast.Font = new Font("Microsoft JhengHei UI", 14F);
            btnLast.Location = new Point(374, 307);
            btnLast.Name = "btnLast";
            btnLast.Size = new Size(106, 48);
            btnLast.TabIndex = 6;
            btnLast.Text = "最後一筆";
            btnLast.UseVisualStyleBackColor = true;
            btnLast.Click += btnLast_Click;
            // 
            // btnNewBlank
            // 
            btnNewBlank.Font = new Font("Microsoft JhengHei UI", 14F);
            btnNewBlank.Location = new Point(486, 307);
            btnNewBlank.Name = "btnNewBlank";
            btnNewBlank.Size = new Size(112, 48);
            btnNewBlank.TabIndex = 7;
            btnNewBlank.Text = "新增空白";
            btnNewBlank.UseVisualStyleBackColor = true;
            btnNewBlank.Click += btnNewBlank_Click;
            // 
            // btnSaveNew
            // 
            btnSaveNew.Font = new Font("Microsoft JhengHei UI", 14F);
            btnSaveNew.Location = new Point(604, 307);
            btnSaveNew.Name = "btnSaveNew";
            btnSaveNew.Size = new Size(112, 48);
            btnSaveNew.TabIndex = 8;
            btnSaveNew.Text = "新增存檔";
            btnSaveNew.UseVisualStyleBackColor = true;
            btnSaveNew.Click += btnSaveNew_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Microsoft JhengHei UI", 14F);
            btnUpdate.Location = new Point(724, 307);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 48);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "更新資料";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(128, 255, 255);
            panel2.BackgroundImageLayout = ImageLayout.None;
            panel2.Controls.Add(dgvTerritories);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 388);
            panel2.Name = "panel2";
            panel2.Size = new Size(891, 145);
            panel2.TabIndex = 11;
            // 
            // dgvTerritories
            // 
            dgvTerritories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTerritories.Location = new Point(131, 24);
            dgvTerritories.Name = "dgvTerritories";
            dgvTerritories.Size = new Size(719, 109);
            dgvTerritories.TabIndex = 1;
            dgvTerritories.CellContentClick += dgvTerritories_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 24);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 0;
            label1.Text = "顯示資料";
            // 
            // lblShow
            // 
            lblShow.AutoSize = true;
            lblShow.BackColor = SystemColors.ActiveCaption;
            lblShow.Location = new Point(312, 260);
            lblShow.Name = "lblShow";
            lblShow.Size = new Size(52, 15);
            lblShow.TabIndex = 25;
            lblShow.Text = "lblShow";
            lblShow.Click += lblShow_Click;
            // 
            // txtHD
            // 
            txtHD.Location = new Point(374, 203);
            txtHD.Name = "txtHD";
            txtHD.Size = new Size(147, 23);
            txtHD.TabIndex = 24;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(307, 206);
            label7.Name = "label7";
            label7.Size = new Size(57, 15);
            label7.TabIndex = 23;
            label7.Text = "HireDate";
            // 
            // txtBirth
            // 
            txtBirth.Location = new Point(374, 140);
            txtBirth.Name = "txtBirth";
            txtBirth.Size = new Size(147, 23);
            txtBirth.TabIndex = 22;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(374, 72);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(147, 23);
            txtTitle.TabIndex = 21;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(107, 200);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(147, 23);
            txtFirstName.TabIndex = 20;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(107, 140);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(147, 23);
            txtLastName.TabIndex = 19;
            // 
            // txtEmployeeID
            // 
            txtEmployeeID.Location = new Point(107, 72);
            txtEmployeeID.Name = "txtEmployeeID";
            txtEmployeeID.ReadOnly = true;
            txtEmployeeID.Size = new Size(147, 23);
            txtEmployeeID.TabIndex = 18;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(305, 140);
            label6.Name = "label6";
            label6.Size = new Size(59, 15);
            label6.TabIndex = 14;
            label6.Text = "BirthDate";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(307, 75);
            label5.Name = "label5";
            label5.Size = new Size(31, 15);
            label5.TabIndex = 13;
            label5.Text = "Title";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 203);
            label4.Name = "label4";
            label4.Size = new Size(64, 15);
            label4.TabIndex = 12;
            label4.Text = "FirstName";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 140);
            label3.Name = "label3";
            label3.Size = new Size(64, 15);
            label3.TabIndex = 11;
            label3.Text = "LastName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 77);
            label2.Name = "label2";
            label2.Size = new Size(76, 15);
            label2.TabIndex = 10;
            label2.Text = "EmployeeID";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(891, 533);
            Controls.Add(btnSaveNew);
            Controls.Add(lblShow);
            Controls.Add(panel2);
            Controls.Add(btnUpload);
            Controls.Add(picEmployee);
            Controls.Add(btnNext);
            Controls.Add(txtEmployeeID);
            Controls.Add(btnUpdate);
            Controls.Add(txtLastName);
            Controls.Add(label6);
            Controls.Add(btnBrowse);
            Controls.Add(txtFirstName);
            Controls.Add(txtHD);
            Controls.Add(label5);
            Controls.Add(btnNewBlank);
            Controls.Add(txtTitle);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(btnLast);
            Controls.Add(label3);
            Controls.Add(btnPrev);
            Controls.Add(btnFirst);
            Controls.Add(txtBirth);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picEmployee).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTerritories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        
        private Button btnBrowse;
        private Button btnUpload;
        private Button btnFirst;
        private Button btnNext;
        private Button btnPrev;
        private Button btnLast;
        private PictureBox picEmployee;
        private Button btnNewBlank;
        private Button btnSaveNew;
        private Button btnUpdate;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtBirth;
        private TextBox txtTitle; 
        private TextBox txtEmployeeID;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private Label label7;
        private TextBox txtHD;
        private DataGridView dgvTerritories;
        private Label lblShow;

    }
}
