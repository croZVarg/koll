namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.cbSchools = new System.Windows.Forms.ComboBox();
            this.dgvMain = new System.Windows.Forms.DataGridView();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.tbFio = new System.Windows.Forms.TextBox();
            this.tbGrade = new System.Windows.Forms.TextBox();
            this.tbPerf = new System.Windows.Forms.TextBox();
            this.btnAddStudent = new System.Windows.Forms.Button();
            this.btnPass = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).BeginInit();
            this.SuspendLayout();
            // 
            // cbSchools
            // 
            this.cbSchools.FormattingEnabled = true;
            this.cbSchools.Location = new System.Drawing.Point(12, 12);
            this.cbSchools.Name = "cbSchools";
            this.cbSchools.Size = new System.Drawing.Size(280, 21);
            this.cbSchools.TabIndex = 0;
            this.cbSchools.SelectedIndexChanged += new System.EventHandler(this.cbSchools_SelectedIndexChanged_1);
            // 
            // dgvMain
            // 
            this.dgvMain.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMain.Location = new System.Drawing.Point(525, 12);
            this.dgvMain.Name = "dgvMain";
            this.dgvMain.Size = new System.Drawing.Size(649, 720);
            this.dgvMain.TabIndex = 1;
            this.dgvMain.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMain_CellContentClick);
            // 
            // btnShowAll
            // 
            this.btnShowAll.Location = new System.Drawing.Point(298, 12);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(221, 60);
            this.btnShowAll.TabIndex = 2;
            this.btnShowAll.Text = "Показать учеников";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click_1);
            // 
            // tbFio
            // 
            this.tbFio.Location = new System.Drawing.Point(12, 115);
            this.tbFio.Name = "tbFio";
            this.tbFio.Size = new System.Drawing.Size(232, 20);
            this.tbFio.TabIndex = 3;
            this.tbFio.TextChanged += new System.EventHandler(this.tbFio_TextChanged);
            // 
            // tbGrade
            // 
            this.tbGrade.Location = new System.Drawing.Point(12, 160);
            this.tbGrade.Name = "tbGrade";
            this.tbGrade.Size = new System.Drawing.Size(232, 20);
            this.tbGrade.TabIndex = 4;
            this.tbGrade.TextChanged += new System.EventHandler(this.tbGrade_TextChanged);
            // 
            // tbPerf
            // 
            this.tbPerf.Location = new System.Drawing.Point(12, 202);
            this.tbPerf.Name = "tbPerf";
            this.tbPerf.Size = new System.Drawing.Size(232, 20);
            this.tbPerf.TabIndex = 5;
            this.tbPerf.TextChanged += new System.EventHandler(this.tbPerf_TextChanged);
            // 
            // btnAddStudent
            // 
            this.btnAddStudent.Location = new System.Drawing.Point(298, 115);
            this.btnAddStudent.Name = "btnAddStudent";
            this.btnAddStudent.Size = new System.Drawing.Size(155, 52);
            this.btnAddStudent.TabIndex = 6;
            this.btnAddStudent.Text = "Добавить ученика";
            this.btnAddStudent.UseVisualStyleBackColor = true;
            this.btnAddStudent.Click += new System.EventHandler(this.btnAddStudent_Click_1);
            // 
            // btnPass
            // 
            this.btnPass.Location = new System.Drawing.Point(298, 174);
            this.btnPass.Name = "btnPass";
            this.btnPass.Size = new System.Drawing.Size(155, 48);
            this.btnPass.TabIndex = 7;
            this.btnPass.Text = "Перевести в следующий класс";
            this.btnPass.UseVisualStyleBackColor = true;
            this.btnPass.Click += new System.EventHandler(this.btnPass_Click_1);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(12, 683);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 69);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(158, 683);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(140, 69);
            this.btnLoad.TabIndex = 9;
            this.btnLoad.Text = "Загрузить";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1186, 764);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnPass);
            this.Controls.Add(this.btnAddStudent);
            this.Controls.Add(this.tbPerf);
            this.Controls.Add(this.tbGrade);
            this.Controls.Add(this.tbFio);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.dgvMain);
            this.Controls.Add(this.cbSchools);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMain)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbSchools;
        private System.Windows.Forms.DataGridView dgvMain;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.TextBox tbFio;
        private System.Windows.Forms.TextBox tbGrade;
        private System.Windows.Forms.TextBox tbPerf;
        private System.Windows.Forms.Button btnAddStudent;
        private System.Windows.Forms.Button btnPass;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLoad;
    }
}

