using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorAp
{
    public partial class Form1 : Form
    {
        double firstNumber = 0;
        double secondNumber = 0;
        double result = 0;
        string operation = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Digit_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            textDisplay.Text += btn.Text;
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            try
            {
                firstNumber = Convert.ToDouble(textDisplay.Text);
                Button btn = (Button)sender;
                operation = btn.Text;
                textDisplay.Clear();
            }
            catch
            {
                MessageBox.Show("Введите число");
            }
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                secondNumber = Convert.ToDouble(textDisplay.Text);
                switch (operation)
                {
                    case "+": result = firstNumber + secondNumber; break;
                    case "-": result = firstNumber - secondNumber; break;
                    case "*": result = firstNumber * secondNumber; break;
                    case "/":
                        if (secondNumber == 0)
                        {
                            MessageBox.Show("Деление на ноль невозможно");
                            return;
                        }
                        result = firstNumber / secondNumber;
                        break;
                }
                textDisplay.Text = result.ToString();
                firstNumber = result;
            }
            catch
            {
                MessageBox.Show("Ошибка при вычислении");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textDisplay.Clear();
            firstNumber = 0;
            secondNumber = 0;
            result = 0;
            operation = "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            File.WriteAllText("result.txt", textDisplay.Text);
            MessageBox.Show("Сохранено!");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (File.Exists("result.txt"))
                textDisplay.Text = File.ReadAllText("result.txt");
            else
                MessageBox.Show("Файл не найден");
        }

        private void btnTheme_Click(object sender, EventArgs e)
        {
            if (this.BackColor == Color.White)
            {
                this.BackColor = Color.Black;
                textDisplay.BackColor = Color.Gray;
                textDisplay.ForeColor = Color.White;
            }
            else
            {
                this.BackColor = Color.White;
                textDisplay.BackColor = Color.White;
                textDisplay.ForeColor = Color.Black;
            }
        }
    }
}
