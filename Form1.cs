using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        private decimal _firstNumber = 0m;
        private string _operator = null;
        private bool _isNewEntry = true;
        public Form1()
        {
            InitializeComponent();
        }
        private void EnterDigit(string digit)
        {
            if (_isNewEntry || txtDisplay.Text == "0")
            {
                txtDisplay.Text = digit;
                _isNewEntry = false;
            }
            else
            {
                txtDisplay.Text += digit;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnZero_Click(object sender, EventArgs e)
        {
            EnterDigit("0");
        }

        private void BtnOne_Click(object sender, EventArgs e)
        {
            EnterDigit("1");
        }

        private void BtnTwo_Click(object sender, EventArgs e)
        {
            EnterDigit("2");
        }

        private void BtnThree_Click(object sender, EventArgs e)
        {
            EnterDigit("3");
        }

        private void BtnFour_Click(object sender, EventArgs e)
        {
            EnterDigit("4");
        }

        private void BtnFive_Click(object sender, EventArgs e)
        {
            EnterDigit("5");
        }

        private void BtnSix_Click(object sender, EventArgs e)
        {
            EnterDigit("6");
        }

        private void BtnSeven_Click(object sender, EventArgs e)
        {
            EnterDigit("7");
        }

        private void BtnEight_Click(object sender, EventArgs e)
        {
            EnterDigit("8");
        }

        private void BtnNine_Click(object sender, EventArgs e)
        {
            EnterDigit("9");
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (_isNewEntry)
            {
                txtDisplay.Text = "0.";
                _isNewEntry = false;
                return;
            }
            if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }
        private void SetOperator(string op)
        {
            _firstNumber = decimal.Parse(txtDisplay.Text);
            _operator = op;
            _isNewEntry = true;
        }

        private void btnMod_Click(object sender, EventArgs e)
        {
            SetOperator("%");
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            SetOperator("/");
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            SetOperator("*");
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            SetOperator("-");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SetOperator("+");
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            // if no operator was selected, nothing to do
            if (string.IsNullOrEmpty(_operator))
                return;

            decimal secondNumber = decimal.Parse(txtDisplay.Text);
            decimal result;

            switch (_operator)
            {
                case "+":
                    result = _firstNumber + secondNumber;
                    break;

                case "-":
                    result = _firstNumber - secondNumber;
                    break;

                case "*":
                    result = _firstNumber * secondNumber;
                    break;

                case "/":
                    if (secondNumber == 0m)
                    {
                        txtDisplay.Text = "infinity";
                        _isNewEntry = true;
                        _operator = null;
                        return;
                    }
                    result = _firstNumber / secondNumber;
                    break;

                case "%":
                    // modulo; common to use integer modulo, but decimal works with remainder too
                    result = _firstNumber % secondNumber;
                    break;

                default:
                    return;
            }

            txtDisplay.Text = result.ToString();

            // after showing result:
            // - allow continuing (result becomes first number if they press operator next)
            _firstNumber = result;
            _operator = null;
            _isNewEntry = true;

        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            _firstNumber = 0m;
            _operator = null;
            _isNewEntry = true;
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            _isNewEntry = true;
        }

        private void txtDisplay_TextChanged(object sender, EventArgs e)
        {
        }
    }
    }



      