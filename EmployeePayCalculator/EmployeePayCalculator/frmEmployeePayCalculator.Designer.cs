namespace EmployeePayCalculator
{
    partial class frmEmployeePayCalculator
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
            label1 = new Label();
            txtFirstName = new TextBox();
            label2 = new Label();
            txtLastName = new TextBox();
            label3 = new Label();
            txtSSN = new TextBox();
            label4 = new Label();
            RateCodePicker = new NumericUpDown();
            label5 = new Label();
            txtHoursWorked = new TextBox();
            label6 = new Label();
            txtGrossPay = new TextBox();
            label7 = new Label();
            txtInsurance = new TextBox();
            label8 = new Label();
            txtTax = new TextBox();
            label9 = new Label();
            txtNetPay = new TextBox();
            btnCalculate = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)RateCodePicker).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 33);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 0;
            label1.Text = "First Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(85, 30);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(151, 23);
            txtFirstName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 72);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 2;
            label2.Text = "Last Name:";
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(85, 69);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(151, 23);
            txtLastName.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 112);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 4;
            label3.Text = "SSN:";
            // 
            // txtSSN
            // 
            txtSSN.Location = new Point(85, 109);
            txtSSN.Name = "txtSSN";
            txtSSN.Size = new Size(151, 23);
            txtSSN.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 153);
            label4.Name = "label4";
            label4.Size = new Size(103, 15);
            label4.TabIndex = 6;
            label4.Text = "Hourly Rate Code:";
            // 
            // RateCodePicker
            // 
            RateCodePicker.Location = new Point(121, 151);
            RateCodePicker.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            RateCodePicker.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            RateCodePicker.Name = "RateCodePicker";
            RateCodePicker.Size = new Size(115, 23);
            RateCodePicker.TabIndex = 7;
            RateCodePicker.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 187);
            label5.Name = "label5";
            label5.Size = new Size(86, 15);
            label5.TabIndex = 8;
            label5.Text = "Hours Worked:";
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.Location = new Point(104, 184);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(132, 23);
            txtHoursWorked.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 220);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 10;
            label6.Text = "Gross Pay:";
            // 
            // txtGrossPay
            // 
            txtGrossPay.Location = new Point(85, 217);
            txtGrossPay.Name = "txtGrossPay";
            txtGrossPay.ReadOnly = true;
            txtGrossPay.Size = new Size(151, 23);
            txtGrossPay.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(13, 255);
            label7.Name = "label7";
            label7.Size = new Size(61, 15);
            label7.TabIndex = 12;
            label7.Text = "Insurance:";
            // 
            // txtInsurance
            // 
            txtInsurance.Location = new Point(85, 252);
            txtInsurance.Name = "txtInsurance";
            txtInsurance.ReadOnly = true;
            txtInsurance.Size = new Size(151, 23);
            txtInsurance.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 290);
            label8.Name = "label8";
            label8.Size = new Size(27, 15);
            label8.TabIndex = 14;
            label8.Text = "Tax:";
            // 
            // txtTax
            // 
            txtTax.Location = new Point(85, 287);
            txtTax.Name = "txtTax";
            txtTax.ReadOnly = true;
            txtTax.Size = new Size(151, 23);
            txtTax.TabIndex = 15;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(13, 323);
            label9.Name = "label9";
            label9.Size = new Size(51, 15);
            label9.TabIndex = 16;
            label9.Text = "Net Pay:";
            // 
            // txtNetPay
            // 
            txtNetPay.Location = new Point(85, 320);
            txtNetPay.Name = "txtNetPay";
            txtNetPay.ReadOnly = true;
            txtNetPay.Size = new Size(151, 23);
            txtNetPay.TabIndex = 17;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(161, 369);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(75, 23);
            btnCalculate.TabIndex = 18;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(23, 369);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 23);
            btnExit.TabIndex = 19;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(270, 404);
            Controls.Add(btnExit);
            Controls.Add(btnCalculate);
            Controls.Add(txtNetPay);
            Controls.Add(label9);
            Controls.Add(txtTax);
            Controls.Add(label8);
            Controls.Add(txtInsurance);
            Controls.Add(label7);
            Controls.Add(txtGrossPay);
            Controls.Add(label6);
            Controls.Add(txtHoursWorked);
            Controls.Add(label5);
            Controls.Add(RateCodePicker);
            Controls.Add(label4);
            Controls.Add(txtSSN);
            Controls.Add(label3);
            Controls.Add(txtLastName);
            Controls.Add(label2);
            Controls.Add(txtFirstName);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Employee Pay Calculator";
            ((System.ComponentModel.ISupportInitialize)RateCodePicker).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtFirstName;
        private Label label2;
        private TextBox txtLastName;
        private Label label3;
        private TextBox txtSSN;
        private Label label4;
        private NumericUpDown RateCodePicker;
        private Label label5;
        private TextBox txtHoursWorked;
        private Label label6;
        private TextBox txtGrossPay;
        private Label label7;
        private TextBox txtInsurance;
        private Label label8;
        private TextBox txtTax;
        private Label label9;
        private TextBox txtNetPay;
        private Button btnCalculate;
        private Button btnExit;
    }
}
