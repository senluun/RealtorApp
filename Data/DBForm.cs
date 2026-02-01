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
    public partial class DBForm : Form
    {
        public DBForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Client clientForm = new Client();
            clientForm.Show();
        }

        private void DBForm_Load(object sender, EventArgs e)
        {

        }

        private void Predlojeniebutton_Click(object sender, EventArgs e)
        {
            
            Predlojenie predlojenieForm = new Predlojenie();
            predlojenieForm.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm login = new LoginForm();
            login.Show();
        }

        private void Raionesbutton_Click(object sender, EventArgs e)
        {
           
            Raiones rayon = new Raiones();
            rayon.Show();
        }

        private void Raionesbutton1_Click(object sender, EventArgs e)
        {
           
            Raiones1 rayon1 = new Raiones1();
            rayon1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Podskazka pod = new Podskazka();
            pod.Show();
        }

        private void Raionesbutton2_Click(object sender, EventArgs e)
        {
           
            Raiones2 rayon2 = new Raiones2();
            rayon2.Show();
        }

        private void Rielrtorsbutton_Click(object sender, EventArgs e)
        {
            
            Rieltors rieltor = new Rieltors();
            rieltor.Show();
        }

        private void sdelkibutton_Click(object sender, EventArgs e)
        {
            
            Sdelki sdelki = new Sdelki();
            sdelki.Show();
        }

        private void Sprosbutton_Click(object sender, EventArgs e)
        {
            
            Spros spros = new Spros();
            spros.Show();
        }

        private void usersbutton_Click(object sender, EventArgs e)
        {
            Users user = new Users();
            user.Show();
        }

        private void DBForm_FormClosed(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
    
}
