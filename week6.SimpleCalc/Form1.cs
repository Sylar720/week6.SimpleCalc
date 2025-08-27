using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace week6.SimpleCalc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void AppendToCalculationString(object sender, EventArgs e)
        {
            Button invokedButton = (Button)sender;
            if (invokedButton != null)
            {
                resultTextBox.Text += invokedButton.Text;
            }
        }

        private void clearEntry(object sender, EventArgs e)
        {
            resultTextBox.Text = string.Empty;
        }

        private void evaluateAnswer(object sender, EventArgs e)
        {
            string expression = resultTextBox.Text;
            var result = new DataTable();
            try
            {
                var answer = result.Compute(expression, string.Empty);
                resultTextBox.Text = answer.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in expression: " + ex.Message);
            }
        }
    }
}
