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
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(794, 15);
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
            gbxEmployee.Location = new Point(6, 36);
            gbxEmployee.Margin = new Padding(2, 1, 2, 1);
            gbxEmployee.Name = "gbxEmployee";
            gbxEmployee.Padding = new Padding(2, 1, 2, 1);
            gbxEmployee.Size = new Size(772, 192);
            gbxEmployee.TabIndex = 1;
            gbxEmployee.TabStop = false;
            gbxEmployee.Text = "EMPLOYEE BASIC INFO:";
            // 
            // txtDesignation
            // 
            txtDesignation.Location = new Point(559, 168);
            txtDesignation.Margin = new Padding(2, 1, 2, 1);
            txtDesignation.Name = "txtDesignation";
            txtDesignation.Size = new Size(153, 23);
            txtDesignation.TabIndex = 21;
            // 
            // lblDesignation
            // 
            lblDesignation.AutoSize = true;
            lblDesignation.Font = new Font("Segoe UI", 9F);
            lblDesignation.Location = new Point(408, 168);
            lblDesignation.Margin = new Padding(2, 0, 2, 0);
            lblDesignation.Name = "lblDesignation";
            lblDesignation.Size = new Size(73, 15);
            lblDesignation.TabIndex = 20;
            lblDesignation.Text = "Designation:";
            // 
            // txtEmploStatus
            // 
            txtEmploStatus.Location = new Point(559, 147);
            txtEmploStatus.Margin = new Padding(2, 1, 2, 1);
            txtEmploStatus.Name = "txtEmploStatus";
            txtEmploStatus.Size = new Size(153, 23);
            txtEmploStatus.TabIndex = 19;
            // 
            // lblEmploStatus
            // 
            lblEmploStatus.AutoSize = true;
            lblEmploStatus.Font = new Font("Segoe UI", 9F);
            lblEmploStatus.Location = new Point(408, 147);
            lblEmploStatus.Margin = new Padding(2, 0, 2, 0);
            lblEmploStatus.Name = "lblEmploStatus";
            lblEmploStatus.Size = new Size(97, 15);
            lblEmploStatus.TabIndex = 18;
            lblEmploStatus.Text = "Employee Status:";
            // 
            // txtPaydate
            // 
            txtPaydate.Location = new Point(559, 126);
            txtPaydate.Margin = new Padding(2, 1, 2, 1);
            txtPaydate.Name = "txtPaydate";
            txtPaydate.Size = new Size(153, 23);
            txtPaydate.TabIndex = 17;
            // 
            // lblPaydate
            // 
            lblPaydate.AutoSize = true;
            lblPaydate.Font = new Font("Segoe UI", 9F);
            lblPaydate.Location = new Point(408, 124);
            lblPaydate.Margin = new Padding(2, 0, 2, 0);
            lblPaydate.Name = "lblPaydate";
            lblPaydate.Size = new Size(52, 15);
            lblPaydate.TabIndex = 16;
            lblPaydate.Text = "Paydate:";
            // 
            // txtQDS
            // 
            txtQDS.Location = new Point(559, 105);
            txtQDS.Margin = new Padding(2, 1, 2, 1);
            txtQDS.Name = "txtQDS";
            txtQDS.Size = new Size(153, 23);
            txtQDS.TabIndex = 15;
            // 
            // lblQDS
            // 
            lblQDS.AutoSize = true;
            lblQDS.Font = new Font("Segoe UI", 9F);
            lblQDS.ImageAlign = ContentAlignment.BottomLeft;
            lblQDS.Location = new Point(359, 103);
            lblQDS.Margin = new Padding(2, 0, 2, 0);
            lblQDS.Name = "lblQDS";
            lblQDS.Size = new Size(154, 15);
            lblQDS.TabIndex = 14;
            lblQDS.Text = "Qualified Dependent Status:";
            // 
            // txtCivilStat
            // 
            txtCivilStat.Location = new Point(559, 81);
            txtCivilStat.Margin = new Padding(2, 1, 2, 1);
            txtCivilStat.Name = "txtCivilStat";
            txtCivilStat.Size = new Size(153, 23);
            txtCivilStat.TabIndex = 13;
            // 
            // lblCivilStat
            // 
            lblCivilStat.AutoSize = true;
            lblCivilStat.Font = new Font("Segoe UI", 9F);
            lblCivilStat.Location = new Point(408, 81);
            lblCivilStat.Margin = new Padding(2, 0, 2, 0);
            lblCivilStat.Name = "lblCivilStat";
            lblCivilStat.Size = new Size(68, 15);
            lblCivilStat.TabIndex = 12;
            lblCivilStat.Text = "Civil Status:";
            lblCivilStat.Click += lblCivilStat_Click;
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(559, 60);
            txtSurname.Margin = new Padding(2, 1, 2, 1);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(153, 23);
            txtSurname.TabIndex = 11;
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Font = new Font("Segoe UI", 9F);
            lblSurname.Location = new Point(408, 60);
            lblSurname.Margin = new Padding(2, 0, 2, 0);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(57, 15);
            lblSurname.TabIndex = 10;
            lblSurname.Text = "Surname:";
            // 
            // txtMidName
            // 
            txtMidName.Location = new Point(559, 39);
            txtMidName.Margin = new Padding(2, 1, 2, 1);
            txtMidName.Name = "txtMidName";
            txtMidName.Size = new Size(153, 23);
            txtMidName.TabIndex = 9;
            // 
            // lblMidName
            // 
            lblMidName.AutoSize = true;
            lblMidName.Font = new Font("Segoe UI", 9F);
            lblMidName.Location = new Point(408, 39);
            lblMidName.Margin = new Padding(2, 0, 2, 0);
            lblMidName.Name = "lblMidName";
            lblMidName.Size = new Size(82, 15);
            lblMidName.TabIndex = 8;
            lblMidName.Text = "Middle Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(559, 18);
            txtFirstName.Margin = new Padding(2, 1, 2, 1);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(153, 23);
            txtFirstName.TabIndex = 7;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9F);
            lblFirstName.Location = new Point(408, 18);
            lblFirstName.Margin = new Padding(2, 0, 2, 0);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(64, 15);
            lblFirstName.TabIndex = 6;
            lblFirstName.Text = "FirstName:";
            // 
            // txtDept
            // 
            txtDept.Location = new Point(161, 165);
            txtDept.Margin = new Padding(2, 1, 2, 1);
            txtDept.Name = "txtDept";
            txtDept.Size = new Size(153, 23);
            txtDept.TabIndex = 5;
            // 
            // lblDept
            // 
            lblDept.AutoSize = true;
            lblDept.Font = new Font("Segoe UI", 9F);
            lblDept.Location = new Point(16, 166);
            lblDept.Margin = new Padding(2, 0, 2, 0);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(73, 15);
            lblDept.TabIndex = 4;
            lblDept.Text = "Department:";
            // 
            // txtEmploNum
            // 
            txtEmploNum.Location = new Point(161, 144);
            txtEmploNum.Margin = new Padding(2, 1, 2, 1);
            txtEmploNum.Name = "txtEmploNum";
            txtEmploNum.Size = new Size(153, 23);
            txtEmploNum.TabIndex = 3;
            // 
            // lblEmploNum
            // 
            lblEmploNum.AutoSize = true;
            lblEmploNum.Font = new Font("Segoe UI", 9F);
            lblEmploNum.Location = new Point(16, 145);
            lblEmploNum.Margin = new Padding(2, 0, 2, 0);
            lblEmploNum.Name = "lblEmploNum";
            lblEmploNum.Size = new Size(109, 15);
            lblEmploNum.TabIndex = 2;
            lblEmploNum.Text = "Employee Number:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(41, 18);
            pictureBox1.Margin = new Padding(2, 1, 2, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(135, 117);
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
            gbxBasicIncome.Location = new Point(6, 231);
            gbxBasicIncome.Margin = new Padding(2, 1, 2, 1);
            gbxBasicIncome.Name = "gbxBasicIncome";
            gbxBasicIncome.Padding = new Padding(2, 1, 2, 1);
            gbxBasicIncome.Size = new Size(380, 95);
            gbxBasicIncome.TabIndex = 6;
            gbxBasicIncome.TabStop = false;
            gbxBasicIncome.Text = "BASIC INCOME:";
            // 
            // txtBasicIncome
            // 
            txtBasicIncome.Location = new Point(161, 66);
            txtBasicIncome.Margin = new Padding(2, 1, 2, 1);
            txtBasicIncome.Name = "txtBasicIncome";
            txtBasicIncome.ReadOnly = true;
            txtBasicIncome.Size = new Size(153, 23);
            txtBasicIncome.TabIndex = 7;
            // 
            // lblBasicIncome
            // 
            lblBasicIncome.AutoSize = true;
            lblBasicIncome.Font = new Font("Segoe UI", 9F);
            lblBasicIncome.Location = new Point(16, 68);
            lblBasicIncome.Margin = new Padding(2, 0, 2, 0);
            lblBasicIncome.Name = "lblBasicIncome";
            lblBasicIncome.Size = new Size(100, 15);
            lblBasicIncome.TabIndex = 6;
            lblBasicIncome.Text = "Income / Cut Off:";
            // 
            // txtBasicHours
            // 
            txtBasicHours.Location = new Point(161, 45);
            txtBasicHours.Margin = new Padding(2, 1, 2, 1);
            txtBasicHours.Name = "txtBasicHours";
            txtBasicHours.Size = new Size(153, 23);
            txtBasicHours.TabIndex = 5;
            // 
            // lblBasicHours
            // 
            lblBasicHours.AutoSize = true;
            lblBasicHours.Font = new Font("Segoe UI", 9F);
            lblBasicHours.Location = new Point(16, 46);
            lblBasicHours.Margin = new Padding(2, 0, 2, 0);
            lblBasicHours.Name = "lblBasicHours";
            lblBasicHours.Size = new Size(128, 15);
            lblBasicHours.TabIndex = 4;
            lblBasicHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtBasicRate
            // 
            txtBasicRate.Location = new Point(161, 22);
            txtBasicRate.Margin = new Padding(2, 1, 2, 1);
            txtBasicRate.Name = "txtBasicRate";
            txtBasicRate.Size = new Size(153, 23);
            txtBasicRate.TabIndex = 3;
            // 
            // lblBasicRate
            // 
            lblBasicRate.AutoSize = true;
            lblBasicRate.Font = new Font("Segoe UI", 9F);
            lblBasicRate.Location = new Point(16, 23);
            lblBasicRate.Margin = new Padding(2, 0, 2, 0);
            lblBasicRate.Name = "lblBasicRate";
            lblBasicRate.Size = new Size(71, 15);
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
            gbxHonorarium.Location = new Point(6, 329);
            gbxHonorarium.Margin = new Padding(2, 1, 2, 1);
            gbxHonorarium.Name = "gbxHonorarium";
            gbxHonorarium.Padding = new Padding(2, 1, 2, 1);
            gbxHonorarium.Size = new Size(380, 95);
            gbxHonorarium.TabIndex = 8;
            gbxHonorarium.TabStop = false;
            gbxHonorarium.Text = "HONORARIUM INCOME:";
            // 
            // txtHonorIncome
            // 
            txtHonorIncome.Location = new Point(161, 66);
            txtHonorIncome.Margin = new Padding(2, 1, 2, 1);
            txtHonorIncome.Name = "txtHonorIncome";
            txtHonorIncome.ReadOnly = true;
            txtHonorIncome.Size = new Size(153, 23);
            txtHonorIncome.TabIndex = 7;
            // 
            // lblHonorIncome
            // 
            lblHonorIncome.AutoSize = true;
            lblHonorIncome.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 1, true);
            lblHonorIncome.Location = new Point(16, 68);
            lblHonorIncome.Margin = new Padding(2, 0, 2, 0);
            lblHonorIncome.Name = "lblHonorIncome";
            lblHonorIncome.Size = new Size(100, 15);
            lblHonorIncome.TabIndex = 6;
            lblHonorIncome.Text = "Income / Cut Off:";
            // 
            // txtHonorHours
            // 
            txtHonorHours.Location = new Point(161, 45);
            txtHonorHours.Margin = new Padding(2, 1, 2, 1);
            txtHonorHours.Name = "txtHonorHours";
            txtHonorHours.Size = new Size(153, 23);
            txtHonorHours.TabIndex = 5;
            // 
            // lblHonorHours
            // 
            lblHonorHours.AutoSize = true;
            lblHonorHours.Font = new Font("Segoe UI", 9F);
            lblHonorHours.Location = new Point(16, 46);
            lblHonorHours.Margin = new Padding(2, 0, 2, 0);
            lblHonorHours.Name = "lblHonorHours";
            lblHonorHours.Size = new Size(128, 15);
            lblHonorHours.TabIndex = 4;
            lblHonorHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtHonorRate
            // 
            txtHonorRate.Location = new Point(161, 22);
            txtHonorRate.Margin = new Padding(2, 1, 2, 1);
            txtHonorRate.Name = "txtHonorRate";
            txtHonorRate.Size = new Size(153, 23);
            txtHonorRate.TabIndex = 3;
            // 
            // lblHonorRate
            // 
            lblHonorRate.AutoSize = true;
            lblHonorRate.Font = new Font("Segoe UI", 9F);
            lblHonorRate.Location = new Point(16, 23);
            lblHonorRate.Margin = new Padding(2, 0, 2, 0);
            lblHonorRate.Name = "lblHonorRate";
            lblHonorRate.Size = new Size(71, 15);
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
            gbxOtherIncome.Location = new Point(10, 427);
            gbxOtherIncome.Margin = new Padding(2, 1, 2, 1);
            gbxOtherIncome.Name = "gbxOtherIncome";
            gbxOtherIncome.Padding = new Padding(2, 1, 2, 1);
            gbxOtherIncome.Size = new Size(377, 95);
            gbxOtherIncome.TabIndex = 9;
            gbxOtherIncome.TabStop = false;
            gbxOtherIncome.Text = "OTHER INCOME:";
            // 
            // txtOtherIncome
            // 
            txtOtherIncome.Location = new Point(158, 66);
            txtOtherIncome.Margin = new Padding(2, 1, 2, 1);
            txtOtherIncome.Name = "txtOtherIncome";
            txtOtherIncome.ReadOnly = true;
            txtOtherIncome.Size = new Size(153, 23);
            txtOtherIncome.TabIndex = 7;
            // 
            // lblOtherIncome
            // 
            lblOtherIncome.AutoSize = true;
            lblOtherIncome.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 1, true);
            lblOtherIncome.Location = new Point(12, 67);
            lblOtherIncome.Margin = new Padding(2, 0, 2, 0);
            lblOtherIncome.Name = "lblOtherIncome";
            lblOtherIncome.Size = new Size(100, 15);
            lblOtherIncome.TabIndex = 6;
            lblOtherIncome.Text = "Income / Cut Off:";
            // 
            // txtOtherHours
            // 
            txtOtherHours.Location = new Point(158, 45);
            txtOtherHours.Margin = new Padding(2, 1, 2, 1);
            txtOtherHours.Name = "txtOtherHours";
            txtOtherHours.Size = new Size(153, 23);
            txtOtherHours.TabIndex = 5;
            // 
            // lblOtherHours
            // 
            lblOtherHours.AutoSize = true;
            lblOtherHours.Font = new Font("Segoe UI", 9F);
            lblOtherHours.Location = new Point(12, 46);
            lblOtherHours.Margin = new Padding(2, 0, 2, 0);
            lblOtherHours.Name = "lblOtherHours";
            lblOtherHours.Size = new Size(128, 15);
            lblOtherHours.TabIndex = 4;
            lblOtherHours.Text = "No. of Hours / Cut Off:";
            // 
            // txtOtherRate
            // 
            txtOtherRate.Location = new Point(158, 22);
            txtOtherRate.Margin = new Padding(2, 1, 2, 1);
            txtOtherRate.Name = "txtOtherRate";
            txtOtherRate.Size = new Size(153, 23);
            txtOtherRate.TabIndex = 3;
            // 
            // lblOtherRate
            // 
            lblOtherRate.AutoSize = true;
            lblOtherRate.Font = new Font("Segoe UI", 9F);
            lblOtherRate.Location = new Point(12, 23);
            lblOtherRate.Margin = new Padding(2, 0, 2, 0);
            lblOtherRate.Name = "lblOtherRate";
            lblOtherRate.Size = new Size(71, 15);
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
            gbxSummaryIncome.Location = new Point(6, 525);
            gbxSummaryIncome.Margin = new Padding(2, 1, 2, 1);
            gbxSummaryIncome.Name = "gbxSummaryIncome";
            gbxSummaryIncome.Padding = new Padding(2, 1, 2, 1);
            gbxSummaryIncome.Size = new Size(380, 76);
            gbxSummaryIncome.TabIndex = 10;
            gbxSummaryIncome.TabStop = false;
            gbxSummaryIncome.Text = "SUMMARY INCOME:";
            // 
            // txtNetIncome
            // 
            txtNetIncome.Location = new Point(161, 47);
            txtNetIncome.Margin = new Padding(2, 1, 2, 1);
            txtNetIncome.Name = "txtNetIncome";
            txtNetIncome.ReadOnly = true;
            txtNetIncome.Size = new Size(153, 23);
            txtNetIncome.TabIndex = 11;
            // 
            // txtGrossIncome
            // 
            txtGrossIncome.Location = new Point(161, 24);
            txtGrossIncome.Margin = new Padding(2, 1, 2, 1);
            txtGrossIncome.Name = "txtGrossIncome";
            txtGrossIncome.ReadOnly = true;
            txtGrossIncome.Size = new Size(153, 23);
            txtGrossIncome.TabIndex = 9;
            // 
            // lblNetIncome
            // 
            lblNetIncome.AutoSize = true;
            lblNetIncome.Font = new Font("Segoe UI", 9F);
            lblNetIncome.Location = new Point(16, 49);
            lblNetIncome.Margin = new Padding(2, 0, 2, 0);
            lblNetIncome.Name = "lblNetIncome";
            lblNetIncome.Size = new Size(80, 15);
            lblNetIncome.TabIndex = 10;
            lblNetIncome.Text = "NET INCOME:";
            // 
            // lblGrossIncome
            // 
            lblGrossIncome.AutoSize = true;
            lblGrossIncome.Font = new Font("Segoe UI", 9F);
            lblGrossIncome.Location = new Point(16, 26);
            lblGrossIncome.Margin = new Padding(2, 0, 2, 0);
            lblGrossIncome.Name = "lblGrossIncome";
            lblGrossIncome.Size = new Size(95, 15);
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
            gbxRegDeduc.Location = new Point(398, 231);
            gbxRegDeduc.Margin = new Padding(2, 1, 2, 1);
            gbxRegDeduc.Name = "gbxRegDeduc";
            gbxRegDeduc.Padding = new Padding(2, 1, 2, 1);
            gbxRegDeduc.Size = new Size(380, 115);
            gbxRegDeduc.TabIndex = 8;
            gbxRegDeduc.TabStop = false;
            gbxRegDeduc.Text = "REGULAR DEDUCTIONS:";
            // 
            // txtIncomeTaxContri
            // 
            txtIncomeTaxContri.Location = new Point(167, 89);
            txtIncomeTaxContri.Margin = new Padding(2, 1, 2, 1);
            txtIncomeTaxContri.Name = "txtIncomeTaxContri";
            txtIncomeTaxContri.Size = new Size(153, 23);
            txtIncomeTaxContri.TabIndex = 9;
            // 
            // lblIncomeTaxContri
            // 
            lblIncomeTaxContri.AutoSize = true;
            lblIncomeTaxContri.Font = new Font("Segoe UI", 9F);
            lblIncomeTaxContri.Location = new Point(16, 90);
            lblIncomeTaxContri.Margin = new Padding(2, 0, 2, 0);
            lblIncomeTaxContri.Name = "lblIncomeTaxContri";
            lblIncomeTaxContri.Size = new Size(141, 15);
            lblIncomeTaxContri.TabIndex = 8;
            lblIncomeTaxContri.Text = "Income Tax Contribution:";
            // 
            // txtPagibigContri
            // 
            txtPagibigContri.Location = new Point(167, 66);
            txtPagibigContri.Margin = new Padding(2, 1, 2, 1);
            txtPagibigContri.Name = "txtPagibigContri";
            txtPagibigContri.ReadOnly = true;
            txtPagibigContri.Size = new Size(153, 23);
            txtPagibigContri.TabIndex = 7;
            // 
            // lblPagibigContri
            // 
            lblPagibigContri.AutoSize = true;
            lblPagibigContri.Font = new Font("Segoe UI", 9F);
            lblPagibigContri.Location = new Point(16, 68);
            lblPagibigContri.Margin = new Padding(2, 0, 2, 0);
            lblPagibigContri.Name = "lblPagibigContri";
            lblPagibigContri.Size = new Size(121, 15);
            lblPagibigContri.TabIndex = 6;
            lblPagibigContri.Text = "Pagibig Contribution:";
            // 
            // txtPhilHealthContri
            // 
            txtPhilHealthContri.Location = new Point(167, 45);
            txtPhilHealthContri.Margin = new Padding(2, 1, 2, 1);
            txtPhilHealthContri.Name = "txtPhilHealthContri";
            txtPhilHealthContri.Size = new Size(153, 23);
            txtPhilHealthContri.TabIndex = 5;
            // 
            // lblPhilHealthContri
            // 
            lblPhilHealthContri.AutoSize = true;
            lblPhilHealthContri.Font = new Font("Segoe UI", 9F);
            lblPhilHealthContri.Location = new Point(16, 46);
            lblPhilHealthContri.Margin = new Padding(2, 0, 2, 0);
            lblPhilHealthContri.Name = "lblPhilHealthContri";
            lblPhilHealthContri.Size = new Size(136, 15);
            lblPhilHealthContri.TabIndex = 4;
            lblPhilHealthContri.Text = "PhilHealth Contribution:";
            // 
            // txtSSSContri
            // 
            txtSSSContri.Location = new Point(167, 22);
            txtSSSContri.Margin = new Padding(2, 1, 2, 1);
            txtSSSContri.Name = "txtSSSContri";
            txtSSSContri.Size = new Size(153, 23);
            txtSSSContri.TabIndex = 3;
            // 
            // lblSSSContri
            // 
            lblSSSContri.AutoSize = true;
            lblSSSContri.Font = new Font("Segoe UI", 9F);
            lblSSSContri.Location = new Point(16, 23);
            lblSSSContri.Margin = new Padding(2, 0, 2, 0);
            lblSSSContri.Name = "lblSSSContri";
            lblSSSContri.Size = new Size(99, 15);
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
            gbxOtherDeduc.Location = new Point(398, 351);
            gbxOtherDeduc.Margin = new Padding(2, 1, 2, 1);
            gbxOtherDeduc.Name = "gbxOtherDeduc";
            gbxOtherDeduc.Padding = new Padding(2, 1, 2, 1);
            gbxOtherDeduc.Size = new Size(380, 160);
            gbxOtherDeduc.TabIndex = 10;
            gbxOtherDeduc.TabStop = false;
            gbxOtherDeduc.Text = "OTHER DEDCUTIONS:";
            // 
            // txtOtherLoans
            // 
            txtOtherLoans.Location = new Point(167, 135);
            txtOtherLoans.Margin = new Padding(2, 1, 2, 1);
            txtOtherLoans.Name = "txtOtherLoans";
            txtOtherLoans.Size = new Size(153, 23);
            txtOtherLoans.TabIndex = 13;
            // 
            // lblOtherLoans
            // 
            lblOtherLoans.AutoSize = true;
            lblOtherLoans.Font = new Font("Segoe UI", 9F);
            lblOtherLoans.Location = new Point(16, 136);
            lblOtherLoans.Margin = new Padding(2, 0, 2, 0);
            lblOtherLoans.Name = "lblOtherLoans";
            lblOtherLoans.Size = new Size(74, 15);
            lblOtherLoans.TabIndex = 12;
            lblOtherLoans.Text = "Other Loans:";
            // 
            // txtSalaryLoan
            // 
            txtSalaryLoan.Location = new Point(167, 112);
            txtSalaryLoan.Margin = new Padding(2, 1, 2, 1);
            txtSalaryLoan.Name = "txtSalaryLoan";
            txtSalaryLoan.Size = new Size(153, 23);
            txtSalaryLoan.TabIndex = 11;
            // 
            // lblSalaryLoan
            // 
            lblSalaryLoan.AutoSize = true;
            lblSalaryLoan.Font = new Font("Segoe UI", 9F);
            lblSalaryLoan.Location = new Point(16, 113);
            lblSalaryLoan.Margin = new Padding(2, 0, 2, 0);
            lblSalaryLoan.Name = "lblSalaryLoan";
            lblSalaryLoan.Size = new Size(70, 15);
            lblSalaryLoan.TabIndex = 10;
            lblSalaryLoan.Text = "Salary Loan:";
            // 
            // txtFacultyLoan
            // 
            txtFacultyLoan.Location = new Point(167, 89);
            txtFacultyLoan.Margin = new Padding(2, 1, 2, 1);
            txtFacultyLoan.Name = "txtFacultyLoan";
            txtFacultyLoan.Size = new Size(153, 23);
            txtFacultyLoan.TabIndex = 9;
            // 
            // lblFacultyLoan
            // 
            lblFacultyLoan.AutoSize = true;
            lblFacultyLoan.Font = new Font("Segoe UI", 9F);
            lblFacultyLoan.Location = new Point(16, 90);
            lblFacultyLoan.Margin = new Padding(2, 0, 2, 0);
            lblFacultyLoan.Name = "lblFacultyLoan";
            lblFacultyLoan.Size = new Size(120, 15);
            lblFacultyLoan.TabIndex = 8;
            lblFacultyLoan.Text = "Faculty Savings Loan:";
            // 
            // txtFacultySavings
            // 
            txtFacultySavings.Location = new Point(167, 66);
            txtFacultySavings.Margin = new Padding(2, 1, 2, 1);
            txtFacultySavings.Name = "txtFacultySavings";
            txtFacultySavings.Size = new Size(153, 23);
            txtFacultySavings.TabIndex = 7;
            // 
            // lblFacultySavings
            // 
            lblFacultySavings.AutoSize = true;
            lblFacultySavings.Font = new Font("Segoe UI", 9F);
            lblFacultySavings.Location = new Point(16, 68);
            lblFacultySavings.Margin = new Padding(2, 0, 2, 0);
            lblFacultySavings.Name = "lblFacultySavings";
            lblFacultySavings.Size = new Size(129, 15);
            lblFacultySavings.TabIndex = 6;
            lblFacultySavings.Text = "Faculty Saving Deposit:";
            // 
            // txtPagibigLoan
            // 
            txtPagibigLoan.Location = new Point(167, 45);
            txtPagibigLoan.Margin = new Padding(2, 1, 2, 1);
            txtPagibigLoan.Name = "txtPagibigLoan";
            txtPagibigLoan.Size = new Size(153, 23);
            txtPagibigLoan.TabIndex = 5;
            // 
            // lblPagibigLoan
            // 
            lblPagibigLoan.AutoSize = true;
            lblPagibigLoan.Font = new Font("Segoe UI", 9F);
            lblPagibigLoan.Location = new Point(16, 46);
            lblPagibigLoan.Margin = new Padding(2, 0, 2, 0);
            lblPagibigLoan.Name = "lblPagibigLoan";
            lblPagibigLoan.Size = new Size(79, 15);
            lblPagibigLoan.TabIndex = 4;
            lblPagibigLoan.Text = "Pagibig Loan:";
            // 
            // txtSSSLoan
            // 
            txtSSSLoan.Location = new Point(167, 22);
            txtSSSLoan.Margin = new Padding(2, 1, 2, 1);
            txtSSSLoan.Name = "txtSSSLoan";
            txtSSSLoan.Size = new Size(153, 23);
            txtSSSLoan.TabIndex = 3;
            // 
            // lblSSSLoan
            // 
            lblSSSLoan.AutoSize = true;
            lblSSSLoan.Font = new Font("Segoe UI", 9F);
            lblSSSLoan.Location = new Point(16, 23);
            lblSSSLoan.Margin = new Padding(2, 0, 2, 0);
            lblSSSLoan.Name = "lblSSSLoan";
            lblSSSLoan.Size = new Size(57, 15);
            lblSSSLoan.TabIndex = 2;
            lblSSSLoan.Text = "SSS Loan:";
            // 
            // gbxDeducSum
            // 
            gbxDeducSum.Controls.Add(txtTotalDeduc);
            gbxDeducSum.Controls.Add(lblTotalDeduc);
            gbxDeducSum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            gbxDeducSum.Location = new Point(398, 518);
            gbxDeducSum.Margin = new Padding(2, 1, 2, 1);
            gbxDeducSum.Name = "gbxDeducSum";
            gbxDeducSum.Padding = new Padding(2, 1, 2, 1);
            gbxDeducSum.Size = new Size(380, 49);
            gbxDeducSum.TabIndex = 11;
            gbxDeducSum.TabStop = false;
            gbxDeducSum.Text = "DEDUCTION SUMMARY:";
            // 
            // txtTotalDeduc
            // 
            txtTotalDeduc.Location = new Point(167, 20);
            txtTotalDeduc.Margin = new Padding(2, 1, 2, 1);
            txtTotalDeduc.Name = "txtTotalDeduc";
            txtTotalDeduc.ReadOnly = true;
            txtTotalDeduc.Size = new Size(153, 23);
            txtTotalDeduc.TabIndex = 15;
            // 
            // lblTotalDeduc
            // 
            lblTotalDeduc.AutoSize = true;
            lblTotalDeduc.Font = new Font("Segoe UI", 9F);
            lblTotalDeduc.Location = new Point(16, 21);
            lblTotalDeduc.Margin = new Padding(2, 0, 2, 0);
            lblTotalDeduc.Name = "lblTotalDeduc";
            lblTotalDeduc.Size = new Size(98, 15);
            lblTotalDeduc.TabIndex = 14;
            lblTotalDeduc.Text = "Total Deductions:";
            // 
            // btnGross
            // 
            btnGross.Location = new Point(398, 579);
            btnGross.Margin = new Padding(2, 1, 2, 1);
            btnGross.Name = "btnGross";
            btnGross.Size = new Size(113, 22);
            btnGross.TabIndex = 12;
            btnGross.Text = "GROSS INCOME";
            btnGross.UseVisualStyleBackColor = true;
            btnGross.Click += btnGross_Click;
            // 
            // btnNet
            // 
            btnNet.Location = new Point(515, 579);
            btnNet.Margin = new Padding(2, 1, 2, 1);
            btnNet.Name = "btnNet";
            btnNet.Size = new Size(92, 22);
            btnNet.TabIndex = 13;
            btnNet.Text = "NET INCOME";
            btnNet.UseVisualStyleBackColor = true;
            btnNet.Click += btnNet_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(610, 579);
            btnSave.Margin = new Padding(2, 1, 2, 1);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(48, 22);
            btnSave.TabIndex = 14;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(662, 579);
            btnUpdate.Margin = new Padding(2, 1, 2, 1);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(67, 22);
            btnUpdate.TabIndex = 15;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnNew
            // 
            btnNew.Location = new Point(732, 579);
            btnNew.Margin = new Padding(2, 1, 2, 1);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(55, 22);
            btnNew.TabIndex = 16;
            btnNew.Text = "NEW";
            btnNew.UseVisualStyleBackColor = true;
            btnNew.Click += btnNew_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(794, 658);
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
            Margin = new Padding(2, 1, 2, 1);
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
