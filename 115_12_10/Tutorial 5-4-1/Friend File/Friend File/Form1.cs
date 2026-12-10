using System;
using System.IO;
using System.Windows.Forms;

namespace Friend_File
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void writeNameButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nameTextBox.Text))
                {
                    MessageBox.Show("請先輸入朋友的名字。");
                    nameTextBox.Focus();
                    return;
                }

                string filePath = Path.Combine(Application.StartupPath, "Friend.txt");

                using (StreamWriter outputFile = File.AppendText(filePath))
                {
                    outputFile.WriteLine(nameTextBox.Text);
                }

                MessageBox.Show("姓名已寫入 Friend.txt 檔案。");
                nameTextBox.Clear();
                nameTextBox.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("發生錯誤：" + ex.Message);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
