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
    public partial class Podskazka : Form
    {
        public Podskazka()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            textBox1.Text = "SHOW DATABASES; \r\nSHOW TABLES; \r\nCREATE DATABASE <name> \r\nUSE <name> \r\nSELECT * FROM <name>; \r\nINSERT INTO <name> VALUES ('<колонки>');\r \n " +
                "DELETE FROM <name> \r\nUPDATE <name> SET <колонки> = <значение> WHERE <признак> \n ";

        }
    }
}
