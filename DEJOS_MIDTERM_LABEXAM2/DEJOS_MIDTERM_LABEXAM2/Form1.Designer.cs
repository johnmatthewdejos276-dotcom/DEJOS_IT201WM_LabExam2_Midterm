namespace DEJOS_MIDTERM_LABEXAM2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // Left side controls
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.GroupBox grpOrderInfo;
        private System.Windows.Forms.Label lblTransaction;
        private System.Windows.Forms.TextBox txtTransactionNo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.Label lblCashier;
        private System.Windows.Forms.TextBox txtCashier;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblCashRendered;
        private System.Windows.Forms.TextBox txtCashRendered;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.TextBox txtChange;

        // Keypad
        private System.Windows.Forms.Panel panelKeypad;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnDot;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;

        // Right side product grid
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.FlowLayoutPanel flpProducts;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.grpOrderInfo = new System.Windows.Forms.GroupBox();
            this.lblTransaction = new System.Windows.Forms.Label();
            this.txtTransactionNo = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.txtDate = new System.Windows.Forms.TextBox();
            this.lblCashier = new System.Windows.Forms.Label();
            this.txtCashier = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lblCashRendered = new System.Windows.Forms.Label();
            this.txtCashRendered = new System.Windows.Forms.TextBox();
            this.lblChange = new System.Windows.Forms.Label();
            this.txtChange = new System.Windows.Forms.TextBox();
            this.panelKeypad = new System.Windows.Forms.Panel();
            this.btnDot = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnEnter = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.panelRight = new System.Windows.Forms.Panel();
            this.flpProducts = new System.Windows.Forms.FlowLayoutPanel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.panelLeft.SuspendLayout();
            this.grpOrderInfo.SuspendLayout();
            this.panelKeypad.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLeft
            // 
            this.panelLeft.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Controls.Add(this.grpOrderInfo);
            this.panelLeft.Controls.Add(this.panelKeypad);
            this.panelLeft.Location = new System.Drawing.Point(10, 10);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(420, 680);
            this.panelLeft.TabIndex = 0;
            // 
            // grpOrderInfo
            // 
            this.grpOrderInfo.Controls.Add(this.lblTransaction);
            this.grpOrderInfo.Controls.Add(this.txtTransactionNo);
            this.grpOrderInfo.Controls.Add(this.lblDate);
            this.grpOrderInfo.Controls.Add(this.txtDate);
            this.grpOrderInfo.Controls.Add(this.lblCashier);
            this.grpOrderInfo.Controls.Add(this.txtCashier);
            this.grpOrderInfo.Controls.Add(this.lblTotal);
            this.grpOrderInfo.Controls.Add(this.txtTotal);
            this.grpOrderInfo.Controls.Add(this.lblCashRendered);
            this.grpOrderInfo.Controls.Add(this.txtCashRendered);
            this.grpOrderInfo.Controls.Add(this.lblChange);
            this.grpOrderInfo.Controls.Add(this.txtChange);
            this.grpOrderInfo.Location = new System.Drawing.Point(10, 10);
            this.grpOrderInfo.Name = "grpOrderInfo";
            this.grpOrderInfo.Size = new System.Drawing.Size(395, 260);
            this.grpOrderInfo.TabIndex = 0;
            this.grpOrderInfo.TabStop = false;
            this.grpOrderInfo.Text = "Order / Customer Info";
            // 
            // lblTransaction
            // 
            this.lblTransaction.AutoSize = true;
            this.lblTransaction.Location = new System.Drawing.Point(15, 25);
            this.lblTransaction.Name = "lblTransaction";
            this.lblTransaction.Size = new System.Drawing.Size(102, 16);
            this.lblTransaction.TabIndex = 0;
            this.lblTransaction.Text = "Transaction No:";
            // 
            // txtTransactionNo
            // 
            this.txtTransactionNo.Location = new System.Drawing.Point(120, 22);
            this.txtTransactionNo.Name = "txtTransactionNo";
            this.txtTransactionNo.Size = new System.Drawing.Size(250, 22);
            this.txtTransactionNo.TabIndex = 1;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(15, 60);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(39, 16);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "Date:";
            // 
            // txtDate
            // 
            this.txtDate.Location = new System.Drawing.Point(120, 57);
            this.txtDate.Name = "txtDate";
            this.txtDate.Size = new System.Drawing.Size(250, 22);
            this.txtDate.TabIndex = 3;
            // 
            // lblCashier
            // 
            this.lblCashier.AutoSize = true;
            this.lblCashier.Location = new System.Drawing.Point(15, 95);
            this.lblCashier.Name = "lblCashier";
            this.lblCashier.Size = new System.Drawing.Size(56, 16);
            this.lblCashier.TabIndex = 4;
            this.lblCashier.Text = "Cashier:";
            // 
            // txtCashier
            // 
            this.txtCashier.Location = new System.Drawing.Point(120, 92);
            this.txtCashier.Name = "txtCashier";
            this.txtCashier.Size = new System.Drawing.Size(250, 22);
            this.txtCashier.TabIndex = 5;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(15, 130);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(41, 16);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "Total:";
            // 
            // txtTotal
            // 
            this.txtTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtTotal.Location = new System.Drawing.Point(120, 127);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(250, 34);
            this.txtTotal.TabIndex = 7;
            this.txtTotal.Text = "0.00";
            // 
            // lblCashRendered
            // 
            this.lblCashRendered.AutoSize = true;
            this.lblCashRendered.Location = new System.Drawing.Point(15, 170);
            this.lblCashRendered.Name = "lblCashRendered";
            this.lblCashRendered.Size = new System.Drawing.Size(105, 16);
            this.lblCashRendered.TabIndex = 8;
            this.lblCashRendered.Text = "Cash Rendered:";
            // 
            // txtCashRendered
            // 
            this.txtCashRendered.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtCashRendered.Location = new System.Drawing.Point(120, 167);
            this.txtCashRendered.Name = "txtCashRendered";
            this.txtCashRendered.Size = new System.Drawing.Size(250, 34);
            this.txtCashRendered.TabIndex = 9;
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Location = new System.Drawing.Point(15, 205);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(57, 16);
            this.lblChange.TabIndex = 10;
            this.lblChange.Text = "Change:";
            // 
            // txtChange
            // 
            this.txtChange.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtChange.Location = new System.Drawing.Point(120, 202);
            this.txtChange.Name = "txtChange";
            this.txtChange.ReadOnly = true;
            this.txtChange.Size = new System.Drawing.Size(250, 34);
            this.txtChange.TabIndex = 11;
            this.txtChange.Text = "0.00";
            // 
            // panelKeypad
            // 
            this.panelKeypad.BackColor = System.Drawing.Color.White;
            this.panelKeypad.Controls.Add(this.btnDot);
            this.panelKeypad.Controls.Add(this.btnClear);
            this.panelKeypad.Controls.Add(this.btnEnter);
            this.panelKeypad.Controls.Add(this.btn7);
            this.panelKeypad.Controls.Add(this.btn8);
            this.panelKeypad.Controls.Add(this.btn9);
            this.panelKeypad.Controls.Add(this.btn4);
            this.panelKeypad.Controls.Add(this.btn5);
            this.panelKeypad.Controls.Add(this.btn6);
            this.panelKeypad.Controls.Add(this.btn1);
            this.panelKeypad.Controls.Add(this.btn2);
            this.panelKeypad.Controls.Add(this.btn3);
            this.panelKeypad.Controls.Add(this.btn0);
            this.panelKeypad.Location = new System.Drawing.Point(10, 280);
            this.panelKeypad.Name = "panelKeypad";
            this.panelKeypad.Size = new System.Drawing.Size(395, 390);
            this.panelKeypad.TabIndex = 1;
            // 
            // btnDot
            // 
            this.btnDot.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnDot.Location = new System.Drawing.Point(198, 295);
            this.btnDot.Name = "btnDot";
            this.btnDot.Size = new System.Drawing.Size(80, 60);
            this.btnDot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDot.TabIndex = 0;
            this.btnDot.Text = ".";
            this.btnDot.Click += new System.EventHandler(this.btnDot_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClear.Location = new System.Drawing.Point(18, 15);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(357, 60);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "C";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnEnter
            // 
            this.btnEnter.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnEnter.Location = new System.Drawing.Point(288, 85);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(104, 210);
            this.btnEnter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnter.TabIndex = 2;
            this.btnEnter.Text = "ENTER";
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            // 
            // btn7
            // 
            this.btn7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn7.Location = new System.Drawing.Point(18, 85);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(80, 60);
            this.btn7.TabIndex = 3;
            this.btn7.Text = "7";
            this.btn7.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // btn8
            // 
            this.btn8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn8.Location = new System.Drawing.Point(108, 85);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(80, 60);
            this.btn8.TabIndex = 4;
            this.btn8.Text = "8";
            this.btn8.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // btn9
            // 
            this.btn9.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn9.Location = new System.Drawing.Point(198, 85);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(80, 60);
            this.btn9.TabIndex = 5;
            this.btn9.Text = "9";
            this.btn9.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // btn4
            // 
            this.btn4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn4.Location = new System.Drawing.Point(18, 155);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(80, 60);
            this.btn4.TabIndex = 6;
            this.btn4.Text = "4";
            this.btn4.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // btn5
            // 
            this.btn5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn5.Location = new System.Drawing.Point(108, 155);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(80, 60);
            this.btn5.TabIndex = 7;
            this.btn5.Text = "5";
            this.btn5.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // btn6
            // 
            this.btn6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn6.Location = new System.Drawing.Point(198, 155);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(80, 60);
            this.btn6.TabIndex = 8;
            this.btn6.Text = "6";
            this.btn6.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // btn1
            // 
            this.btn1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn1.Location = new System.Drawing.Point(18, 225);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(80, 60);
            this.btn1.TabIndex = 9;
            this.btn1.Text = "1";
            this.btn1.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // btn2
            // 
            this.btn2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn2.Location = new System.Drawing.Point(108, 225);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(80, 60);
            this.btn2.TabIndex = 10;
            this.btn2.Text = "2";
            this.btn2.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // btn3
            // 
            this.btn3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn3.Location = new System.Drawing.Point(198, 225);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(80, 60);
            this.btn3.TabIndex = 11;
            this.btn3.Text = "3";
            this.btn3.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // btn0
            // 
            this.btn0.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btn0.Location = new System.Drawing.Point(108, 295);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(80, 60);
            this.btn0.TabIndex = 12;
            this.btn0.Text = "0";
            this.btn0.Click += new System.EventHandler(this.DigitButton_Click);
            // 
            // panelRight
            // 
            this.panelRight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRight.Controls.Add(this.flpProducts);
            this.panelRight.Location = new System.Drawing.Point(440, 10);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(650, 680);
            this.panelRight.TabIndex = 1;
            // 
            // flpProducts
            // 
            this.flpProducts.AutoScroll = true;
            this.flpProducts.Location = new System.Drawing.Point(10, 10);
            this.flpProducts.Name = "flpProducts";
            this.flpProducts.Size = new System.Drawing.Size(630, 660);
            this.flpProducts.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1100, 700);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelRight);
            this.Name = "Form1";
            this.Text = "AJEE FOODS INC. POINT OF SALE";
            this.panelLeft.ResumeLayout(false);
            this.grpOrderInfo.ResumeLayout(false);
            this.grpOrderInfo.PerformLayout();
            this.panelKeypad.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
    }
}

