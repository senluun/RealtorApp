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
    public partial class DBConnect : Form
    {
        public DBConnect()
        {
            InitializeComponent();
            server_box.Text = Settings.Default["server"].ToString();
            port_box.Text = Settings.Default["port"].ToString();
            username_box.Text = Settings.Default["user"].ToString();
            pass_box.Text = Settings.Default["pass"].ToString();
        }

        private void DBConnect_Load(object sender, EventArgs e)
        {

        }

        public static class serverName
        {
            public static string server = Settings.Default["server"].ToString();
            public static string port = Settings.Default["port"].ToString();
            public static string user = Settings.Default["user"].ToString();
            public static string pass = Settings.Default["pass"].ToString();

        }

        public MySqlConnection connect;
        public MySqlCommand command;
        public System.Data.DataSet dataset;

        private void button1_Click(object sender, EventArgs e)
        {
            Settings.Default["server"] = server_box.Text;
            Settings.Default["port"] = port_box.Text;
            Settings.Default["user"] = username_box.Text;
            Settings.Default["pass"] = pass_box.Text;

            string connectDB = "server=" + server_box.Text + "; port=" + port_box.Text + "; username=" + username_box.Text + "; password=" + pass_box.Text + "; database= rieltorskaya_kontora";

            try
            {
                connect = new MySqlConnection(connectDB);
                connect.Open();
                MessageBox.Show("Подключение к базе данных прошло успешно!");

                this.Hide();
                LoginForm login = new LoginForm();
                login.Show();

                connect.Close();
            }
            catch
            {
                MessageBox.Show("Нет подключения к базе данных!");
            }
        }

        private void DBConnect_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
