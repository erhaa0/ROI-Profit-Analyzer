using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Investment___Rreturns
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            //comapny 4
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {
            //non filler
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            //company 1
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            //comapny 2
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            //comapny 3
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            //comapny 5
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            //filer 
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //return amount
        }

            private void button1_Click(object sender, EventArgs e)
            {
                //calculate Roi
                double investment = double.Parse(textBox1.Text);
                double selling = double.Parse(textBox2.Text);
                double profit = selling - investment;

                double companyTaxPercent = 0;
                double govtTaxPercent = 0;
                double companyTax = 0;
                double govtTax = 0;
                double netProfit = 0;
                double roi = 0;

                if (radioButton1.Checked) companyTaxPercent = 5.0;
                else if (radioButton2.Checked) companyTaxPercent = 5.5;
                else if (radioButton3.Checked) companyTaxPercent = 7.5;
                else if (radioButton4.Checked) companyTaxPercent = 6.3;
                else if (radioButton5.Checked) companyTaxPercent = 9.9;

                if (radioButton6.Checked) govtTaxPercent = 2.0;  
                else if (radioButton7.Checked) govtTaxPercent = 4.0; 

                if (profit <= 0) //no prof
                {
                    textBox3.Text = profit.ToString(); 
                    textBox4.Text = "0"; 
                    textBox5.Text = "0"; 
                    textBox6.Text = profit.ToString(); 
                    textBox7.Text = "0"; 
                }
                else
                {
                    companyTax = profit * (companyTaxPercent / 100.0);
                    govtTax = profit * (govtTaxPercent / 100.0);
                    netProfit = profit - (companyTax + govtTax);
                    roi = (netProfit / investment) * 100.0;

                    textBox3.Text = profit.ToString("0.00");
                    textBox4.Text = companyTax.ToString("0.00");
                    textBox5.Text = govtTax.ToString("0.00");
                    textBox6.Text = netProfit.ToString("0.00");
                    textBox7.Text = roi.ToString("0.00") + " %";
                }
            }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //reset
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();

            // Uncheck radio buttons
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
            radioButton7.Checked = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //back
            Form1 f1 = new Form1();  // create new instance of Form1
            f1.Show();               // show Form1
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //investment amount
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            //profit n loss
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            //company tax
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            //gov tax
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            //net profit
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            //roi %
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
            //company
        }

        private void groupBox1_Enter_1(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
