using System.Linq.Expressions;

namespace EmployeePayCalculator
{
    public partial class frmEmployeePayCalculator : Form
    {
        public frmEmployeePayCalculator()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Closes the window
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnExit_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Calculates the employee's gross pay, deductions, and net pay based on the rate code and hours worked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (!IsValidData())
            {
                return;
            }
            decimal rateCode = RateCodePicker.Value;
            decimal hourlyRate;
            decimal insuranceDeduction;
            decimal taxDeduction;
            decimal hoursWorked = decimal.Parse(txtHoursWorked.Text);

            switch (rateCode)
            {

                case 1:
                    rateCode = 1;
                    hourlyRate = 10.00m;

                    // Calculate gross pay with overtime consideration
                    if (hoursWorked > 40)
                    {
                        decimal overtimeHours = hoursWorked - 40;
                        decimal overtimePay = overtimeHours * (hourlyRate * 1.5m);
                        hoursWorked = (40 * hourlyRate) + overtimePay;
                    }
                    else
                        hoursWorked *= hourlyRate;

                    txtGrossPay.Text = hoursWorked.ToString("C");

                    // Insurance deduction is 5% of gross pay for all rate codes
                    insuranceDeduction = hoursWorked * 0.05m;
                    txtInsurance.Text = insuranceDeduction.ToString("C");

                    // Tax deduction is 10% of gross pay for all rate codes
                    taxDeduction = hoursWorked * 0.1m;
                    txtTax.Text = taxDeduction.ToString("C");

                    //Net Pay Calculation
                    txtNetPay.Text = (hoursWorked - insuranceDeduction - taxDeduction).ToString("C");
                    break;
                case 2:
                    rateCode = 2;
                    hourlyRate = 12.50m;

                    // Calculate gross pay with overtime consideration
                    if (hoursWorked > 40)
                    {
                        decimal overtimeHours = hoursWorked - 40;
                        decimal overtimePay = overtimeHours * (hourlyRate * 1.5m);
                        hoursWorked = (40 * hourlyRate) + overtimePay;
                    }
                    else
                        hoursWorked *= hourlyRate;

                    txtGrossPay.Text = hoursWorked.ToString("C");

                    // Insurance deduction is 5% of gross pay for all rate codes
                    insuranceDeduction = hoursWorked * 0.05m;
                    txtInsurance.Text = insuranceDeduction.ToString("C");

                    // Tax deduction is 10% of gross pay for all rate codes
                    taxDeduction = hoursWorked * 0.1m;
                    txtTax.Text = taxDeduction.ToString("C");

                    //Net Pay Calculation
                    txtNetPay.Text = (hoursWorked - insuranceDeduction - taxDeduction).ToString("C");
                    break;
                case 3:
                    rateCode = 3;
                    hourlyRate = 15.00m;

                    // Calculate gross pay with overtime consideration
                    if (hoursWorked > 40)
                    {
                        decimal overtimeHours = hoursWorked - 40;
                        decimal overtimePay = overtimeHours * (hourlyRate * 1.5m);
                        hoursWorked = (40 * hourlyRate) + overtimePay;
                    }
                    else
                        hoursWorked *= hourlyRate;

                    txtGrossPay.Text = hoursWorked.ToString("C");

                    // Insurance deduction is 5% of gross pay for all rate codes
                    insuranceDeduction = hoursWorked * 0.05m;
                    txtInsurance.Text = insuranceDeduction.ToString("C");

                    // Tax deduction is 10% of gross pay for all rate codes
                    taxDeduction = hoursWorked * 0.1m;
                    txtTax.Text = taxDeduction.ToString("C");

                    //Net Pay Calculation
                    txtNetPay.Text = (hoursWorked - insuranceDeduction - taxDeduction).ToString("C");
                    break;
                case 4:
                    rateCode = 4;
                    hourlyRate = 17.50m;
                    // Calculate gross pay with overtime consideration
                    if (hoursWorked > 40)
                    {
                        decimal overtimeHours = hoursWorked - 40;
                        decimal overtimePay = overtimeHours * (hourlyRate * 1.5m);
                        hoursWorked = (40 * hourlyRate) + overtimePay;
                    }
                    else
                        hoursWorked *= hourlyRate;

                    txtGrossPay.Text = hoursWorked.ToString("C");

                    // Insurance deduction is 5% of gross pay for all rate codes
                    insuranceDeduction = hoursWorked * 0.05m;
                    txtInsurance.Text = insuranceDeduction.ToString("C");

                    // Tax deduction is 10% of gross pay for all rate codes
                    taxDeduction = hoursWorked * 0.1m;
                    txtTax.Text = taxDeduction.ToString("C");

                    //Net Pay Calculation
                    txtNetPay.Text = (hoursWorked - insuranceDeduction - taxDeduction).ToString("C");
                    break;
                case 5:
                    rateCode = 5;
                    hourlyRate = 20.00m;

                    // Calculate gross pay with overtime consideration
                    if (hoursWorked > 40)
                    {
                        decimal overtimeHours = hoursWorked - 40;
                        decimal overtimePay = overtimeHours * (hourlyRate * 1.5m);
                        hoursWorked = (40 * hourlyRate) + overtimePay;
                    }
                    else
                        hoursWorked *= hourlyRate;

                    txtGrossPay.Text = hoursWorked.ToString("C");

                    // Insurance deduction is 5% of gross pay for all rate codes
                    insuranceDeduction = hoursWorked * 0.05m;
                    txtInsurance.Text = insuranceDeduction.ToString("C");

                    // Tax deduction is 10% of gross pay for all rate codes
                    taxDeduction = hoursWorked * 0.1m;
                    txtTax.Text = taxDeduction.ToString("C");

                    //Net Pay Calculation
                    txtNetPay.Text = (hoursWorked - insuranceDeduction - taxDeduction).ToString("C");
                    break;
                default:

                    break;
            }
        }

        /// <summary>
        /// Validates the user input data
        /// </summary>
        /// <returns>Message box showing all errors. Nothing if no errors.</returns>
        private bool IsValidData()
        {
            bool success = true;
            string errorMessage = "";
            errorMessage += IsPresent(txtFirstName.Text, "First Name");
            errorMessage += IsPresent(txtLastName.Text, "Last Name");
            errorMessage += IsDecimal(txtHoursWorked.Text, "Hours Worked");
            errorMessage += IsPresent(txtHoursWorked.Text, "Hours Worked");
            errorMessage += IsPresent(txtSSN.Text, "SSN");
            errorMessage += IsValidSSN(txtSSN, "SSN");

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }


        /// <summary>
        /// Checks if the user entered a value
        /// </summary>
        /// <param name="value">The textbox being checked</param>
        /// <param name="name">The name of the textbox</param>
        /// <returns>Message indicating if the value is present.</returns>
        public static string IsPresent(string value, string name)
        {
            string msg = "";
            if (value == "")
            {
                msg = $"{name} is a required field." + Environment.NewLine;
            }
            return msg;
        }

        /// <summary>
        /// Checks if the value entered is a valid decimal
        /// </summary>
        /// <param name="value">The textbox being checked</param>
        /// <param name="name">The name of the textbox</param>
        /// <returns>Message indicating if the value is a valid decimal.</returns>
        public static string IsDecimal(string value, string name)
        {
            string msg = "";
            if (!Decimal.TryParse(value, out _))
            {
                msg = $"{name} must be a valid decimal value." + Environment.NewLine;
            }
            return msg;
        }

        /// <summary>
        /// Checks that the SSN entered by user is in a valid format
        /// </summary>
        /// <param name="textBox">The Textbox being checked</param>
        /// <param name="name">The name of the textbox</param>
        /// <returns>Message indicating if the SSN is valid.</returns>
        public static string IsValidSSN(TextBox textBox, string name)
        {
            string msg = "";
            // Simple SSN validation (format: XXX-XX-XXXX)
            if (!System.Text.RegularExpressions.Regex.IsMatch(textBox.Text, @"^\d{3}-\d{2}-\d{4}$"))
            {
                msg = $"{name} must be in the format XXX-XX-XXXX." + Environment.NewLine;
                textBox.Focus();
            }
            return msg;
        }

    }

}
