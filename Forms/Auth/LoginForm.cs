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

namespace Rieltorskaya_kontora
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            String loginUser = loginField.Text;
            String passUser = passField.Text;

            DB db = new DB();

            DataTable table = new DataTable();

            MySqlDataAdapter adapter = new MySqlDataAdapter();

            MySqlCommand command = new MySqlCommand("SELECT * FROM `users` WHERE `Login` = @uL AND `pass` = @uP", db.getConnection());
            command.Parameters.Add("@uL", MySqlDbType.VarChar).Value = loginUser;
            command.Parameters.Add("@uP", MySqlDbType.VarChar).Value = passUser;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                MessageBox.Show("Вы вошли в систему");
                if (loginUser == "admin" && passUser == "qwe")
                {
                    this.Hide();
                    DBForm dbForm = new DBForm();
                    dbForm.Show();
                }
                else
                {
                    this.Hide();
                    UserForm userForm = new UserForm();
                    userForm.Show();
                }
            }
            else MessageBox.Show("Неверное имя пользователя или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            

        }

        private void RegNewButton_Click(object sender, EventArgs e)
        {
            
            RegisterForm reg = new RegisterForm();
            reg.Show();
            
        }

        

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
