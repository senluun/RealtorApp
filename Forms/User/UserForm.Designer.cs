namespace Rieltorskaya_kontora
{
    partial class UserForm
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
            this.label3 = new System.Windows.Forms.Label();
            this.predloj_button = new System.Windows.Forms.Button();
            this.rieltor_button = new System.Windows.Forms.Button();
            this.quite_button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(449, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Добро пожаловать! Вам доступно:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label2.Location = new System.Drawing.Point(13, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(461, 39);
            this.label2.TabIndex = 1;
            this.label2.Text = "Просмотреть предложение:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label3.Location = new System.Drawing.Point(13, 254);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(392, 39);
            this.label3.TabIndex = 2;
            this.label3.Text = "Просмотреть риэторов:";
            // 
            // predloj_button
            // 
            this.predloj_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.predloj_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.predloj_button.Location = new System.Drawing.Point(20, 107);
            this.predloj_button.Name = "predloj_button";
            this.predloj_button.Size = new System.Drawing.Size(454, 83);
            this.predloj_button.TabIndex = 3;
            this.predloj_button.Text = "Предложение";
            this.predloj_button.UseVisualStyleBackColor = true;
            this.predloj_button.Click += new System.EventHandler(this.button1_Click);
            // 
            // rieltor_button
            // 
            this.rieltor_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rieltor_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.rieltor_button.Location = new System.Drawing.Point(20, 296);
            this.rieltor_button.Name = "rieltor_button";
            this.rieltor_button.Size = new System.Drawing.Size(454, 83);
            this.rieltor_button.TabIndex = 4;
            this.rieltor_button.Text = "Риэлторы";
            this.rieltor_button.UseVisualStyleBackColor = true;
            this.rieltor_button.Click += new System.EventHandler(this.rieltor_button_Click);
            // 
            // quite_button
            // 
            this.quite_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.quite_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.quite_button.Location = new System.Drawing.Point(341, 412);
            this.quite_button.Name = "quite_button";
            this.quite_button.Size = new System.Drawing.Size(133, 60);
            this.quite_button.TabIndex = 5;
            this.quite_button.Text = "Выйти";
            this.quite_button.UseVisualStyleBackColor = true;
            this.quite_button.Click += new System.EventHandler(this.quite_button_Click);
            // 
            // UserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(222)))), ((int)(((byte)(231)))));
            this.ClientSize = new System.Drawing.Size(487, 484);
            this.Controls.Add(this.quite_button);
            this.Controls.Add(this.rieltor_button);
            this.Controls.Add(this.predloj_button);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "UserForm";
            this.Text = "UserForm";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.UserForm_FormClosed);
            this.Load += new System.EventHandler(this.UserForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button predloj_button;
        private System.Windows.Forms.Button rieltor_button;
        private System.Windows.Forms.Button quite_button;
    }
}