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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.Text = "Production Forecast";
        }
        Double[] are = new double[23];

        private void Form2_Load(object sender, EventArgs e)
        {
            string rate = Form1.moveDecline;
            double Qi = Convert.ToDouble(Form1.moveRate);
            double D = Convert.ToDouble(rate);
            double Qt;
            double Ti = Convert.ToDouble(Form1.moveTime);
            string comboBox = Form1.moveCheckBox;

            /*string[] arr1 = new string[] { Form1.dataTime.ToString() };
            string[] arr2 = new string[] { Form1.dataRate.ToString() };
            DataTable dt = new DataTable();
            dt.Columns.Add("Time");
            dt.Columns.Add("Rate");
            for (int i = 0; i < arr1.Length; i++)
            {
                DataRow row1 = dt.NewRow();
                row1[0] = arr1[i];
                dt.Rows.Add(row1);
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                DataRow row2 = dt.NewRow();
                row2[1] = arr2[i];
                dt.Rows.Add(row2);
            }

            foreach (DataRow dr in dt.Rows)
            {
                double tme = Convert.ToDouble(dr["Time"]);
                double rte = Convert.ToDouble(dr["Rate"]);
                chart1.Series[1].Points.AddXY( rte, tme);
            }*/

            if (comboBox == "Exponential")
            {
                Double[] t = new double[40] { Ti, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39 };
                foreach (double val in t)
                {
                    double time = val;
                    double p = (-1 * D) * (time-Ti);
                    Qt = Qi * Math.Pow(Math.E, p);
                    chart1.ChartAreas[0].AxisX.Title = "Time(Month)";
                    chart1.ChartAreas[0].AxisY.Title = "Production Rate(stb/d)";
                    chart1.Series[0].Points.AddXY(time, Qt);
                }
                
            }
            if (comboBox == "Harmonic")
            {
                Double[] t = new double[40] { Ti, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39 };
                foreach (double val in t)
                {
                    double time = val;
                    Qt = Qi / (1 + (D * (time-Ti)));
                    chart1.ChartAreas[0].AxisX.Title = "Time(Month)";
                    chart1.ChartAreas[0].AxisY.Title = "Production Rate(stb/d)";
                    chart1.Series[0].Points.AddXY(time, Qt);
                }
            }
            if (comboBox == "Hyperbolic")
            {
                Double[] t = new double[40] { Ti, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30,31,32,33,34,35,36,37,38,39 };
                foreach (double val in t)
                {
                    double time = val;
                    double C = (0.5 * D * (time-Ti));
                    Qt = Qi / (1 + Math.Pow(C,2));
                    chart1.ChartAreas[0].AxisX.Title = "Time(Month)";
                    chart1.ChartAreas[0].AxisY.Title = "Production Rate(stb/d)";
                    chart1.Series[0].Points.AddXY(time, Qt);
                }
            }
        }

        
    }
}
