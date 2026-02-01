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
    public partial class Rieltors : Form
    {
        public Rieltors()
        {
            InitializeComponent();
        }

        private void Rieltors_Load(object sender, EventArgs e)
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
                string script = "SELECT * FROM rieltorskaya_kontora.rieltors;";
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
                string script = "insert into rieltors(Код_риелтора, ФИО, Тел) values (" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text + "')";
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
                string script = "update rieltors set ФИО='" + textBox2.Text + "',Тел='" + textBox3.Text + "' where Код_риелтора=" + textBox1.Text + "";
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
                string script = "delete from rieltors where Код_риелтора=" + textBox1.Text;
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
