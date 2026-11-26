using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Total_Sales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal[] sales = 
            {
                1000.0m,
                1200.0m,
                1800.0m,
                1500.0m,
                2100.0m,
                2500.0m,
                2000.0m,
                1600.0m
            };

            decimal total = 0m;
            //inputFile = File.OpenText("Sales.txt");
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
              

            {
              
               

            foreach (decimal amount in sales)
            {
                total += amount;
            }

            totalLabel.Text = total.ToString("N1");
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單
            this.Close();
        }

        private void totalLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
