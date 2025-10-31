using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KorovaBik
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        int abc = 1234;
        

        private void button21_Click(object sender, EventArgs e)
        {
            int a = abc;
            if (Convert.ToInt32(textBox1.Text) == a)
            {
                button1.Text = (a /= 1000).ToString();
                button2.Text = (a /= 100).ToString();
                button3.Text = (a /= 10).ToString();
                button4.Text = (a /= 1).ToString();

            }
            else if (Convert.ToInt32(textBox1.Text) != abc)
            {

            }
        }


    }
}
