using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeApplication123
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        { 
        

           
        
            double english, math, science, filipino, history;

            // Validate inputs
            if (!double.TryParse(txtEnglish.Text, out english) ||
                !double.TryParse(txtMath.Text, out math) ||
                !double.TryParse(txtScience.Text, out science) ||
                !double.TryParse(txtFilipino.Text, out filipino) ||
                !double.TryParse(txtHistory.Text, out history))
            {
                MessageBox.Show("Please enter valid numeric grades.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            // Compute average (5 subjects)
            double average = (english + math + science + filipino + history) / 5;

            // Determine pass or fail
            string status = (average >= 75) ? "PASSED" : "FAILED";

            // Display result
            lblResult.Text = "Student: " + txtName.Text +
                             "\nAverage: " + average.ToString("F2") +
                             "\nStatus: " + status;
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
