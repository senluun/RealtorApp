using MySql.Data.MySqlClient;
using Rieltorskaya_kontora.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Rieltorskaya_kontora
{
    public partial class Spros : Form
    {
        public Spros()
        {
            InitializeComponent();
        }

        private void Spros_Load(object sender, EventArgs e)
        {

        }

        public MySqlConnection connect;
        public MySqlCommand command;
        public string connectDB = "server=" + Settings.Default["server"].ToString() + "; port=" + Settings.Default["port"].ToString() + "; username=" + Settings.Default["user"].ToString() + "; password=" + Settings.Default["pass"].ToString() + "; database= rieltorskaya_kontora";
        public System.Data.DataSet dataset;

        private void Zapros_button_Click(object sender, EventArgs e)
        {
            try
            {
                connect = new MySqlConnection(connectDB);
                connect.Open();
                MessageBox.Show("Подключение к базе данных прошло успешно!");
                connect.Close();
            }
            catch
            {
                MessageBox.Show("Нет подключения к базе данных!");
            }
        }

        private void ShowDB_Button_Click(object sender, EventArgs e)
        {
            try
            {
                string script = "SELECT * FROM rieltorskaya_kontora.spros;";
                connect = new MySqlConnection(connectDB);
                connect.Open();
                MySqlDataAdapter data = new MySqlDataAdapter(script, connectDB);
                System.Data.DataTable table = new System.Data.DataTable();
                data.Fill(table);
                dataGridView1.DataSource = table;
                connect.Close();
            }
            catch
            {
                MessageBox.Show("Connection lost!");
            }
        }

        private void Run_Button_Click(object sender, EventArgs e)
        {
            try
            {
                string script = Run_Box.Text;
                connect = new MySqlConnection(connectDB);
                connect.Open();
                MySqlDataAdapter data = new MySqlDataAdapter(script, connectDB);
                System.Data.DataTable table = new System.Data.DataTable();
                data.Fill(table);
                dataGridView1.DataSource = table;
                connect.Close();
            }
            catch
            {
                MessageBox.Show("INCORRECT!");
            }
        }

        private void back_button_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void filter_button_Click(object sender, EventArgs e)
        {
            try
            {
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = "Convert(" + filter_box.Text + ",'System.String') like '" + filter_box2.Text.Trim() + "%'";

            }
            catch
            {
                MessageBox.Show("Неверный запрос! Повторите попытку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void insert_button_Click(object sender, EventArgs e)
        {
            try
            {
                string script = "insert into spros(Код_спроса, Тип_объекта, Район, Район1, Район2, Колво_этажей_от, Колво_этажей_до, Этаж_от, Этаж_до, Колво_комнат_от, Колво_комнат_до, Площадь_от, Площадь_до, Цена_от, Цена_до, Клиенты, Актуальность) values (" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','" + textBox7.Text + "','" + textBox8.Text + "','" + textBox9.Text + "','" + textBox10.Text + "','" + textBox11.Text + "','" + textBox12.Text + "','" + textBox13.Text + "','" + textBox14.Text + "','" + textBox15.Text + "','" + textBox16.Text + "','" + textBox17.Text + "')";
                connect = new MySqlConnection(connectDB);
                connect.Open();
                MySqlDataAdapter data = new MySqlDataAdapter(script, connectDB);
                System.Data.DataTable table = new System.Data.DataTable();
                data.Fill(table);
                dataGridView1.DataSource = table;
                connect.Close();
            }
            catch
            {
                MessageBox.Show("INCORRECT!");
            }
        }

        private void update_button_Click(object sender, EventArgs e)
        {
            try
            {
                string script = "update spros set Тип_объекта='" + textBox2.Text + "',Район='" + textBox3.Text + "',Район1='" + textBox4.Text + "',Район2='" + textBox5.Text + "',Колво_этажей_от='" + textBox6.Text + "',Колво_этажей_до='" + textBox7.Text + "',Этаж_от='" + textBox8.Text + "',Этаж_до='" + textBox9.Text + "',Колво_комнат_от='" + textBox10.Text + "',Колво_комнат_до='" + textBox11.Text + "',Площадь_от='" + textBox12.Text + "',Площадь_до='" + textBox13.Text + "' ,Цена_от='" + textBox14.Text + "' ,Цена_до='" + textBox15.Text + "',Клиенты='" + textBox16.Text + "',Актуальность='" + textBox17.Text + "' where Код_спроса=" + textBox1.Text + "";
                connect = new MySqlConnection(connectDB);
                connect.Open();
                MySqlDataAdapter data = new MySqlDataAdapter(script, connectDB);
                System.Data.DataTable table = new System.Data.DataTable();
                data.Fill(table);
                dataGridView1.DataSource = table;
                connect.Close();
            }
            catch
            {
                MessageBox.Show("INCORRECT!");
            }
        }

        private void delete_button_Click(object sender, EventArgs e)
        {
            try
            {
                string script = "delete from spros where Код_спроса=" + textBox1.Text;
                connect = new MySqlConnection(connectDB);
                connect.Open();
                MySqlDataAdapter data = new MySqlDataAdapter(script, connectDB);
                System.Data.DataTable table = new System.Data.DataTable();
                data.Fill(table);
                dataGridView1.DataSource = table;
                connect.Close();
            }
            catch
            {
                MessageBox.Show("INCORRECT!");
            }
        }
    }
}
