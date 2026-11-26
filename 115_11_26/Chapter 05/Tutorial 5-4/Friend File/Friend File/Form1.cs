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
                StreamWriter outputFile = File.CreateText("Friend.txt");
                {
                   //outputFile.CreateText(nameTextBox.Text);
                   outputFile=File.AppendText(@"C:\\Users\\m303\\DesktopFriend.txt"); 
                    outputFile.WriteLine(nameTextBox.Text);
                    outputFile.Close(); 
                }

                MessageBox.Show("姓名已寫入 Friend.txt 檔案。");
            }
            catch (Exception ex)
            {
                MessageBox.Show("發生錯誤: " + ex.Message);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            Close();
        }
    }
}
