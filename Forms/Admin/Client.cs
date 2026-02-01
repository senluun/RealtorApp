using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using Rieltorskaya_kontora.Properties;
using System.Data.SqlClient;

namespace Rieltorskaya_kontora
{
    public partial class Client : Form
    {
        public Client()
        {
            InitializeComponent();
        }

        public MySqlConnection connect;
        public MySqlCommand command;
        public string connectDB = "server=" + Settings.Default["server"].ToString() + "; port=" + Settings.Default["port"].ToString() + "; username=" + Settings.Default["user"].ToString() + "; password=" + Settings.Default["pass"].ToString() + "; database= rieltorskaya_kontora";
        public System.Data.DataSet dataset;

        private void Client_Load(object sender, EventArgs e)
        {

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
                string script = "SELECT * FROM rieltorskaya_kontora.clients;";
                connect = new MySqlConnection(connectDB);
                connect.Open();
                MySqlDataAdapter data = new MySqlDataAdapter(script,connectDB);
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Run_Box_TextChanged(object sender, EventArgs e)
        {

        }

       

        private void Client_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void insert_button_Click(object sender, EventArgs e)
        {
            try
            {
                string script = "insert into clients(Код_клиента, ФИО, Серия, Тел) values (" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "')";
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
                string script = "update clients set ФИО='" + textBox2.Text + "',Серия='" + textBox3.Text + "',Тел='" + textBox4.Text + "' where Код_клиента=" + textBox1.Text + "";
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
                string script = "delete from clients where Код_клиента=" + textBox1.Text;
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
