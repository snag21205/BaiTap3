using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        ServiceReference1.WebService1SoapClient client = new ServiceReference1.WebService1SoapClient();
        private void button1_Click(object sender, EventArgs e)
        {
            var result = client.HelloWorld(textBox1.Text);
            textBox2.Text = result;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox5.Text = client.addMethod(int.Parse(textBox3.Text), int.Parse(textBox4.Text)).ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox5.Text = client.minusMethod(int.Parse(textBox3.Text), int.Parse(textBox4.Text)).ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox5.Text = client.multiplyMethod(int.Parse(textBox3.Text), int.Parse(textBox4.Text)).ToString();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox5.Text = client.divideMethod(int.Parse(textBox3.Text), int.Parse(textBox4.Text)).ToString();
        }
    }
}
