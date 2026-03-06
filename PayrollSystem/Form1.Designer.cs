namespace PayrollSystem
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
            label1 = new Label();
            gbxEmployee = new GroupBox();
            txtDesignation = new TextBox();
            lblDesignation = new Label();
            txtEmploStatus = new TextBox();
            lblEmploStatus = new Label();
            txtPaydate = new TextBox();
            lblPaydate = new Label();
            txtQDS = new TextBox();
            lblQDS = new Label();
            txtCivilStat = new TextBox();
            lblCivilStat = new Label();
            txtSurname = new TextBox();
            lblSurname = new Label();
            txtMidName = new TextBox();
            lblMidName = new Label();
            txtFirstName = new TextBox();
            lblFirstName = new Label();
            txtDept = new TextBox();
            lblDept = new Label();
            txtEmploNum = new TextBox();
            lblEmploNum = new Label();
            pictureBox1 = new PictureBox();
            gbxBasicIncome = new GroupBox();
            txtBasicIncome = new TextBox();
            lblBasicIncome = new Label();
            txtBasicHours = new TextBox();
            lblBasicHours = new Label();
            txtBasicRate = new TextBox();
            lblBasicRate = new Label();
            gbxHonorarium = new GroupBox();
            txtHonorIncome = new TextBox();
            lblHonorIncome = new Label();
            txtHonorHours = new TextBox();
            lblHonorHours = new Label();
            txtHonorRate = new TextBox();
            lblHonorRate = new Label();
            gbxOtherIncome = new GroupBox();
            txtOtherIncome = new TextBox();
            lblOtherIncome = new Label();
            txtOtherHours = new TextBox();
            lblOtherHours = new Label();
            txtOtherRate = new TextBox();
            lblOtherRate = new Label();
            gbxSummaryIncome = new GroupBox();
            txtNetIncome = new TextBox();
            txtGrossIncome = new TextBox();
            lblNetIncome = new Label();
            lblGrossIncome = new Label();
            gbxRegDeduc = new GroupBox();
            txtIncomeTaxContri = new TextBox();
            lblIncomeTaxContri = new Label();
            txtPagibigContri = new TextBox();
            lblPagibigContri = new Label();
            txtPhilHealthContri = new TextBox();
            lblPhilHealthContri = new Label();
            txtSSSContri = new TextBox();
            lblSSSContri = new Label();
            gbxOtherDeduc = new GroupBox();
            txtOtherLoans = new TextBox();
            lblOtherLoans = new Label();
            txtSalaryLoan = new TextBox();
            lblSalaryLoan = new Label();
            txtFacultyLoan = new TextBox();
            lblFacultyLoan = new Label();
            txtFacultySavings = new TextBox();
            lblFacultySavings = new Label();
            txtPagibigLoan = new TextBox();
            lblPagibigLoan = new Label();
            txtSSSLoan = new TextBox();
            lblSSSLoan = new Label();
            gbxDeducSum = new GroupBox();
            txtTotalDeduc = new TextBox();
            lblTotalDeduc = new Label();
            btnGross = new Button();
            btnNet = new Button();
            btnSave = new Button();
            btnUpdate = new Button();
            btnNew = new Button();
            gbxEmployee.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            gbxBasicIncome.SuspendLayout();
            gbxHonorarium.SuspendLayout();
            gbxOtherIncome.SuspendLayout();
            gbxSummaryIncome.SuspendLayout();
            gbxRegDeduc.SuspendLayout();
            gbxOtherDeduc.SuspendLayout();
            gbxDeducSum.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1475, 32);
            label1.TabIndex = 0;
            label1.Text = "SE-RI'S CHOICE PAYROLL";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // gbxEmployee
            // 
            gbxEmployee.Controls.Add(txtDesignation);
            gbxEmployee.Controls.Add(lblDesignation);
            gbxEmployee.Controls.Add(txtEmploStatus);
            gbxEmployee.Controls.Add(lblEmploStatus);
            gbxEmployee.Controls.Add(txtPaydate);
            gbxEmployee.Controls.Add(lblPaydate);
            gbxEmployee.Controls.Add(txtQDS);
            gbxEmployee.Controls.Add(lblQDS);
            gbxEmployee.Controls.Add(txtCivilStat);
            gbxEmployee.Controls.Add(lblCivilStat);
            gbxEmployee.Controls.Add(txtSurname);
            gbxEmployee.Controls.Add(lblSurname);
            gbxEmployee.Controls.Add(txtMidName);
            gbxEmployee.Controls.Add(lblMidName);
            gbxEmployee.Controls.Add(txtFirstName);
            gbxEmployee.Controls.Add(lblFirstName);
            gbxEmployee.Controls.Add(txtDept);
            gbxEmployee.Controls.Add(lblDept);
            gbxEmployee.Controls.Add(txtEmploNum);
            gbxEmployee.Controls.Add(lblEmploNum);
            gbxEmployee.Controls.Add(pictureBox1);
            gbxEmployee.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbxEmployee.Location = new Point(12, 76);
            gbxEmployee.Name = "gbxEmployee";
            gbxEmployee.Size = new Size(1434, 410);
            gbxEmployee.TabIndex = 1;
            gbxEmployee.TabStop = false;
            gbxEmployee.Text = "EMPLOYEE BASIC INFO:";
            // 
            // txtDesignation
            // 
            txtDesignation.Location = new Point(1039, 358);
            txtDesignation.Name = "txtDesignation";
            txtDesignation.Size = new Size(280, 39);
            txtDesignation.TabIndex = 21;
            // 
            // lblDesignation
            // 
            lblDesignation.AutoSize = true;
            lblDesignation.Font = new Font("Segoe UI", 9F);
            lblDesignation.Location = new Point(757, 358);
            lblDesignation.Name = "lblDesignation";
            lblDesignation.Size = new Size(147, 32);
            lblDesignation.TabIndex = 20;
            lblDesignation.Text = "Designation:";
            // 
            // txtEmploStatus
            // 
            txtEmploStatus.Location = new Point(1039, 313);
            txtEmploStatus.Name = "txtEmploStatus";
            txtEmploStatus.Size = new Size(280, 39);
            txtEmploStatus.TabIndex = 19;
            // 
            // lblEmploStatus
            // 
            lblEmploStatus.AutoSize = true;
            lblEmploStatus.Font = new Font("Segoe UI", 9F);
            lblEmploStatus.Location = new Point(757, 313);
            lblEmploStatus.Name = "lblEmploStatus";
            lblEmploStatus.Size = new Size(195, 32);
            lblEmploStatus.TabIndex = 18;
            lblEmploStatus.Text = "Employee Status:";
            // 
            // txtPaydate
            // 
            txtPaydate.Location = new Point(1039, 268);
            txtPaydate.Name = "txtPaydate";
            txtPaydate.Size = new Size(280, 39);
            txtPaydate.TabIndex = 17;
            // 
            // lblPaydate
            // 
            lblPaydate.AutoSize = true;
            lblPaydate.Font = new Font("Segoe UI", 9F);
            lblPaydate.Location = new Point(757, 265);
            lblPaydate.Name = "lblPaydate";
            lblPaydate.Size = new Size(102, 32);
            lblPaydate.TabIndex = 16;
            lblPaydate.Text = "Paydate:";
            // 
            // txtQDS
            // 
            txtQDS.Location = new Point(1039, 223);
            txtQDS.Name = "txtQDS";
            txtQDS.Size = new Size(280, 39);
            txtQDS.TabIndex = 15;
            // 
            // lblQDS
            // 
            lblQDS.AutoSize = true;
            lblQDS.Font = new Font("Segoe UI", 9F);
            lblQDS.ImageAlign = ContentAlignment.BottomLeft;
            lblQDS.Location = new Point(667, 220);
            lblQDS.Name = "lblQDS";
            lblQDS.Size = new Size(314, 32);
            lblQDS.TabIndex = 14;
            lblQDS.Text = "Qualified Dependent Status:";
            // 
            // txtCivilStat
            // 
            txtCivilStat.Location = new Point(1039, 173);
            txtCivilStat.Name = "txtCivilStat";
            txtCivilStat.Size = new Size(280, 39);
            txtCivilStat.TabIndex = 13;
            // 
            // lblCivilStat
            // 
            lblCivilStat.AutoSize = true;
            lblCivilStat.Font = new Font("Segoe UI", 9F);
            lblCivilStat.Location = new Point(757, 173);
            lblCivilStat.Name = "lblCivilStat";
            lblCivilStat.Size = new Size(135, 32);
            lblCivilStat.TabIndex = 12;
            lblCivilStat.Text = "Civil Status:";
            lblCivilStat.Click += lblCivilStat_Click;
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(1039, 128);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(280, 39);
            txtSurname.TabIndex = 11;
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Font = new Font("Segoe UI", 9F);
            lblSurname.Location = new Point(757, 128);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(114, 32);
            lblSurname.TabIndex = 10;
            lblSurname.Text = "Surname:";
            // 
            // txtMidName
            // 
            txtMidName.Location = new Point(1039, 83);
            txtMidName.Name = "txtMidName";
            txtMidName.Size = new Size(280, 39);
            txtMidName.TabIndex = 9;
            // 
            // lblMidName
            // 
            lblMidName.AutoSize = true;
            lblMidName.Font = new Font("Segoe UI", 9F);
            lblMidName.Location = new Point(757, 83);
            lblMidName.Name = "lblMidName";
            lblMidName.Size = new Size(165, 32);
            lblMidName.TabIndex = 8;
            lblMidName.Text = "Middle Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(1039, 38);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(280, 39);
            txtFirstName.TabIndex = 7;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9F);
            lblFirstName.Location = new Point(757, 38);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(127, 32);
            lblFirstName.TabIndex = 6;
            lblFirstName.Text = "FirstName:";
            // 
            // txtDept
            // 
            txtDept.Location = new Point(299, 352);
            txtDept.Name = "txtDept";
            txtDept.Size = new Size(280, 39);
            txtDept.TabIndex = 5;
            // 
            // lblDept
            // 
            lblDept.AutoSize = true;
            lblDept.Font = new Font("Segoe UI", 9F);
            lblDept.Location = new Point(29, 355);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(147, 32);
            lblDept.TabIndex = 4;
            lblDept.Text = "Department:";
            // 
            // txtEmploNum
            // 
            txtEmploNum.Location = new Point(299, 307);
            txtEmploNum.Name = "txtEmploNum";
            txtEmploNum.Size = new Size(280, 39);
            txtEmploNum.TabIndex = 3;
            // 
            // lblEmploNum
            // 
            lblEmploNum.AutoSize = true;
            lblEmploNum.Font = new Font("Segoe UI", 9F);
            lblEmploNum.Location = new Point(29, 310);
            lblEmploNum.Name = "lblEmploNum";
            lblEmploNum.Size = new Size(219, 32);
            lblEmploNum.TabIndex = 2;
            lblEmploNum.Text = "Employee Number:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(76, 38);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(250, 250);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // gbxBasicIncome
            // 
            gbxBasicIncome.Controls.Add(txtBasicIncome);
            gbxBasicIncome.Controls.Add(lblBasicIncome);
            gbxBasicIncome.Controls.Add(txtBasicHours);
            gbxBasicIncome.Controls.Add(lblBasicHours);
            gbxBasicIncome.Controls.Add(txtBasicRate);
            gbxBasicIncome.Controls.Add(lblBasicRate);
            gbxBasicIncome.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbxBasicIncome.Location = new Point(12, 492);
            gbxBasicIncome.Name = "gbxBasicIncome";
            gbxBasicIncome.Size = new Size(706, 203);
            gbxBasicIncome.TabIndex = 6;
            gbxBasicIncome.TabStop = false;
            gbxBasicIncome.Text = "BASIC INCOME:";
            // 
            // txtBasicIncome
            // 
            txtBasicIncome.Location = new Point(299, 141);
            txtBasicIncome.Name = "txtBasicIncome";
            txtBasicIncome.ReadOnly = true;
            txtBasicIncome.Size = new Size(280, 39);
            txtBasicIncome.TabIndex = 7;
            // 
            // lblBasicIncome
            // 
            lblBasicIncome.AutoSize = true;
            lblBasicIncome.Font = new Font("Segoe UI", 9F);
            lblBasicIncome.Location = new Point(29, 144);
            lblBasicIncome.Name = "lblBasicIncome";
            lblBasicIncome.Size = new Size(199, 32);
            lblBasicIncome.TabIndex = 6;
            lblBasicIncome.Text = "Income / Cut Off:";
            // 
            // txtBasicHours
            // 
            txtBasicHours.Location = new Point(299, 96);
            txtBasicHours.Name = "txtBasicHours";
            txtBasicHours.Size = new Size(280, 39);
            txtBasicHours.TabIndex = 5;
            // 
            // lblBasicHours
            // 
            lblBasicHours.AutoSize = true;
            lblBasicHours.Font = new Font("Segoe UI", 9F);
            lblBasicHours.Location = new Point(29, 99);
            lblBasicHours.Name = "lblBasicHours";
            lblBasicHours.Size = new Size(256, 32);
            lblBasicHours.TabIndex = 4;
            lblBasicHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtBasicRate
            // 
            txtBasicRate.Location = new Point(299, 47);
            txtBasicRate.Name = "txtBasicRate";
            txtBasicRate.Size = new Size(280, 39);
            txtBasicRate.TabIndex = 3;
            // 
            // lblBasicRate
            // 
            lblBasicRate.AutoSize = true;
            lblBasicRate.Font = new Font("Segoe UI", 9F);
            lblBasicRate.Location = new Point(29, 50);
            lblBasicRate.Name = "lblBasicRate";
            lblBasicRate.Size = new Size(142, 32);
            lblBasicRate.TabIndex = 2;
            lblBasicRate.Text = "Rate / Hour:";
            lblBasicRate.Click += label4_Click;
            // 
            // gbxHonorarium
            // 
            gbxHonorarium.Controls.Add(txtHonorIncome);
            gbxHonorarium.Controls.Add(lblHonorIncome);
            gbxHonorarium.Controls.Add(txtHonorHours);
            gbxHonorarium.Controls.Add(lblHonorHours);
            gbxHonorarium.Controls.Add(txtHonorRate);
            gbxHonorarium.Controls.Add(lblHonorRate);
            gbxHonorarium.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbxHonorarium.Location = new Point(12, 701);
            gbxHonorarium.Name = "gbxHonorarium";
            gbxHonorarium.Size = new Size(706, 203);
            gbxHonorarium.TabIndex = 8;
            gbxHonorarium.TabStop = false;
            gbxHonorarium.Text = "HONORARIUM INCOME:";
            // 
            // txtHonorIncome
            // 
            txtHonorIncome.Location = new Point(299, 141);
            txtHonorIncome.Name = "txtHonorIncome";
            txtHonorIncome.ReadOnly = true;
            txtHonorIncome.Size = new Size(280, 39);
            txtHonorIncome.TabIndex = 7;
            // 
            // lblHonorIncome
            // 
            lblHonorIncome.AutoSize = true;
            lblHonorIncome.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 1, true);
            lblHonorIncome.Location = new Point(29, 144);
            lblHonorIncome.Name = "lblHonorIncome";
            lblHonorIncome.Size = new Size(199, 32);
            lblHonorIncome.TabIndex = 6;
            lblHonorIncome.Text = "Income / Cut Off:";
            // 
            // txtHonorHours
            // 
            txtHonorHours.Location = new Point(299, 96);
            txtHonorHours.Name = "txtHonorHours";
            txtHonorHours.Size = new Size(280, 39);
            txtHonorHours.TabIndex = 5;
            // 
            // lblHonorHours
            // 
            lblHonorHours.AutoSize = true;
            lblHonorHours.Font = new Font("Segoe UI", 9F);
            lblHonorHours.Location = new Point(29, 99);
            lblHonorHours.Name = "lblHonorHours";
            lblHonorHours.Size = new Size(256, 32);
            lblHonorHours.TabIndex = 4;
            lblHonorHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtHonorRate
            // 
            txtHonorRate.Location = new Point(299, 47);
            txtHonorRate.Name = "txtHonorRate";
            txtHonorRate.Size = new Size(280, 39);
            txtHonorRate.TabIndex = 3;
            // 
            // lblHonorRate
            // 
            lblHonorRate.AutoSize = true;
            lblHonorRate.Font = new Font("Segoe UI", 9F);
            lblHonorRate.Location = new Point(29, 50);
            lblHonorRate.Name = "lblHonorRate";
            lblHonorRate.Size = new Size(142, 32);
            lblHonorRate.TabIndex = 2;
            lblHonorRate.Text = "Rate / Hour:";
            // 
            // gbxOtherIncome
            // 
            gbxOtherIncome.Controls.Add(txtOtherIncome);
            gbxOtherIncome.Controls.Add(lblOtherIncome);
            gbxOtherIncome.Controls.Add(txtOtherHours);
            gbxOtherIncome.Controls.Add(lblOtherHours);
            gbxOtherIncome.Controls.Add(txtOtherRate);
            gbxOtherIncome.Controls.Add(lblOtherRate);
            gbxOtherIncome.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbxOtherIncome.Location = new Point(18, 910);
            gbxOtherIncome.Name = "gbxOtherIncome";
            gbxOtherIncome.Size = new Size(700, 203);
            gbxOtherIncome.TabIndex = 9;
            gbxOtherIncome.TabStop = false;
            gbxOtherIncome.Text = "OTHER INCOME:";
            // 
            // txtOtherIncome
            // 
            txtOtherIncome.Location = new Point(293, 140);
            txtOtherIncome.Name = "txtOtherIncome";
            txtOtherIncome.ReadOnly = true;
            txtOtherIncome.Size = new Size(280, 39);
            txtOtherIncome.TabIndex = 7;
            // 
            // lblOtherIncome
            // 
            lblOtherIncome.AutoSize = true;
            lblOtherIncome.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 1, true);
            lblOtherIncome.Location = new Point(23, 143);
            lblOtherIncome.Name = "lblOtherIncome";
            lblOtherIncome.Size = new Size(199, 32);
            lblOtherIncome.TabIndex = 6;
            lblOtherIncome.Text = "Income / Cut Off:";
            // 
            // txtOtherHours
            // 
            txtOtherHours.Location = new Point(293, 95);
            txtOtherHours.Name = "txtOtherHours";
            txtOtherHours.Size = new Size(280, 39);
            txtOtherHours.TabIndex = 5;
            // 
            // lblOtherHours
            // 
            lblOtherHours.AutoSize = true;
            lblOtherHours.Font = new Font("Segoe UI", 9F);
            lblOtherHours.Location = new Point(23, 98);
            lblOtherHours.Name = "lblOtherHours";
            lblOtherHours.Size = new Size(256, 32);
            lblOtherHours.TabIndex = 4;
            lblOtherHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtOtherRate
            // 
            txtOtherRate.Location = new Point(293, 46);
            txtOtherRate.Name = "txtOtherRate";
            txtOtherRate.Size = new Size(280, 39);
            txtOtherRate.TabIndex = 3;
            // 
            // lblOtherRate
            // 
            lblOtherRate.AutoSize = true;
            lblOtherRate.Font = new Font("Segoe UI", 9F);
            lblOtherRate.Location = new Point(23, 49);
            lblOtherRate.Name = "lblOtherRate";
            lblOtherRate.Size = new Size(142, 32);
            lblOtherRate.TabIndex = 2;
            lblOtherRate.Text = "Rate / Hour:";
            // 
            // gbxSummaryIncome
            // 
            gbxSummaryIncome.Controls.Add(txtNetIncome);
            gbxSummaryIncome.Controls.Add(txtGrossIncome);
            gbxSummaryIncome.Controls.Add(lblNetIncome);
            gbxSummaryIncome.Controls.Add(lblGrossIncome);
            gbxSummaryIncome.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbxSummaryIncome.Location = new Point(12, 1119);
            gbxSummaryIncome.Name = "gbxSummaryIncome";
            gbxSummaryIncome.Size = new Size(706, 163);
            gbxSummaryIncome.TabIndex = 10;
            gbxSummaryIncome.TabStop = false;
            gbxSummaryIncome.Text = "SUMMARY INCOME:";
            // 
            // txtNetIncome
            // 
            txtNetIncome.Location = new Point(299, 101);
            txtNetIncome.Name = "txtNetIncome";
            txtNetIncome.ReadOnly = true;
            txtNetIncome.Size = new Size(280, 39);
            txtNetIncome.TabIndex = 11;
            // 
            // txtGrossIncome
            // 
            txtGrossIncome.Location = new Point(299, 52);
            txtGrossIncome.Name = "txtGrossIncome";
            txtGrossIncome.ReadOnly = true;
            txtGrossIncome.Size = new Size(280, 39);
            txtGrossIncome.TabIndex = 9;
            // 
            // lblNetIncome
            // 
            lblNetIncome.AutoSize = true;
            lblNetIncome.Font = new Font("Segoe UI", 9F);
            lblNetIncome.Location = new Point(29, 104);
            lblNetIncome.Name = "lblNetIncome";
            lblNetIncome.Size = new Size(159, 32);
            lblNetIncome.TabIndex = 10;
            lblNetIncome.Text = "NET INCOME:";
            // 
            // lblGrossIncome
            // 
            lblGrossIncome.AutoSize = true;
            lblGrossIncome.Font = new Font("Segoe UI", 9F);
            lblGrossIncome.Location = new Point(29, 55);
            lblGrossIncome.Name = "lblGrossIncome";
            lblGrossIncome.Size = new Size(190, 32);
            lblGrossIncome.TabIndex = 8;
            lblGrossIncome.Text = "GROSS INCOME:";
            // 
            // gbxRegDeduc
            // 
            gbxRegDeduc.Controls.Add(txtIncomeTaxContri);
            gbxRegDeduc.Controls.Add(lblIncomeTaxContri);
            gbxRegDeduc.Controls.Add(txtPagibigContri);
            gbxRegDeduc.Controls.Add(lblPagibigContri);
            gbxRegDeduc.Controls.Add(txtPhilHealthContri);
            gbxRegDeduc.Controls.Add(lblPhilHealthContri);
            gbxRegDeduc.Controls.Add(txtSSSContri);
            gbxRegDeduc.Controls.Add(lblSSSContri);
            gbxRegDeduc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbxRegDeduc.Location = new Point(740, 492);
            gbxRegDeduc.Name = "gbxRegDeduc";
            gbxRegDeduc.Size = new Size(706, 245);
            gbxRegDeduc.TabIndex = 8;
            gbxRegDeduc.TabStop = false;
            gbxRegDeduc.Text = "REGULAR DEDUCTIONS:";
            // 
            // txtIncomeTaxContri
            // 
            txtIncomeTaxContri.Location = new Point(311, 190);
            txtIncomeTaxContri.Name = "txtIncomeTaxContri";
            txtIncomeTaxContri.Size = new Size(280, 39);
            txtIncomeTaxContri.TabIndex = 9;
            // 
            // lblIncomeTaxContri
            // 
            lblIncomeTaxContri.AutoSize = true;
            lblIncomeTaxContri.Font = new Font("Segoe UI", 9F);
            lblIncomeTaxContri.Location = new Point(29, 193);
            lblIncomeTaxContri.Name = "lblIncomeTaxContri";
            lblIncomeTaxContri.Size = new Size(280, 32);
            lblIncomeTaxContri.TabIndex = 8;
            lblIncomeTaxContri.Text = "Income Tax Contribution:";
            // 
            // txtPagibigContri
            // 
            txtPagibigContri.Location = new Point(311, 141);
            txtPagibigContri.Name = "txtPagibigContri";
            txtPagibigContri.ReadOnly = true;
            txtPagibigContri.Size = new Size(280, 39);
            txtPagibigContri.TabIndex = 7;
            // 
            // lblPagibigContri
            // 
            lblPagibigContri.AutoSize = true;
            lblPagibigContri.Font = new Font("Segoe UI", 9F);
            lblPagibigContri.Location = new Point(29, 144);
            lblPagibigContri.Name = "lblPagibigContri";
            lblPagibigContri.Size = new Size(239, 32);
            lblPagibigContri.TabIndex = 6;
            lblPagibigContri.Text = "Pagibig Contribution:";
            // 
            // txtPhilHealthContri
            // 
            txtPhilHealthContri.Location = new Point(311, 96);
            txtPhilHealthContri.Name = "txtPhilHealthContri";
            txtPhilHealthContri.Size = new Size(280, 39);
            txtPhilHealthContri.TabIndex = 5;
            // 
            // lblPhilHealthContri
            // 
            lblPhilHealthContri.AutoSize = true;
            lblPhilHealthContri.Font = new Font("Segoe UI", 9F);
            lblPhilHealthContri.Location = new Point(29, 99);
            lblPhilHealthContri.Name = "lblPhilHealthContri";
            lblPhilHealthContri.Size = new Size(270, 32);
            lblPhilHealthContri.TabIndex = 4;
            lblPhilHealthContri.Text = "PhilHealth Contribution:";
            // 
            // txtSSSContri
            // 
            txtSSSContri.Location = new Point(311, 47);
            txtSSSContri.Name = "txtSSSContri";
            txtSSSContri.Size = new Size(280, 39);
            txtSSSContri.TabIndex = 3;
            // 
            // lblSSSContri
            // 
            lblSSSContri.AutoSize = true;
            lblSSSContri.Font = new Font("Segoe UI", 9F);
            lblSSSContri.Location = new Point(29, 50);
            lblSSSContri.Name = "lblSSSContri";
            lblSSSContri.Size = new Size(200, 32);
            lblSSSContri.TabIndex = 2;
            lblSSSContri.Text = "SSS Contribution:";
            // 
            // gbxOtherDeduc
            // 
            gbxOtherDeduc.Controls.Add(txtOtherLoans);
            gbxOtherDeduc.Controls.Add(lblOtherLoans);
            gbxOtherDeduc.Controls.Add(txtSalaryLoan);
            gbxOtherDeduc.Controls.Add(lblSalaryLoan);
            gbxOtherDeduc.Controls.Add(txtFacultyLoan);
            gbxOtherDeduc.Controls.Add(lblFacultyLoan);
            gbxOtherDeduc.Controls.Add(txtFacultySavings);
            gbxOtherDeduc.Controls.Add(lblFacultySavings);
            gbxOtherDeduc.Controls.Add(txtPagibigLoan);
            gbxOtherDeduc.Controls.Add(lblPagibigLoan);
            gbxOtherDeduc.Controls.Add(txtSSSLoan);
            gbxOtherDeduc.Controls.Add(lblSSSLoan);
            gbxOtherDeduc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbxOtherDeduc.Location = new Point(740, 748);
            gbxOtherDeduc.Name = "gbxOtherDeduc";
            gbxOtherDeduc.Size = new Size(706, 341);
            gbxOtherDeduc.TabIndex = 10;
            gbxOtherDeduc.TabStop = false;
            gbxOtherDeduc.Text = "OTHER DEDCUTIONS:";
            // 
            // txtOtherLoans
            // 
            txtOtherLoans.Location = new Point(311, 288);
            txtOtherLoans.Name = "txtOtherLoans";
            txtOtherLoans.Size = new Size(280, 39);
            txtOtherLoans.TabIndex = 13;
            // 
            // lblOtherLoans
            // 
            lblOtherLoans.AutoSize = true;
            lblOtherLoans.Font = new Font("Segoe UI", 9F);
            lblOtherLoans.Location = new Point(29, 291);
            lblOtherLoans.Name = "lblOtherLoans";
            lblOtherLoans.Size = new Size(148, 32);
            lblOtherLoans.TabIndex = 12;
            lblOtherLoans.Text = "Other Loans:";
            // 
            // txtSalaryLoan
            // 
            txtSalaryLoan.Location = new Point(311, 239);
            txtSalaryLoan.Name = "txtSalaryLoan";
            txtSalaryLoan.Size = new Size(280, 39);
            txtSalaryLoan.TabIndex = 11;
            // 
            // lblSalaryLoan
            // 
            lblSalaryLoan.AutoSize = true;
            lblSalaryLoan.Font = new Font("Segoe UI", 9F);
            lblSalaryLoan.Location = new Point(29, 242);
            lblSalaryLoan.Name = "lblSalaryLoan";
            lblSalaryLoan.Size = new Size(140, 32);
            lblSalaryLoan.TabIndex = 10;
            lblSalaryLoan.Text = "Salary Loan:";
            // 
            // txtFacultyLoan
            // 
            txtFacultyLoan.Location = new Point(311, 190);
            txtFacultyLoan.Name = "txtFacultyLoan";
            txtFacultyLoan.Size = new Size(280, 39);
            txtFacultyLoan.TabIndex = 9;
            // 
            // lblFacultyLoan
            // 
            lblFacultyLoan.AutoSize = true;
            lblFacultyLoan.Font = new Font("Segoe UI", 9F);
            lblFacultyLoan.Location = new Point(29, 193);
            lblFacultyLoan.Name = "lblFacultyLoan";
            lblFacultyLoan.Size = new Size(239, 32);
            lblFacultyLoan.TabIndex = 8;
            lblFacultyLoan.Text = "Faculty Savings Loan:";
            // 
            // txtFacultySavings
            // 
            txtFacultySavings.Location = new Point(311, 141);
            txtFacultySavings.Name = "txtFacultySavings";
            txtFacultySavings.Size = new Size(280, 39);
            txtFacultySavings.TabIndex = 7;
            // 
            // lblFacultySavings
            // 
            lblFacultySavings.AutoSize = true;
            lblFacultySavings.Font = new Font("Segoe UI", 9F);
            lblFacultySavings.Location = new Point(29, 144);
            lblFacultySavings.Name = "lblFacultySavings";
            lblFacultySavings.Size = new Size(260, 32);
            lblFacultySavings.TabIndex = 6;
            lblFacultySavings.Text = "Faculty Saving Deposit:";
            // 
            // txtPagibigLoan
            // 
            txtPagibigLoan.Location = new Point(311, 96);
            txtPagibigLoan.Name = "txtPagibigLoan";
            txtPagibigLoan.Size = new Size(280, 39);
            txtPagibigLoan.TabIndex = 5;
            // 
            // lblPagibigLoan
            // 
            lblPagibigLoan.AutoSize = true;
            lblPagibigLoan.Font = new Font("Segoe UI", 9F);
            lblPagibigLoan.Location = new Point(29, 99);
            lblPagibigLoan.Name = "lblPagibigLoan";
            lblPagibigLoan.Size = new Size(155, 32);
            lblPagibigLoan.TabIndex = 4;
            lblPagibigLoan.Text = "Pagibig Loan:";
            // 
            // txtSSSLoan
            // 
            txtSSSLoan.Location = new Point(311, 47);
            txtSSSLoan.Name = "txtSSSLoan";
            txtSSSLoan.Size = new Size(280, 39);
            txtSSSLoan.TabIndex = 3;
            // 
            // lblSSSLoan
            // 
            lblSSSLoan.AutoSize = true;
            lblSSSLoan.Font = new Font("Segoe UI", 9F);
            lblSSSLoan.Location = new Point(29, 50);
            lblSSSLoan.Name = "lblSSSLoan";
            lblSSSLoan.Size = new Size(116, 32);
            lblSSSLoan.TabIndex = 2;
            lblSSSLoan.Text = "SSS Loan:";
            // 
            // gbxDeducSum
            // 
            gbxDeducSum.Controls.Add(txtTotalDeduc);
            gbxDeducSum.Controls.Add(lblTotalDeduc);
            gbxDeducSum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbxDeducSum.Location = new Point(740, 1105);
            gbxDeducSum.Name = "gbxDeducSum";
            gbxDeducSum.Size = new Size(706, 105);
            gbxDeducSum.TabIndex = 11;
            gbxDeducSum.TabStop = false;
            gbxDeducSum.Text = "DEDUCTION SUMMARY:";
            // 
            // txtTotalDeduc
            // 
            txtTotalDeduc.Location = new Point(311, 42);
            txtTotalDeduc.Name = "txtTotalDeduc";
            txtTotalDeduc.ReadOnly = true;
            txtTotalDeduc.Size = new Size(280, 39);
            txtTotalDeduc.TabIndex = 15;
            // 
            // lblTotalDeduc
            // 
            lblTotalDeduc.AutoSize = true;
            lblTotalDeduc.Font = new Font("Segoe UI", 9F);
            lblTotalDeduc.Location = new Point(29, 45);
            lblTotalDeduc.Name = "lblTotalDeduc";
            lblTotalDeduc.Size = new Size(198, 32);
            lblTotalDeduc.TabIndex = 14;
            lblTotalDeduc.Text = "Total Deductions:";
            // 
            // btnGross
            // 
            btnGross.Location = new Point(740, 1236);
            btnGross.Name = "btnGross";
            btnGross.Size = new Size(210, 46);
            btnGross.TabIndex = 12;
            btnGross.Text = "GROSS INCOME";
            btnGross.UseVisualStyleBackColor = true;
            btnGross.Click += btnGross_Click;
            // 
            // btnNet
            // 
            btnNet.Location = new Point(956, 1236);
            btnNet.Name = "btnNet";
            btnNet.Size = new Size(171, 46);
            btnNet.TabIndex = 13;
            btnNet.Text = "NET INCOME";
            btnNet.UseVisualStyleBackColor = true;
            btnNet.Click += btnNet_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(1133, 1236);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 46);
            btnSave.TabIndex = 14;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(1229, 1236);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(124, 46);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(1359, 1236);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(102, 46);
            btnNew.TabIndex = 16;
            btnNew.Text = "NEW";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1475, 1368);
            Controls.Add(btnNew);
            Controls.Add(btnUpdate);
            Controls.Add(btnSave);
            Controls.Add(btnNet);
            Controls.Add(btnGross);
            Controls.Add(gbxDeducSum);
            Controls.Add(gbxOtherDeduc);
            Controls.Add(gbxRegDeduc);
            Controls.Add(gbxSummaryIncome);
            Controls.Add(gbxOtherIncome);
            Controls.Add(gbxHonorarium);
            Controls.Add(gbxBasicIncome);
            Controls.Add(gbxEmployee);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Payroll System";
            Load += Form1_Load;
            gbxEmployee.ResumeLayout(false);
            gbxEmployee.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            gbxBasicIncome.ResumeLayout(false);
            gbxBasicIncome.PerformLayout();
            gbxHonorarium.ResumeLayout(false);
            gbxHonorarium.PerformLayout();
            gbxOtherIncome.ResumeLayout(false);
            gbxOtherIncome.PerformLayout();
            gbxSummaryIncome.ResumeLayout(false);
            gbxSummaryIncome.PerformLayout();
            gbxRegDeduc.ResumeLayout(false);
            gbxRegDeduc.PerformLayout();
            gbxOtherDeduc.ResumeLayout(false);
            gbxOtherDeduc.PerformLayout();
            gbxDeducSum.ResumeLayout(false);
            gbxDeducSum.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox gbxEmployee;
        private PictureBox pictureBox1;
        private Label lblEmploNum;
        private TextBox txtEmploNum;
        private TextBox txtDept;
        private Label lblDept;
        private TextBox txtBasicHours;
        private Label lblBasicHours;
        private TextBox txtBasicRate;
        private Label lblBasicRate;
        private TextBox txtBasicIncome;
        private Label lblBasicIncome;
        private GroupBox gbxHonorarium;
        private TextBox txtHonorIncome;
        private Label lblHonorIncome;
        private TextBox txtHonorHours;
        private Label lblHonorHours;
        private TextBox txtHonorRate;
        private Label lblHonorRate;
        private GroupBox gbxOtherIncome;
        private TextBox txtOtherIncome;
        private Label lblOtherIncome;
        private TextBox txtOtherHours;
        private Label lblOtherHours;
        private TextBox txtOtherRate;
        private Label lblOtherRate;
        private GroupBox gbxSummaryIncome;
        private TextBox txtNetIncome;
        private TextBox txtGrossIncome;
        private Label lblNetIncome;
        private Label lblGrossIncome;
        private TextBox txtCivilStat;
        private Label lblCivilStat;
        private TextBox txtSurname;
        private Label lblSurname;
        private TextBox txtMidName;
        private Label lblMidName;
        private TextBox txtFirstName;
        private Label lblFirstName;
        private TextBox txtPaydate;
        private Label lblPaydate;
        private TextBox txtQDS;
        private Label lblQDS;
        private TextBox txtDesignation;
        private Label lblDesignation;
        private TextBox txtEmploStatus;
        private Label lblEmploStatus;
        private GroupBox gbxRegDeduc;
        private TextBox txtPagibigContri;
        private Label lblPagibigContri;
        private TextBox txtPhilHealthContri;
        private Label lblPhilHealthContri;
        private TextBox txtSSSContri;
        private Label lblSSSContri;
        private TextBox txtIncomeTaxContri;
        private Label lblIncomeTaxContri;
        private GroupBox gbxOtherDeduc;
        private TextBox txtFacultyLoan;
        private Label lblFacultyLoan;
        private TextBox txtFacultySavings;
        private Label lblFacultySavings;
        private TextBox txtPagibigLoan;
        private Label lblPagibigLoan;
        private TextBox txtSSSLoan;
        private Label lblSSSLoan;
        private TextBox txtOtherLoans;
        private Label lblOtherLoans;
        private TextBox txtSalaryLoan;
        private Label lblSalaryLoan;
        private GroupBox gbxDeducSum;
        private TextBox txtTotalDeduc;
        private Label lblTotalDeduc;
        private Button btnGross;
        private Button btnNet;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnNew;
        private GroupBox gbxBasicIncome;
    }
}
