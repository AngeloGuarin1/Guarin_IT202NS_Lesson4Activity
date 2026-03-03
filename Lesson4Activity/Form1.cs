using System;
using System.Windows.Forms;

namespace Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void NumbersOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }
        private double GetValue(TextBox txt)
        {
            return string.IsNullOrWhiteSpace(txt.Text) ? 0 : Convert.ToDouble(txt.Text);
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblPaydate_Click(object sender, EventArgs e)
        {

        }

        private void lblDesignation_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lblTax_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // REQUIRED FIELD CHECK
                if (string.IsNullOrWhiteSpace(txtRateBasic.Text) ||
                    string.IsNullOrWhiteSpace(txtHoursBasic.Text))
                {
                    MessageBox.Show("Basic Pay fields cannot be empty.",
                                    "Input Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                // ===== BASIC PAY =====
                double basicRate = Convert.ToDouble(txtRateBasic.Text);
                double basicHours = Convert.ToDouble(txtHoursBasic.Text);
                double incomePerCutoff = basicRate * basicHours;
                txtIncomePerCutoff.Text = incomePerCutoff.ToString("N2");

                // ===== HONORARIUM =====
                double honorRate = string.IsNullOrWhiteSpace(txtRateHonorarium.Text) ? 0 : Convert.ToDouble(txtRateHonorarium.Text);
                double honorHours = string.IsNullOrWhiteSpace(txtHoursHonorarium.Text) ? 0 : Convert.ToDouble(txtHoursHonorarium.Text);
                double totalHonorarium = honorRate * honorHours;
                txtTotalHonorarium.Text = totalHonorarium.ToString("N2");

                // ===== OTHER INCOME =====
                double otherRate = string.IsNullOrWhiteSpace(txtRateOther.Text) ? 0 : Convert.ToDouble(txtRateOther.Text);
                double otherHours = string.IsNullOrWhiteSpace(txtHoursOther.Text) ? 0 : Convert.ToDouble(txtHoursOther.Text);
                double totalOtherIncome = otherRate * otherHours;
                txtTotalOtherIncome.Text = totalOtherIncome.ToString("N2");

                // ===== GROSS INCOME =====
                double grossIncome = incomePerCutoff + totalHonorarium + totalOtherIncome;
                txtGrossIncome.Text = grossIncome.ToString("N2");

                // ===== TOTAL DEDUCTIONS =====
                double totalDeductions =
                    GetValue(txtSSS) +
                    GetValue(txtPhilHealth) +
                    GetValue(txtPagibig) +
                    GetValue(txtTax) +
                    GetValue(txtSSSLoan) +
                    GetValue(txtPagibigLoan) +
                    GetValue(txtFacultyDeposit) +
                    GetValue(txtFacultyLoan) +
                    GetValue(txtSalaryLoan) +
                    GetValue(txtOtherAmount);

                txtTotalDeductions.Text = totalDeductions.ToString("N2");

                // ===== NET INCOME =====
                txtNetIncome.Text = (grossIncome - totalDeductions).ToString("N2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid input! Numbers only.",
                                "Format Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected Error: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtRateBasic.KeyPress += NumbersOnly;
            txtHoursBasic.KeyPress += NumbersOnly;

            // Honorarium
            txtRateHonorarium.KeyPress += NumbersOnly;
            txtHoursHonorarium.KeyPress += NumbersOnly;

            // Other Income
            txtRateOther.KeyPress += NumbersOnly;
            txtHoursOther.KeyPress += NumbersOnly;

            // Regular Deductions
            txtSSS.KeyPress += NumbersOnly;
            txtPhilHealth.KeyPress += NumbersOnly;
            txtPagibig.KeyPress += NumbersOnly;
            txtTax.KeyPress += NumbersOnly;

            // Other Deductions
            txtSSSLoan.KeyPress += NumbersOnly;
            txtPagibigLoan.KeyPress += NumbersOnly;
            txtFacultyDeposit.KeyPress += NumbersOnly;
            txtFacultyLoan.KeyPress += NumbersOnly;
            txtSalaryLoan.KeyPress += NumbersOnly;
            txtOtherAmount.KeyPress += NumbersOnly;
        }

        private void txtHonorRate_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                    c.Text = "";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
