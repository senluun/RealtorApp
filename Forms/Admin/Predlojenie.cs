using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Rieltorskaya_kontora.Properties;

namespace Rieltorskaya_kontora
{
    public partial class Predlojenie : Form
    {
        public Predlojenie()
        {
            InitializeComponent();
        }

        private void Predlojenie_Load(object sender, EventArgs e)
        {
            
        }

        public MySqlConnection connect;
        public MySqlCommand command;
        public string connectDB = "server=" + Settings.Default["server"].ToString() + "; port=" + Settings.Default["port"].ToString() + "; username=" + Settings.Default["user"].ToString() + "; password=" + Settings.Default["pass"].ToString() + "; database= rieltorskaya_kontora";
        public System.Data.DataSet dataset;

        private void Client_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Run_Box(object sender, EventArgs e)
        {

        }

        private void back_button_Click_1(object sender, EventArgs e)
        {
            this.Close();
            
        }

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
                string script = "SELECT * FROM rieltorskaya_kontora.predlojenie;";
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
                string script = Run_Box1.Text;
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

        private void label6_Click(object sender, EventArgs e)
        {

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
                string script = "insert into predlojenie(Код_предложения, Тип_объекта, Районы, Адрес, Колво_этажей, Этаж, Колво_комнат, Площадь, Хозпостройки, Описание, Стоимость, Продавец, Актуальность) values (" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "','" + textBox6.Text + "','" + textBox7.Text + "','" + textBox8.Text + "','" + textBox9.Text + "','" + textBox10.Text + "','" + textBox11.Text + "','" + textBox12.Text + "','" + textBox13.Text + "')";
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
                string script = "update predlojenie set Тип_объекта='" + textBox2.Text + "',Районы='" + textBox3.Text + "',Адрес='" + textBox4.Text + "',Колво_этажей='" + textBox5.Text + "',Этаж='" + textBox6.Text + "',Колво_комнат='" + textBox7.Text + "',Площадь='" + textBox8.Text + "',Хозпостройки='" + textBox9.Text + "',Описание='" + textBox10.Text + "',Стоимость='" + textBox11.Text + "',Продавец='" + textBox12.Text + "',Актуальность='" + textBox13.Text +  "' where Код_предложения=" + textBox1.Text + "";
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
                string script = "delete from predlojenie where Код_предложения=" + textBox1.Text;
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
