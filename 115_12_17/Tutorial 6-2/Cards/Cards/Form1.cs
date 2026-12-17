using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showCardButton_Click(object sender, EventArgs e)
        {
            if(cardListBox.SelectedItem != null)
                showCard(cardListBox.SelectedItem.ToString());
            else
            MessageBox.Show("請選擇一張撲克牌", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            {

            }
        }
        private void showCard(string cardName)
        {
            

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void cardListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
