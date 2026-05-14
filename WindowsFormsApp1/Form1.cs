using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        // Variables to store calculator state
        private double firstNumber = 0;
        private double secondNumber = 0;
        private string operation = "";
        private bool isNewNumber = true;

        public Form1()
        {
            InitializeComponent();
        }

        // Number button clicks (0-9)
        private void button1_Click(object sender, EventArgs e)
        {
            AppendNumber("1");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AppendNumber("2");
        }

        private void button0_Click(object sender, EventArgs e)
        {
            AppendNumber("0");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AppendNumber("3");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AppendNumber("4");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AppendNumber("5");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            AppendNumber("6");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            AppendNumber("7");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            AppendNumber("8");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AppendNumber("9");
        }

        // Helper method to append numbers to display
        private void AppendNumber(string number)
        {
            if (isNewNumber)
            {
                richTextBox1.Text = number;
                isNewNumber = false;
            }
            else
            {
                richTextBox1.Text += number;
            }
        }

        // Operation buttons
        private void btnAddition_Click(object sender, EventArgs e)
        {
            SetOperation("+");
        }

        private void btnSubtraction_Click(object sender, EventArgs e)
        {
            SetOperation("-");
        }

        private void btnMultiplication_Click(object sender, EventArgs e)
        {
            SetOperation("*");
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            SetOperation("/");
        }

        private void btnModulus_Click(object sender, EventArgs e)
        {
            SetOperation("%");
        }

        // Helper method to set operation
        private void SetOperation(string op)
        {
            if (!string.IsNullOrEmpty(richTextBox1.Text))
            {
                firstNumber = Convert.ToDouble(richTextBox1.Text);
                operation = op;
                isNewNumber = true;
                richTextBox1.Text = ""; // Clear display for second number
            }
        }

        // Equals button - performs the calculation
        private void btnEquals_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(richTextBox1.Text) && !string.IsNullOrEmpty(operation))
            {
                secondNumber = Convert.ToDouble(richTextBox1.Text);
                double result = 0;

                switch (operation)
                {
                    case "+": // Addition
                        result = firstNumber + secondNumber;
                        break;

                    case "-": // Subtraction
                        result = firstNumber - secondNumber;
                        break;

                    case "*": // Multiplication
                        result = firstNumber * secondNumber;
                        break;

                    case "/": // Division
                        if (secondNumber != 0)
                        {
                            result = firstNumber / secondNumber;
                        }
                        else
                        {
                            MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            ClearCalculator();
                            return;
                        }
                        break;

                    case "%": // Modulus
                        if (secondNumber != 0)
                        {
                            result = firstNumber % secondNumber;
                        }
                        else
                        {
                            MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            ClearCalculator();
                            return;
                        }
                        break;
                }

                richTextBox1.Text = result.ToString();
                isNewNumber = true;
                operation = "";
            }
        }

        // Clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearCalculator();
        }

        // Helper method to clear calculator
        private void ClearCalculator()
        {
            firstNumber = 0;
            secondNumber = 0;
            operation = "";
            isNewNumber = true;
            richTextBox1.Text = "";
        }
    }
}