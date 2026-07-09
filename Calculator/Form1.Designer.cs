namespace Calculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button0 = new Button();
            btnClear = new Button();
            btnPlus = new Button();
            btnMinus = new Button();
            btnDivide = new Button();
            txtDisplay = new TextBox();
            btnMultiply = new Button();
            btnEquals = new Button();
            txtTotal = new TextBox();
            btnBackspace = new Button();
            btnMod = new Button();
            btnPlusMinus = new Button();
            btnComma = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(26, 123);
            button1.Name = "button1";
            button1.Size = new Size(35, 35);
            button1.TabIndex = 0;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += Button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(67, 123);
            button2.Name = "button2";
            button2.Size = new Size(35, 35);
            button2.TabIndex = 1;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += Button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(108, 123);
            button3.Name = "button3";
            button3.Size = new Size(35, 35);
            button3.TabIndex = 2;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(26, 166);
            button4.Name = "button4";
            button4.Size = new Size(35, 35);
            button4.TabIndex = 3;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += Button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(67, 166);
            button5.Name = "button5";
            button5.Size = new Size(35, 35);
            button5.TabIndex = 4;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += Button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(108, 166);
            button6.Name = "button6";
            button6.Size = new Size(35, 35);
            button6.TabIndex = 5;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += Button6_Click;
            // 
            // button7
            // 
            button7.Location = new Point(26, 207);
            button7.Name = "button7";
            button7.Size = new Size(35, 35);
            button7.TabIndex = 6;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += Button7_Click;
            // 
            // button8
            // 
            button8.Location = new Point(67, 207);
            button8.Name = "button8";
            button8.Size = new Size(35, 35);
            button8.TabIndex = 7;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += Button8_Click;
            // 
            // button9
            // 
            button9.Location = new Point(108, 207);
            button9.Name = "button9";
            button9.Size = new Size(35, 35);
            button9.TabIndex = 8;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += Button9_Click;
            // 
            // button0
            // 
            button0.Location = new Point(67, 248);
            button0.Name = "button0";
            button0.Size = new Size(35, 35);
            button0.TabIndex = 9;
            button0.Text = "0";
            button0.UseVisualStyleBackColor = true;
            button0.Click += Button0_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(67, 82);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(35, 35);
            btnClear.TabIndex = 10;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            // 
            // btnPlus
            // 
            btnPlus.Location = new Point(149, 207);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(35, 35);
            btnPlus.TabIndex = 11;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += BtnPlus_Click;
            // 
            // btnMinus
            // 
            btnMinus.Location = new Point(149, 166);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(35, 35);
            btnMinus.TabIndex = 12;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = true;
            btnMinus.Click += BtnMinus_Click;
            // 
            // btnDivide
            // 
            btnDivide.Location = new Point(149, 82);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(35, 35);
            btnDivide.TabIndex = 14;
            btnDivide.Text = "/";
            btnDivide.UseVisualStyleBackColor = true;
            btnDivide.Click += BtnDivide_Click;
            // 
            // txtDisplay
            // 
            txtDisplay.Location = new Point(26, 16);
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(158, 26);
            txtDisplay.TabIndex = 15;
            txtDisplay.TextAlign = HorizontalAlignment.Right;
            // 
            // btnMultiply
            // 
            btnMultiply.Location = new Point(149, 125);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(35, 35);
            btnMultiply.TabIndex = 16;
            btnMultiply.Text = "*";
            btnMultiply.UseVisualStyleBackColor = true;
            btnMultiply.Click += BtnMultiply_Click;
            // 
            // btnEquals
            // 
            btnEquals.BackColor = Color.LightCoral;
            btnEquals.Location = new Point(149, 248);
            btnEquals.Name = "btnEquals";
            btnEquals.Size = new Size(35, 35);
            btnEquals.TabIndex = 17;
            btnEquals.Text = "=";
            btnEquals.UseVisualStyleBackColor = false;
            btnEquals.Click += BtnEquals_Click;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(26, 39);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(158, 26);
            txtTotal.TabIndex = 18;
            txtTotal.Text = "0";
            txtTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // btnBackspace
            // 
            btnBackspace.Font = new Font("Segoe UI", 10.5F);
            btnBackspace.Image = (Image)resources.GetObject("btnBackspace.Image");
            btnBackspace.Location = new Point(26, 82);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Size = new Size(35, 35);
            btnBackspace.TabIndex = 19;
            btnBackspace.UseVisualStyleBackColor = true;
            btnBackspace.Click += BtnBackspace_Click;
            // 
            // btnMod
            // 
            btnMod.Location = new Point(108, 82);
            btnMod.Name = "btnMod";
            btnMod.Size = new Size(35, 35);
            btnMod.TabIndex = 20;
            btnMod.Text = "%";
            btnMod.UseVisualStyleBackColor = true;
            btnMod.Click += BtnMod_Click;
            // 
            // btnPlusMinus
            // 
            btnPlusMinus.Font = new Font("Segoe UI", 9F);
            btnPlusMinus.Location = new Point(26, 248);
            btnPlusMinus.Name = "btnPlusMinus";
            btnPlusMinus.Size = new Size(35, 35);
            btnPlusMinus.TabIndex = 21;
            btnPlusMinus.Text = "+/-";
            btnPlusMinus.UseVisualStyleBackColor = true;
            btnPlusMinus.Click += BtnPlusMinus_Click;
            // 
            // btnComma
            // 
            btnComma.Location = new Point(108, 248);
            btnComma.Name = "btnComma";
            btnComma.Size = new Size(35, 35);
            btnComma.TabIndex = 22;
            btnComma.Text = ",";
            btnComma.UseVisualStyleBackColor = true;
            btnComma.Click += BtnComma_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(205, 300);
            Controls.Add(btnComma);
            Controls.Add(btnPlusMinus);
            Controls.Add(btnMod);
            Controls.Add(btnBackspace);
            Controls.Add(txtTotal);
            Controls.Add(btnEquals);
            Controls.Add(btnMultiply);
            Controls.Add(txtDisplay);
            Controls.Add(btnDivide);
            Controls.Add(btnMinus);
            Controls.Add(btnPlus);
            Controls.Add(btnClear);
            Controls.Add(button0);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button0;
        private Button btnClear;
        private Button btnPlus;
        private Button btnMinus;
        private Button btnDivide;
        private TextBox txtDisplay;
        private Button btnMultiply;
        private Button btnEquals;
        private TextBox txtTotal;
        private Button btnBackspace;
        private Button btnMod;
        private Button btnPlusMinus;
        private Button btnComma;
    }
}
