using System;
using System.IO;
using System.Windows.Forms;

namespace South_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            countriesListBox.Items.Clear();

            try
            {
                using (StreamReader inputFile = File.OpenText(
                    @"C:\Users\m303\Desktop\countries.txt"))
                {
                    while (!inputFile.EndOfStream)
                    {
                        string country = inputFile.ReadLine();

                        if (!string.IsNullOrWhiteSpace(country))
                        {
                            countriesListBox.Items.Add(country);
                        }
                    }
                }
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(
                    "找不到國家資料檔案。",
                    "錯誤",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (IOException)
            {
                MessageBox.Show(
                    "讀取國家資料檔案時發生錯誤。",
                    "錯誤",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
