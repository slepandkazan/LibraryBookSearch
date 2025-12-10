namespace forms_modelirovamiye
{
    partial class MainForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.goToSearchButton = new System.Windows.Forms.Button();
            this.goToAdminButton = new System.Windows.Forms.Button();
            this.goToExitButton = new System.Windows.Forms.Button();
            this.testBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(16, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(254, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "Omniscient Readers";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(273, 59);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(655, 143);
            this.label2.TabIndex = 3;
            this.label2.Text = "Система поиска книг среди библиотек г. Нижнего Новгорода";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // goToSearchButton
            // 
            this.goToSearchButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.goToSearchButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.goToSearchButton.ForeColor = System.Drawing.Color.Snow;
            this.goToSearchButton.Location = new System.Drawing.Point(387, 255);
            this.goToSearchButton.Margin = new System.Windows.Forms.Padding(4);
            this.goToSearchButton.Name = "goToSearchButton";
            this.goToSearchButton.Size = new System.Drawing.Size(396, 76);
            this.goToSearchButton.TabIndex = 16;
            this.goToSearchButton.Text = "Поиск книг";
            this.goToSearchButton.UseVisualStyleBackColor = false;
            this.goToSearchButton.Click += new System.EventHandler(this.goToSearchButton_Click);
            // 
            // goToAdminButton
            // 
            this.goToAdminButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.goToAdminButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.goToAdminButton.ForeColor = System.Drawing.Color.Snow;
            this.goToAdminButton.Location = new System.Drawing.Point(387, 374);
            this.goToAdminButton.Margin = new System.Windows.Forms.Padding(4);
            this.goToAdminButton.Name = "goToAdminButton";
            this.goToAdminButton.Size = new System.Drawing.Size(396, 76);
            this.goToAdminButton.TabIndex = 17;
            this.goToAdminButton.Text = "Администрирование";
            this.goToAdminButton.UseVisualStyleBackColor = false;
            this.goToAdminButton.Click += new System.EventHandler(this.goToAdminButton_Click);
            // 
            // goToExitButton
            // 
            this.goToExitButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.goToExitButton.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.goToExitButton.ForeColor = System.Drawing.Color.Snow;
            this.goToExitButton.Location = new System.Drawing.Point(387, 484);
            this.goToExitButton.Margin = new System.Windows.Forms.Padding(4);
            this.goToExitButton.Name = "goToExitButton";
            this.goToExitButton.Size = new System.Drawing.Size(396, 76);
            this.goToExitButton.TabIndex = 18;
            this.goToExitButton.Text = "Выход";
            this.goToExitButton.UseVisualStyleBackColor = false;
            this.goToExitButton.Click += new System.EventHandler(this.goToExitButton_Click);
            // 
            // testBtn
            // 
            this.testBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.testBtn.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.testBtn.ForeColor = System.Drawing.Color.Snow;
            this.testBtn.Location = new System.Drawing.Point(932, 562);
            this.testBtn.Margin = new System.Windows.Forms.Padding(4);
            this.testBtn.Name = "testBtn";
            this.testBtn.Size = new System.Drawing.Size(202, 58);
            this.testBtn.TabIndex = 19;
            this.testBtn.Text = "Поиск книг";
            this.testBtn.UseVisualStyleBackColor = false;
            this.testBtn.Click += new System.EventHandler(this.testBtn_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(1231, 736);
            this.Controls.Add(this.testBtn);
            this.Controls.Add(this.goToExitButton);
            this.Controls.Add(this.goToAdminButton);
            this.Controls.Add(this.goToSearchButton);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button goToSearchButton;
        private System.Windows.Forms.Button goToAdminButton;
        private System.Windows.Forms.Button goToExitButton;
        private System.Windows.Forms.Button testBtn;
    }
}