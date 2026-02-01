namespace Rieltorskaya_kontora
{
    partial class UserPredlojenie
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
            this.back_button = new System.Windows.Forms.Button();
            this.ShowDB_Button = new System.Windows.Forms.Button();
            this.Zapros_button = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.filter_box = new System.Windows.Forms.TextBox();
            this.filter_button = new System.Windows.Forms.Button();
            this.filter_box2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(444, 39);
            this.label1.TabIndex = 19;
            this.label1.Text = "База данных предложения";
            // 
            // back_button
            // 
            this.back_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.back_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.back_button.Location = new System.Drawing.Point(994, 324);
            this.back_button.Name = "back_button";
            this.back_button.Size = new System.Drawing.Size(177, 53);
            this.back_button.TabIndex = 18;
            this.back_button.Text = "Назад ->";
            this.back_button.UseVisualStyleBackColor = true;
            this.back_button.Click += new System.EventHandler(this.back_button_Click);
            // 
            // ShowDB_Button
            // 
            this.ShowDB_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ShowDB_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.ShowDB_Button.Location = new System.Drawing.Point(246, 324);
            this.ShowDB_Button.Name = "ShowDB_Button";
            this.ShowDB_Button.Size = new System.Drawing.Size(253, 51);
            this.ShowDB_Button.TabIndex = 15;
            this.ShowDB_Button.Text = "Показать таблицу";
            this.ShowDB_Button.UseVisualStyleBackColor = true;
            this.ShowDB_Button.Click += new System.EventHandler(this.ShowDB_Button_Click);
            // 
            // Zapros_button
            // 
            this.Zapros_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Zapros_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Zapros_button.Location = new System.Drawing.Point(14, 324);
            this.Zapros_button.Name = "Zapros_button";
            this.Zapros_button.Size = new System.Drawing.Size(226, 52);
            this.Zapros_button.TabIndex = 14;
            this.Zapros_button.Text = "Подключение";
            this.Zapros_button.UseVisualStyleBackColor = true;
            this.Zapros_button.Click += new System.EventHandler(this.Zapros_button_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(14, 58);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1157, 260);
            this.dataGridView1.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label2.Location = new System.Drawing.Point(12, 390);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 39);
            this.label2.TabIndex = 20;
            this.label2.Text = "Фильтрация";
            // 
            // filter_box
            // 
            this.filter_box.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.filter_box.Location = new System.Drawing.Point(14, 491);
            this.filter_box.Multiline = true;
            this.filter_box.Name = "filter_box";
            this.filter_box.Size = new System.Drawing.Size(314, 41);
            this.filter_box.TabIndex = 21;
            this.filter_box.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // filter_button
            // 
            this.filter_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.filter_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F);
            this.filter_button.Location = new System.Drawing.Point(830, 480);
            this.filter_button.Name = "filter_button";
            this.filter_button.Size = new System.Drawing.Size(341, 52);
            this.filter_button.TabIndex = 22;
            this.filter_button.Text = "Показать результаты";
            this.filter_button.UseVisualStyleBackColor = true;
            this.filter_button.Click += new System.EventHandler(this.filter_button_Click);
            // 
            // filter_box2
            // 
            this.filter_box2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.filter_box2.Location = new System.Drawing.Point(334, 491);
            this.filter_box2.Multiline = true;
            this.filter_box2.Name = "filter_box2";
            this.filter_box2.Size = new System.Drawing.Size(479, 41);
            this.filter_box2.TabIndex = 23;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label3.Location = new System.Drawing.Point(7, 449);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 39);
            this.label3.TabIndex = 24;
            this.label3.Text = "Колонка";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label4.Location = new System.Drawing.Point(328, 449);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(171, 39);
            this.label4.TabIndex = 25;
            this.label4.Text = "Значение";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(895, 464);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(270, 13);
            this.label5.TabIndex = 26;
            this.label5.Text = "Для сброса фильтра, нажмите \"показать таблицу\".";
            // 
            // UserPredlojenie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(222)))), ((int)(((byte)(231)))));
            this.ClientSize = new System.Drawing.Size(1177, 544);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.filter_box2);
            this.Controls.Add(this.filter_button);
            this.Controls.Add(this.filter_box);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.back_button);
            this.Controls.Add(this.ShowDB_Button);
            this.Controls.Add(this.Zapros_button);
            this.Controls.Add(this.dataGridView1);
            this.Name = "UserPredlojenie";
            this.Text = "UserPredlojenie";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button back_button;
        private System.Windows.Forms.Button ShowDB_Button;
        private System.Windows.Forms.Button Zapros_button;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox filter_box;
        private System.Windows.Forms.Button filter_button;
        private System.Windows.Forms.TextBox filter_box2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}