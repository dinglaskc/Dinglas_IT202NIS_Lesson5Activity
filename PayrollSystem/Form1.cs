using static System.Windows.Forms.DataFormats;

namespace PayrollSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblCivilStat_Click(object sender, EventArgs e)
        {

        }

        private void btnGross_Click(object sender, EventArgs e)
        {
            // BASIC INCOME
            double basicRate = 0, basicHours = 0;
            double.TryParse(txtBasicRate.Text, out basicRate);
            double.TryParse(txtBasicHours.Text, out basicHours);

            double basicIncome = basicRate * basicHours;
            txtBasicIncome.Text = basicIncome.ToString("F2");

            // HONORARIUM INCOME
            double honorRate = 0, honorHours = 0;
            double.TryParse(txtHonorRate.Text, out honorRate);
            double.TryParse(txtHonorHours.Text, out honorHours);

            double honorIncome = honorRate * honorHours;
            txtHonorIncome.Text = honorIncome.ToString("F2");

            // OTHER INCOME
            double otherRate = 0, otherHours = 0;
            double.TryParse(txtOtherRate.Text, out otherRate);
            double.TryParse(txtOtherHours.Text, out otherHours);

            double otherIncome = otherRate * otherHours;
            txtOtherIncome.Text = otherIncome.ToString("F2");

            // GROSS INCOME
            double grossIncome = basicIncome + honorIncome + otherIncome;
            txtGrossIncome.Text = grossIncome.ToString("F2");

            // REGULAR DEDUCTIONS
            double sss = 0, philhealth = 0, incomeTax = 0;

            double.TryParse(txtSSSContri.Text, out sss);
            double.TryParse(txtPhilHealthContri.Text, out philhealth);
            double.TryParse(txtIncomeTaxContri.Text, out incomeTax);

            double pagibig = 200; // fixed

            txtPagibigContri.Text = pagibig.ToString("F2");
        }

        private void btnNet_Click(object sender, EventArgs e)
        {
            double grossIncome = 0;
            double.TryParse(txtGrossIncome.Text, out grossIncome);

            // REGULAR DEDUCTIONS
            double sss = 0, philhealth = 0, pagibig = 0, incomeTax = 0;

            double.TryParse(txtSSSContri.Text, out sss);
            double.TryParse(txtPhilHealthContri.Text, out philhealth);
            double.TryParse(txtPagibigContri.Text, out pagibig);
            double.TryParse(txtIncomeTaxContri.Text, out incomeTax);

            // OTHER DEDUCTIONS
            double sssLoan = 0, pagibigLoan = 0, facultySavings = 0, salaryLoan = 0, otherLoans = 0;

            double.TryParse(txtSSSLoan.Text, out sssLoan);
            double.TryParse(txtPagibigLoan.Text, out pagibigLoan);
            double.TryParse(txtFacultySavings.Text, out facultySavings);
            double.TryParse(txtSalaryLoan.Text, out salaryLoan);
            double.TryParse(txtOtherLoans.Text, out otherLoans);

            // TOTAL DEDUCTIONS
            double totalDeductions = sss + philhealth + pagibig + incomeTax +
                                     sssLoan + pagibigLoan + facultySavings +
                                     salaryLoan + otherLoans;

            txtTotalDeduc.Text = totalDeductions.ToString("F2");

            // NET INCOME
            double netIncome = grossIncome - totalDeductions;
            txtNetIncome.Text = netIncome.ToString("F2");
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            // Clear all input and output fields
            txtBasicRate.Clear();
            txtBasicHours.Clear();
            txtBasicIncome.Clear();
            txtHonorRate.Clear();
            txtHonorHours.Clear();
            txtHonorIncome.Clear();
            txtOtherRate.Clear();
            txtOtherHours.Clear();
            txtOtherIncome.Clear();
            txtGrossIncome.Clear();
            txtSSSContri.Clear();
            txtPhilHealthContri.Clear();
            txtPagibigContri.Clear();
            txtIncomeTaxContri.Clear();
            txtSSSLoan.Clear();
            txtPagibigLoan.Clear();
            txtFacultySavings.Clear();
            txtFacultyLoan.Clear();
            txtSalaryLoan.Clear();
            txtOtherLoans.Clear();
            txtTotalDeduc.Clear();
            txtNetIncome.Clear();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                string emp_num = txtEmploNum.Text;
                string dep = txtDept.Text;
                string cutoff = txtPaydate.Text;
                string payperiod = txtPaydate.Text;
                string basic_pay = txtBasicIncome.Text;
                string otherpay = txtHonorIncome.Text;
                string honorarium = txtOtherIncome.Text;
                string tax = txtIncomeTaxContri.Text;
                string ssscont = txtSSSContri.Text;
                string philhealthcont = txtPhilHealthContri.Text;
                string pagibigcont = txtPagibigContri.Text;
                string grossincome = txtGrossIncome.Text;
                string totaldeduction = txtTotalDeduc.Text;
                string netincome = txtNetIncome.Text;



                PayslipForm f2 = new PayslipForm(emp_num, dep, cutoff, payperiod, basic_pay, otherpay, honorarium, tax, ssscont, pagibigcont, philhealthcont, grossincome, totaldeduction, netincome);
                f2.Show();
            }
            catch
            {
                MessageBox.Show("Incomplete Data");
            }


        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Clear all input and output fields
            txtBasicRate.Clear();
            txtBasicHours.Clear();
            txtBasicIncome.Clear();
            txtHonorRate.Clear();
            txtHonorHours.Clear();
            txtHonorIncome.Clear();
            txtOtherRate.Clear();
            txtOtherHours.Clear();
            txtOtherIncome.Clear();
            txtGrossIncome.Clear();
            txtSSSContri.Clear();
            txtPhilHealthContri.Clear();
            txtPagibigContri.Clear();
            txtIncomeTaxContri.Clear();
            txtSSSLoan.Clear();
            txtPagibigLoan.Clear();
            txtFacultySavings.Clear();
            txtFacultyLoan.Clear();
            txtSalaryLoan.Clear();
            txtOtherLoans.Clear();
            txtTotalDeduc.Clear();
            txtNetIncome.Clear();
        }
    }
}

