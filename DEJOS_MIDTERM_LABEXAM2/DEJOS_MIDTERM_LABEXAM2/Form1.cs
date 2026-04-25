using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DEJOS_MIDTERM_LABEXAM2
{
    public partial class Form1 : Form
    {
        // Calculator state
        private double calcCurrent = 0;
        private string calcOperator = null;
        private bool calcNewEntry = true; // when true, next digit replaces display

        public Form1()
        {
            InitializeComponent();
            SetupKeypad();
            SetupProducts();
        }

        private void SetupKeypad()
        {
            int btnWidth = 80, btnHeight = 60, margin = 10;

            // create numeric buttons 1-9
            for (int i = 1; i <= 9; i++)
            {
                var b = new Button();
                b.Size = new Size(btnWidth, btnHeight);
                int row = (i - 1) / 3;
                int col = (i - 1) % 3;
                b.Location = new Point(15 + col * (btnWidth + margin), 15 + row * (btnHeight + margin));
                b.Text = i.ToString();
                b.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                b.Click += DigitButton_Click;
                this.panelKeypad.Controls.Add(b);
            }

            // button 0
            var b0 = new Button();
            b0.Size = new Size(btnWidth * 2 + margin, btnHeight);
            b0.Location = new Point(15, 15 + 3 * (btnHeight + margin));
            b0.Text = "0";
            b0.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            b0.Click += DigitButton_Click;
            this.panelKeypad.Controls.Add(b0);

            // operator buttons: + - * /
            string[] ops = new[] { "+", "-", "*", "/" };
            for (int i = 0; i < ops.Length; i++)
            {
                var opb = new Button();
                opb.Size = new Size(btnWidth, btnHeight);
                // place operators in a column on the right side (fourth column)
                opb.Location = new Point(15 + 3 * (btnWidth + margin), 15 + i * (btnHeight + margin));
                opb.Text = ops[i];
                opb.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                opb.Click += OperatorButton_Click;
                this.panelKeypad.Controls.Add(opb);
            }
        }

        private void DigitButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                if (calcNewEntry || string.IsNullOrEmpty(txtCashRendered.Text) || txtCashRendered.Text == "0")
                {
                    txtCashRendered.Text = btn.Text;
                    calcNewEntry = false;
                }
                else
                {
                    txtCashRendered.Text += btn.Text;
                }
            }
        }

        private void SetupProducts()
        {
            // create placeholder product items to mimic picture grid
            for (int i = 1; i <= 12; i++)
            {
                var pnl = new Panel();
                pnl.Size = new Size(150, 150);
                pnl.Margin = new Padding(8);

                var pic = new PictureBox();
                pic.Size = new Size(140, 100);
                pic.BackColor = Color.LightGray;
                pic.SizeMode = PictureBoxSizeMode.CenterImage;
                pic.Location = new Point(5, 5);

                var lbl = new Label();
                lbl.Text = "Item " + i;
                lbl.Location = new Point(5, 110);
                lbl.AutoSize = true;

                pnl.Controls.Add(pic);
                pnl.Controls.Add(lbl);
                this.flpProducts.Controls.Add(pnl);
            }
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (calcNewEntry)
            {
                txtCashRendered.Text = "0.";
                calcNewEntry = false;
                return;
            }
            if (!txtCashRendered.Text.Contains(".")) txtCashRendered.Text += ".";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // clear calculator state
            txtCashRendered.Text = "0";
            calcCurrent = 0;
            calcOperator = null;
            calcNewEntry = true;
            // keep change/total untouched
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            // equals: perform pending operation
            if (double.TryParse(txtCashRendered.Text, out double displayValue))
            {
                if (!string.IsNullOrEmpty(calcOperator))
                {
                    double result = Compute(calcCurrent, displayValue, calcOperator);
                    txtCashRendered.Text = result.ToString();
                    calcCurrent = result;
                    calcOperator = null;
                    calcNewEntry = true;
                }
            }
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            if (!(sender is Button ob)) return;
            string op = ob.Text;
            if (!double.TryParse(txtCashRendered.Text, out double displayValue))
            {
                // nothing to do
                return;
            }

            if (!string.IsNullOrEmpty(calcOperator) && !calcNewEntry)
            {
                // compute previous
                calcCurrent = Compute(calcCurrent, displayValue, calcOperator);
                txtCashRendered.Text = calcCurrent.ToString();
            }
            else
            {
                calcCurrent = displayValue;
            }

            calcOperator = op;
            calcNewEntry = true;
        }

        private double Compute(double left, double right, string op)
        {
            switch (op)
            {
                case "+": return left + right;
                case "-": return left - right;
                case "*": return left * right;
                case "/": return right == 0 ? double.NaN : left / right;
            }
            return right;
        }
    }
}
