/*
Create an interface for ICalculator for methods like add, subtract, divide, multiply and implement them in a class: Math.

Use winforms to design a simple calculator with textboxes and buttons . 
Use the above designed interface in the calculator.

*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Assignment4._1._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        String operatorClicked = "";
        List<double> numbers = new List<double>();

        private void checkOperator(String op)
        {
            if (textBox1.Text.Length == 0)
            {
                operatorClicked = op;
            }
            else
            {
                operatorClicked = op;
                numbers.Add(double.Parse(textBox1.Text.ToString()));
                textBox1.Text = "";
            }
        }

        private void equals_Click(object sender, EventArgs e)
        {
            switch(operatorClicked)
            {
                case "+":
                    numbers.Add(double.Parse(textBox1.Text.ToString()));
                    
                    textBox1.Text = (numbers[0] + numbers[1]).ToString();
                    break;
                case "-":
                    numbers.Add(double.Parse(textBox1.Text.ToString()));
                    
                    textBox1.Text = (numbers[0] - numbers[1]).ToString();
                    break;
                case "x":
                    numbers.Add(double.Parse(textBox1.Text.ToString()));
                    
                    textBox1.Text = (numbers[0] * numbers[1]).ToString();
                    break;
                case "/":
                    numbers.Add(double.Parse(textBox1.Text.ToString()));
                    if (numbers[1] == 0)
                    {
                        textBox1.Text = "Cannot divide by zero";
                        return;
                    }
                    textBox1.Text = (numbers[0] / numbers[1]).ToString();

                    break;
                case "%":
                    numbers.Add(double.Parse(textBox1.Text.ToString()));
                    
                    textBox1.Text = (numbers[0] % numbers[1]).ToString();
                    break;
            }
        }

        private void zero_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";

        }

        private void dot_Click(object sender, EventArgs e)
        {
            textBox1.Text += ".";
        }

        private void plus_Click(object sender, EventArgs e)
        {
            checkOperator("+");
        }

        private void one_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";

        }

        private void two_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";

        }

        private void three_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";

        }

        private void minus_Click(object sender, EventArgs e)
        {
            checkOperator("-");

        }

        private void four_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";

        }

        private void five_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";

        }

        private void six_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";


        }

        private void multiply_Click(object sender, EventArgs e)
        {
            checkOperator("x");
        }

        private void seven_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";


        }

        private void eight_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";

        }

        private void nine_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";


        }

        private void divide_Click(object sender, EventArgs e)
        {
            checkOperator("/");

        }

        private void clear_Click(object sender, EventArgs e)
        {
            
            textBox1.Text = "";
            numbers.Clear();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1, 1);
            textBox1.Text = textBox1.Text.ToString();
        }

        private void modulus_Click(object sender, EventArgs e)
        {
            checkOperator("%");
        }
    }
}
