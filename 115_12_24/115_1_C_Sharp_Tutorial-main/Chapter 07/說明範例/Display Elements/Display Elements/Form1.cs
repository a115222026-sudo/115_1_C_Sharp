using System;
using System.Windows.Forms;

namespace Display_Elements
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void getNamesButton_Click(object sender, EventArgs e)
        {
            // Create an array to hold three strings.
            const int SIZE = 3;
            string[] names = new string[SIZE];
            TextBox[] inputNames =
            {
                name1TextBox,
                name2TextBox,
                name3TextBox
            };

            // Get the names.
            for (int index = 0; index < SIZE; index++)
            {
                names[index] = inputNames[index].Text;
            }

            // Display the names.
            for (int index = 0; index < SIZE; index++)
            {
                MessageBox.Show(names[index]);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            Close();
        }
    }
}
