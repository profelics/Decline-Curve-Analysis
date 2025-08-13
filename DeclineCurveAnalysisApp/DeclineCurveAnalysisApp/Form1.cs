using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace DeclineCurveAnalysisApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Decline Curve Analysis App";
        }

        //public static double[] dataTime = new double[23];
        //public static double[] dataRate = new double[23];

        public static string moveDecline;
        public static string moveRate;
        public static string moveCheckBox;
        public static string moveTime;

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var filePath = string.Empty;
            var fileExt = string.Empty;
            var fileContent = string.Empty;

            //adds model values in comboBox
            comboBox1.Items.Add("Exponential Model");
            comboBox1.Items.Add("Harmonic Model");
            comboBox1.Items.Add("Hyperbolic Model");
            OpenFileDialog file = new OpenFileDialog(); //open dialog to choose file

            if (file.ShowDialog() == System.Windows.Forms.DialogResult.OK) //if there is a file choosen by the user  
            {
                filePath = file.FileName; //get the path of the file  
                fileExt = Path.GetExtension(filePath); //get the file extension
                if (fileExt.CompareTo(".xls") == 0 || fileExt.CompareTo(".xlsx") == 0)
                {
                    try
                    {
                        DataTable dtExcel = new DataTable();
                        dtExcel = ReadExcel(filePath, fileExt); //read excel file  
                        dataGridView1.DataSource = dtExcel;
                        dataGridView1.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message.ToString());
                    }

                }
            }

            double plotRow1;
            double plotRow2;

            chart1.ChartAreas[0].AxisY.IsLogarithmic = true;
            chart1.ChartAreas[0].AxisX.Title = "time(T)";
            chart1.ChartAreas[0].AxisY.Title = "Log(q)";
            chart2.ChartAreas[0].AxisX.Title = "log(T)";
            chart2.ChartAreas[0].AxisY.Title = "log(q)";
            chart2.ChartAreas[0].AxisX.IsLogarithmic = true;
            chart1.ChartAreas[0].AxisX.IsStartedFromZero = false;
            chart1.ChartAreas[0].AxisX.Interval = 1;

            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                plotRow1 = Convert.ToDouble(dr.Cells[0].Value);
                plotRow2 = Convert.ToDouble(dr.Cells[1].Value);
                chart1.Series[0].Points.AddXY(plotRow1, plotRow2);
                chart2.Series[0].Points.AddXY(plotRow1, plotRow2);
            }

            /*or (int I = 1; I < dataGridView1.RowCount - 1; I++)
            {
                dataTime[I] = Convert.ToDouble(dataGridView1.Rows[I].Cells[0].Value);
            }

            for (int I = 1; I < dataGridView1.RowCount - 1; I++)
            {
                dataRate[I] = Convert.ToDouble(dataGridView1.Rows[I].Cells[1].Value);
            }*/

        }

        private object DataRow()
        {
            throw new NotImplementedException();
        }

        //add a DataGridView to see the result.
        public DataTable ReadExcel(string fileName, string fileExt)
        {
            string conn = string.Empty;
            DataTable dtexcel = new DataTable();
            if (fileExt.CompareTo(".xls") == 0)
                conn = @"provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + fileName + ";Extended Properties='Excel 8.0;HRD=Yes;IMEX=1';"; //for below excel 2007  
            else
                conn = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fileName + ";Extended Properties='Excel 12.0;HDR=NO';"; //for above excel 2007  
            using (OleDbConnection con = new OleDbConnection(conn))
            {
                try
                {
                    OleDbDataAdapter oleAdpt = new OleDbDataAdapter("select * from [Sheet1$]", con); //here we read data from sheet1  
                    oleAdpt.Fill(dtexcel); //fill excel data into dataTable  
                }
                catch { }
            }
            return dtexcel;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //calls the values from the needed cells, calculates the decline rate and displays the value as message
            string t1 = string.Empty;
            string t2 = string.Empty;
            string q1 = string.Empty;
            string q2 = string.Empty;

            double dT1;
            double dT2;
            double dT;
            string Type = string.Empty;

            double b;

            t1 = dataGridView1.Rows[4].Cells[0].Value.ToString();
            t2 = dataGridView1.Rows[19].Cells[0].Value.ToString();
            q1 = dataGridView1.Rows[4].Cells[1].Value.ToString();
            q2 = dataGridView1.Rows[19].Cells[1].Value.ToString();
            double Qi = Convert.ToDouble(dataGridView1.Rows[0].Cells[1].Value.ToString());
            double Ti = Convert.ToDouble(dataGridView1.Rows[0].Cells[0].Value.ToString());
            moveRate = Qi.ToString();
            moveTime = Ti.ToString();

            dT1 = Convert.ToDouble(t1);
            dT2 = Convert.ToDouble(t2);

            dT = dT2 - dT1;

            double dQ1 = Convert.ToDouble(q1);
            double dQ2 = Convert.ToDouble(q2);

            double dQ = dQ1 / dQ2;

            if (comboBox1.Text == "Exponential Model")
            {
                Type = "Exponential";
                b = (1 / dT) * (Math.Log(dQ, 2.718281828459));
                textBox1.Text = Math.Round(b, 2).ToString();
            }

            else if(comboBox1.Text == "Harmonic Model")
            {
                Type = "Harmonic";
                b = (dQ - 1) / dT;
                textBox1.Text = Math.Round(b, 2).ToString();
            }

            else if(comboBox1.Text == "Hyperbolic Model")
            {
                Type = "Hyperbolic";
                b = (1 / (0.5 * dT)) * (Math.Sqrt(dQ) - 1);
                textBox1.Text = Math.Round(b, 2).ToString();
            }
            moveDecline = textBox1.Text;
            moveCheckBox = Type.ToString();
        }

        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure?", "Exit", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void productionForecastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.Show();
        }

        private void modelIdentificationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 frm = new Form3();
            frm.Show();
        }
    }
}
