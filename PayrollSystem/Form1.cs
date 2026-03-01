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
            double basicRate = Convert.ToDouble(txtBasicRate.Text);
            double basicHours = Convert.ToDouble(txtBasicHours.Text);
            double basicIncome = basicRate * basicHours;
            txtBasicIncome.Text = basicIncome.ToString("N2");

            // HONORARIUM INCOME
            double honorRate = Convert.ToDouble(txtHonorRate.Text);
            double honorHours = Convert.ToDouble(txtHonorHours.Text);
            double honorIncome = honorRate * honorHours;
            txtHonorIncome.Text = honorIncome.ToString("N2");

            // OTHER INCOME
            double otherRate = Convert.ToDouble(txtOtherRate.Text);
            double otherHours = Convert.ToDouble(txtOtherHours.Text);
            double otherIncome = otherRate * otherHours;
            txtOtherIncome.Text = otherIncome.ToString("N2");

            // GROSS INCOME
            double grossIncome = basicIncome + honorIncome + otherIncome;
            txtGrossIncome.Text = grossIncome.ToString("N2");
        }

        private void btnNet_Click(object sender, EventArgs e)
        {
        
        }
    }
}
