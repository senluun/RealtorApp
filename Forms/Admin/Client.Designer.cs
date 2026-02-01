namespace Rieltorskaya_kontora
{
    partial class Client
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Zapros_button = new System.Windows.Forms.Button();
            this.ShowDB_Button = new System.Windows.Forms.Button();
            this.Run_Box = new System.Windows.Forms.TextBox();
            this.Run_Button = new System.Windows.Forms.Button();
            this.back_button = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.filter_box2 = new System.Windows.Forms.TextBox();
            this.filter_button = new System.Windows.Forms.Button();
            this.filter_box = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.insert_button = new System.Windows.Forms.Button();
            this.update_button = new System.Windows.Forms.Button();
            this.delete_button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(13, 42);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(775, 260);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Zapros_button
            // 
            this.Zapros_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Zapros_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.Zapros_button.Location = new System.Drawing.Point(12, 414);
            this.Zapros_button.Name = "Zapros_button";
            this.Zapros_button.Size = new System.Drawing.Size(226, 52);
            this.Zapros_button.TabIndex = 1;
            this.Zapros_button.Text = "Подключение";
            this.Zapros_button.UseVisualStyleBackColor = true;
            this.Zapros_button.Click += new System.EventHandler(this.Zapros_button_Click);
            // 
            // ShowDB_Button
            // 
            this.ShowDB_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ShowDB_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.ShowDB_Button.Location = new System.Drawing.Point(244, 414);
            this.ShowDB_Button.Name = "ShowDB_Button";
            this.ShowDB_Button.Size = new System.Drawing.Size(253, 51);
            this.ShowDB_Button.TabIndex = 2;
            this.ShowDB_Button.Text = "Показать таблицу";
            this.ShowDB_Button.UseVisualStyleBackColor = true;
            this.ShowDB_Button.Click += new System.EventHandler(this.ShowDB_Button_Click);
            // 
            // Run_Box
            // 
            this.Run_Box.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.Run_Box.Location = new System.Drawing.Point(12, 308);
            this.Run_Box.Multiline = true;
            this.Run_Box.Name = "Run_Box";
            this.Run_Box.Size = new System.Drawing.Size(775, 100);
            this.Run_Box.TabIndex = 3;
            this.Run_Box.TextChanged += new System.EventHandler(this.Run_Box_TextChanged);
            // 
            // Run_Button
            // 
            this.Run_Button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Run_Button.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.Run_Button.Location = new System.Drawing.Point(793, 357);
            this.Run_Button.Name = "Run_Button";
            this.Run_Button.Size = new System.Drawing.Size(206, 51);
            this.Run_Button.TabIndex = 4;
            this.Run_Button.Text = "Выполнить";
            this.Run_Button.UseVisualStyleBackColor = true;
            this.Run_Button.Click += new System.EventHandler(this.Run_Button_Click);
            // 
            // back_button
            // 
            this.back_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.back_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.back_button.Location = new System.Drawing.Point(1062, 493);
            this.back_button.Name = "back_button";
            this.back_button.Size = new System.Drawing.Size(177, 53);
            this.back_button.TabIndex = 5;
            this.back_button.Text = "Назад ->";
            this.back_button.UseVisualStyleBackColor = true;
            this.back_button.Click += new System.EventHandler(this.back_button_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label1.Location = new System.Drawing.Point(12, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(376, 39);
            this.label1.TabIndex = 6;
            this.label1.Text = "База данных клиентов";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(798, 234);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(270, 13);
            this.label5.TabIndex = 41;
            this.label5.Text = "Для сброса фильтра, нажмите \"показать таблицу\".";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label4.Location = new System.Drawing.Point(794, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(171, 39);
            this.label4.TabIndex = 40;
            this.label4.Text = "Значение";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label3.Location = new System.Drawing.Point(794, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(152, 39);
            this.label3.TabIndex = 39;
            this.label3.Text = "Колонка";
            // 
            // filter_box2
            // 
            this.filter_box2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.filter_box2.Location = new System.Drawing.Point(794, 170);
            this.filter_box2.Multiline = true;
            this.filter_box2.Name = "filter_box2";
            this.filter_box2.Size = new System.Drawing.Size(453, 41);
            this.filter_box2.TabIndex = 38;
            // 
            // filter_button
            // 
            this.filter_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.filter_button.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F);
            this.filter_button.Location = new System.Drawing.Point(794, 250);
            this.filter_button.Name = "filter_button";
            this.filter_button.Size = new System.Drawing.Size(341, 52);
            this.filter_button.TabIndex = 37;
            this.filter_button.Text = "Показать результаты";
            this.filter_button.UseVisualStyleBackColor = true;
            this.filter_button.Click += new System.EventHandler(this.filter_button_Click);
            // 
            // filter_box
            // 
            this.filter_box.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.filter_box.Location = new System.Drawing.Point(794, 84);
            this.filter_box.Multiline = true;
            this.filter_box.Name = "filter_box";
            this.filter_box.Size = new System.Drawing.Size(453, 41);
            this.filter_box.TabIndex = 36;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label2.Location = new System.Drawing.Point(787, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 39);
            this.label2.TabIndex = 35;
            this.label2.Text = "Фильтрация";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 490);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(117, 20);
            this.textBox1.TabIndex = 42;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(135, 490);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(367, 20);
            this.textBox2.TabIndex = 43;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(508, 490);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(170, 20);
            this.textBox3.TabIndex = 44;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(684, 490);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(171, 20);
            this.textBox4.TabIndex = 45;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(9, 473);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 13);
            this.label6.TabIndex = 46;
            this.label6.Text = "Код_клиента";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(132, 474);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 47;
            this.label7.Text = "ФИО";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(505, 473);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(38, 13);
            this.label8.TabIndex = 48;
            this.label8.Text = "Серия";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(681, 473);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(26, 13);
            this.label9.TabIndex = 49;
            this.label9.Text = "Тел";
            // 
            // insert_button
            // 
            this.insert_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.insert_button.Location = new System.Drawing.Point(13, 517);
            this.insert_button.Name = "insert_button";
            this.insert_button.Size = new System.Drawing.Size(116, 30);
            this.insert_button.TabIndex = 50;
            this.insert_button.Text = "INSERT";
            this.insert_button.UseVisualStyleBackColor = true;
            this.insert_button.Click += new System.EventHandler(this.insert_button_Click);
            // 
            // update_button
            // 
            this.update_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.update_button.Location = new System.Drawing.Point(135, 516);
            this.update_button.Name = "update_button";
            this.update_button.Size = new System.Drawing.Size(116, 30);
            this.update_button.TabIndex = 51;
            this.update_button.Text = "UPDATE";
            this.update_button.UseVisualStyleBackColor = true;
            this.update_button.Click += new System.EventHandler(this.update_button_Click);
            // 
            // delete_button
            // 
            this.delete_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.delete_button.Location = new System.Drawing.Point(257, 516);
            this.delete_button.Name = "delete_button";
            this.delete_button.Size = new System.Drawing.Size(116, 30);
            this.delete_button.TabIndex = 52;
            this.delete_button.Text = "DELETE";
            this.delete_button.UseVisualStyleBackColor = true;
            this.delete_button.Click += new System.EventHandler(this.delete_button_Click);
            // 
            // Client
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(222)))), ((int)(((byte)(231)))));
            this.ClientSize = new System.Drawing.Size(1251, 553);
            this.Controls.Add(this.delete_button);
            this.Controls.Add(this.update_button);
            this.Controls.Add(this.insert_button);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.filter_box2);
            this.Controls.Add(this.filter_button);
            this.Controls.Add(this.filter_box);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.back_button);
            this.Controls.Add(this.Run_Button);
            this.Controls.Add(this.Run_Box);
            this.Controls.Add(this.ShowDB_Button);
            this.Controls.Add(this.Zapros_button);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Client";
            this.Text = "Client";
            this.Load += new System.EventHandler(this.Client_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button Zapros_button;
        private System.Windows.Forms.Button ShowDB_Button;
        private System.Windows.Forms.TextBox Run_Box;
        private System.Windows.Forms.Button Run_Button;
        private System.Windows.Forms.Button back_button;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox filter_box2;
        private System.Windows.Forms.Button filter_button;
        private System.Windows.Forms.TextBox filter_box;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button insert_button;
        private System.Windows.Forms.Button update_button;
        private System.Windows.Forms.Button delete_button;
    }
}