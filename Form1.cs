using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mycalculator
{
    public partial class Form1 : Form
    {
        // Variables to manage calculations
        double resultValue = 0;
        string operationPerformed = "";
        bool isOperationPerformed = false;

        public Form1()
        {
            InitializeComponent();
        }

        // --- Number Buttons (0-9) ---
        // In the Designer, select buttons 0-9 and set their Click event to Number_Click
        private void Number_Click(object sender, EventArgs e)
        {
            if ((richTextBox1.Text == "0") || (isOperationPerformed))
                richTextBox1.Clear();

            isOperationPerformed = false;
            Button button = (Button)sender;
            richTextBox1.Text = richTextBox1.Text + button.Text;
        }

        // --- Operator Buttons (+, -, *, /, %) ---
        // In the Designer, set these buttons' Click event to Operator_Click
        private void Operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (resultValue != 0)
            {
                Calculate();
                operationPerformed = button.Text;
                isOperationPerformed = true;
            }
            else
            {
                operationPerformed = button.Text;
                resultValue = Double.Parse(richTextBox1.Text);
                isOperationPerformed = true;
            }
        }

        private void Calculate()
        {
            try
            {
                double secondValue = Double.Parse(richTextBox1.Text);
                switch (operationPerformed)
                {
                    case "+":
                        richTextBox1.Text = (resultValue + secondValue).ToString();
                        break;
                    case "-":
                        richTextBox1.Text = (resultValue - secondValue).ToString();
                        break;
                    case "*":
                        richTextBox1.Text = (resultValue * secondValue).ToString();
                        break;
                    case "/":
                        if (secondValue != 0)
                            richTextBox1.Text = (resultValue / secondValue).ToString();
                        else
                            MessageBox.Show("Cannot divide by zero!");
                        break;
                    case "%":
                        richTextBox1.Text = (resultValue % secondValue).ToString();
                        break;
                }
                resultValue = Double.Parse(richTextBox1.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // --- Equals Button ---
        private void button12_Click(object sender, EventArgs e)
        {
            Calculate();
            operationPerformed = "";
            isOperationPerformed = true;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            // Keeping this to ensure the Designer stays happy
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}