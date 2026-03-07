using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Metadata;
using System.Text;
using System.Windows.Forms;

namespace PayrollSystem
{
    public partial class PayslipForm : Form
    {

        public PayslipForm(string emp_name, string dep, string cutoff, string payperiod,
              string basic_pay, string otherpay, string honorarium,
              string tax, string ssscont, string philhealthcont,
              string pagibigcont, string grossincome,
              string totaldeduction, string netincome)
        {
            InitializeComponent();

            lblEmployeeName.Text = emp_name;

            Random rnd = new Random();
            int emp_num = rnd.Next(1000000, 9999999);
            string employee_number = emp_num.ToString();
            lblEmployeeCode.Text = employee_number;

            lblDepartment.Text = dep;
            lblCutOff.Text = cutoff;
            lblPayPeriod.Text = payperiod;
            lblBasicPay.Text = basic_pay;
            lblOvertime.Text = otherpay;
            lblTotalOvertime.Text = otherpay;
            lblHonorarium.Text = honorarium;
            lblTax.Text = tax;
            lblSSSContri.Text = ssscont;
            lblHDMF.Text = pagibigcont;
            lblPhilhealthContri.Text = philhealthcont;

            double oldnetincome = Convert.ToDouble(netincome);
            double olddeduction = Convert.ToDouble(totaldeduction);
            double newdeduction = olddeduction + 750;
            double newnetincome = oldnetincome - 750;

            lblGrossIncome.Text = grossincome;
            lblTotalEarnings.Text = grossincome;
            lblTotalDeduc.Text = newdeduction.ToString();
            lblDeductions.Text = newdeduction.ToString();
            lblNetPay.Text = newnetincome.ToString();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void lblEmployeeCode_Click(object sender, EventArgs e)
        {

        }
    }
}
