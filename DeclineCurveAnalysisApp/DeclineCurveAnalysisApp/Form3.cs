using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeclineCurveAnalysisApp
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            this.Text = "Report";
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            textBox1.Text = Form1.moveCheckBox;
            textBox2.Text = Form1.moveDecline;
            textBox3.Text = Form1.moveRate;

            string rate = Form1.moveDecline;
            double Qi = Convert.ToDouble(Form1.moveRate);
            double D = Convert.ToDouble(rate);
            double Qa = 285;
            double Ti = Convert.ToDouble(Form1.moveTime);
            double Ta;
            double dQ = Qi / Qa;

            textBox5.Text = Qa.ToString();

            string comboBox = Form1.moveCheckBox;

            if (comboBox == "Exponential")
            {
                Ta = Ti + ((1 / D) * (Math.Log(dQ, 2.718281828459)));
                textBox4.Text = Ta.ToString();
            }
            if (comboBox == "Harmonic")
            {
                double[] t = { 6, 12, 18, 24, 30, 36, 42, 48, 54, 60 };
                Ta = Ti + ((1 / D) * (dQ - 1));
                textBox4.Text = Ta.ToString();
            }
            if (comboBox == "Hyperbolic")
            {
                Ta = (1 / (0.5 * D)) * (Math.Sqrt(dQ) - 1);
                textBox4.Text = Ta.ToString();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
