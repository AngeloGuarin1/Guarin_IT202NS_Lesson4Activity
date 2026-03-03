namespace Lesson4Activity
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.grpEmployeeInfo = new System.Windows.Forms.GroupBox();
            this.lblEmployeeNumber = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblMiddleName = new System.Windows.Forms.Label();
            this.lblSurname = new System.Windows.Forms.Label();
            this.lblCivilStatus = new System.Windows.Forms.Label();
            this.lblDesignation = new System.Windows.Forms.Label();
            this.txtEmployeeNumber = new System.Windows.Forms.TextBox();
            this.txtFirstname = new System.Windows.Forms.TextBox();
            this.txtMiddleName = new System.Windows.Forms.TextBox();
            this.txtSurname = new System.Windows.Forms.TextBox();
            this.txtCivilStatus = new System.Windows.Forms.TextBox();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.lblNumDependencies = new System.Windows.Forms.Label();
            this.txtNumDependencies = new System.Windows.Forms.TextBox();
            this.lblPaydate = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.lblEmployeeStatus = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtDepartment = new System.Windows.Forms.TextBox();
            this.lblDepartment = new System.Windows.Forms.Label();
            this.grpBasicPay = new System.Windows.Forms.GroupBox();
            this.lblRate = new System.Windows.Forms.Label();
            this.lblNumHours = new System.Windows.Forms.Label();
            this.lblIncome = new System.Windows.Forms.Label();
            this.txtRateBasic = new System.Windows.Forms.TextBox();
            this.txtHoursBasic = new System.Windows.Forms.TextBox();
            this.txtIncomePerCutoff = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtPagibig = new System.Windows.Forms.TextBox();
            this.txtPhilHealth = new System.Windows.Forms.TextBox();
            this.txtSSS = new System.Windows.Forms.TextBox();
            this.lblPagibigcontr = new System.Windows.Forms.Label();
            this.lblPHcontr = new System.Windows.Forms.Label();
            this.lblSSScontr = new System.Windows.Forms.Label();
            this.txtTax = new System.Windows.Forms.TextBox();
            this.lblTax = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtTotalHonorarium = new System.Windows.Forms.TextBox();
            this.txtHoursHonorarium = new System.Windows.Forms.TextBox();
            this.txtRateHonorarium = new System.Windows.Forms.TextBox();
            this.lblTotalHonor = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtTotalOtherIncome = new System.Windows.Forms.TextBox();
            this.txtHoursOther = new System.Windows.Forms.TextBox();
            this.txtRateOther = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtSSSLoan = new System.Windows.Forms.TextBox();
            this.lblFacultySavingsDeposit = new System.Windows.Forms.Label();
            this.lblPAGIBIGLoan = new System.Windows.Forms.Label();
            this.lblSSSloan = new System.Windows.Forms.Label();
            this.lblSalaryLoan = new System.Windows.Forms.Label();
            this.lblFacultySavingsLoan = new System.Windows.Forms.Label();
            this.cboOthers = new System.Windows.Forms.ComboBox();
            this.txtOtherAmount = new System.Windows.Forms.TextBox();
            this.lblOthers = new System.Windows.Forms.Label();
            this.txtPagibigLoan = new System.Windows.Forms.TextBox();
            this.txtFacultyDeposit = new System.Windows.Forms.TextBox();
            this.txtFacultyLoan = new System.Windows.Forms.TextBox();
            this.txtSalaryLoan = new System.Windows.Forms.TextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtNetIncome = new System.Windows.Forms.TextBox();
            this.txtGrossIncome = new System.Windows.Forms.TextBox();
            this.lblNet = new System.Windows.Forms.Label();
            this.lblGross = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.txtTotalDeductions = new System.Windows.Forms.TextBox();
            this.lblTotalDeductions = new System.Windows.Forms.Label();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnPrintPayslip = new System.Windows.Forms.Button();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.grpEmployeeInfo.SuspendLayout();
            this.grpBasicPay.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpEmployeeInfo
            // 
            this.grpEmployeeInfo.Controls.Add(this.lblDepartment);
            this.grpEmployeeInfo.Controls.Add(this.txtDepartment);
            this.grpEmployeeInfo.Controls.Add(this.textBox1);
            this.grpEmployeeInfo.Controls.Add(this.lblEmployeeStatus);
            this.grpEmployeeInfo.Controls.Add(this.dateTimePicker1);
            this.grpEmployeeInfo.Controls.Add(this.lblPaydate);
            this.grpEmployeeInfo.Controls.Add(this.txtNumDependencies);
            this.grpEmployeeInfo.Controls.Add(this.lblNumDependencies);
            this.grpEmployeeInfo.Controls.Add(this.txtDesignation);
            this.grpEmployeeInfo.Controls.Add(this.txtCivilStatus);
            this.grpEmployeeInfo.Controls.Add(this.txtSurname);
            this.grpEmployeeInfo.Controls.Add(this.txtMiddleName);
            this.grpEmployeeInfo.Controls.Add(this.txtFirstname);
            this.grpEmployeeInfo.Controls.Add(this.txtEmployeeNumber);
            this.grpEmployeeInfo.Controls.Add(this.lblDesignation);
            this.grpEmployeeInfo.Controls.Add(this.lblCivilStatus);
            this.grpEmployeeInfo.Controls.Add(this.lblSurname);
            this.grpEmployeeInfo.Controls.Add(this.lblMiddleName);
            this.grpEmployeeInfo.Controls.Add(this.lblFirstName);
            this.grpEmployeeInfo.Controls.Add(this.lblEmployeeNumber);
            this.grpEmployeeInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpEmployeeInfo.Location = new System.Drawing.Point(12, 12);
            this.grpEmployeeInfo.Name = "grpEmployeeInfo";
            this.grpEmployeeInfo.Size = new System.Drawing.Size(814, 195);
            this.grpEmployeeInfo.TabIndex = 0;
            this.grpEmployeeInfo.TabStop = false;
            this.grpEmployeeInfo.Text = "Employee Information";
            // 
            // lblEmployeeNumber
            // 
            this.lblEmployeeNumber.AutoSize = true;
            this.lblEmployeeNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployeeNumber.Location = new System.Drawing.Point(16, 29);
            this.lblEmployeeNumber.Name = "lblEmployeeNumber";
            this.lblEmployeeNumber.Size = new System.Drawing.Size(96, 13);
            this.lblEmployeeNumber.TabIndex = 0;
            this.lblEmployeeNumber.Text = "Employee Number:";
            this.lblEmployeeNumber.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(16, 55);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(55, 13);
            this.lblFirstName.TabIndex = 1;
            this.lblFirstName.Text = "Firstname:";
            // 
            // lblMiddleName
            // 
            this.lblMiddleName.AutoSize = true;
            this.lblMiddleName.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiddleName.Location = new System.Drawing.Point(16, 81);
            this.lblMiddleName.Name = "lblMiddleName";
            this.lblMiddleName.Size = new System.Drawing.Size(72, 13);
            this.lblMiddleName.TabIndex = 2;
            this.lblMiddleName.Text = "Middle Name:";
            // 
            // lblSurname
            // 
            this.lblSurname.AutoSize = true;
            this.lblSurname.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSurname.Location = new System.Drawing.Point(16, 107);
            this.lblSurname.Name = "lblSurname";
            this.lblSurname.Size = new System.Drawing.Size(52, 13);
            this.lblSurname.TabIndex = 3;
            this.lblSurname.Text = "Surname:";
            this.lblSurname.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblCivilStatus
            // 
            this.lblCivilStatus.AutoSize = true;
            this.lblCivilStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCivilStatus.Location = new System.Drawing.Point(16, 133);
            this.lblCivilStatus.Name = "lblCivilStatus";
            this.lblCivilStatus.Size = new System.Drawing.Size(62, 13);
            this.lblCivilStatus.TabIndex = 4;
            this.lblCivilStatus.Text = "Civil Status:";
            // 
            // lblDesignation
            // 
            this.lblDesignation.AutoSize = true;
            this.lblDesignation.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDesignation.Location = new System.Drawing.Point(16, 159);
            this.lblDesignation.Name = "lblDesignation";
            this.lblDesignation.Size = new System.Drawing.Size(66, 13);
            this.lblDesignation.TabIndex = 5;
            this.lblDesignation.Text = "Designation:";
            this.lblDesignation.Click += new System.EventHandler(this.lblDesignation_Click);
            // 
            // txtEmployeeNumber
            // 
            this.txtEmployeeNumber.Location = new System.Drawing.Point(138, 26);
            this.txtEmployeeNumber.Name = "txtEmployeeNumber";
            this.txtEmployeeNumber.Size = new System.Drawing.Size(173, 20);
            this.txtEmployeeNumber.TabIndex = 6;
            // 
            // txtFirstname
            // 
            this.txtFirstname.Location = new System.Drawing.Point(138, 52);
            this.txtFirstname.Name = "txtFirstname";
            this.txtFirstname.Size = new System.Drawing.Size(173, 20);
            this.txtFirstname.TabIndex = 7;
            // 
            // txtMiddleName
            // 
            this.txtMiddleName.Location = new System.Drawing.Point(138, 78);
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(173, 20);
            this.txtMiddleName.TabIndex = 8;
            // 
            // txtSurname
            // 
            this.txtSurname.Location = new System.Drawing.Point(138, 104);
            this.txtSurname.Name = "txtSurname";
            this.txtSurname.Size = new System.Drawing.Size(173, 20);
            this.txtSurname.TabIndex = 9;
            // 
            // txtCivilStatus
            // 
            this.txtCivilStatus.Location = new System.Drawing.Point(138, 130);
            this.txtCivilStatus.Name = "txtCivilStatus";
            this.txtCivilStatus.Size = new System.Drawing.Size(173, 20);
            this.txtCivilStatus.TabIndex = 10;
            // 
            // txtDesignation
            // 
            this.txtDesignation.Location = new System.Drawing.Point(138, 156);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(173, 20);
            this.txtDesignation.TabIndex = 11;
            // 
            // lblNumDependencies
            // 
            this.lblNumDependencies.AutoSize = true;
            this.lblNumDependencies.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumDependencies.Location = new System.Drawing.Point(384, 23);
            this.lblNumDependencies.Name = "lblNumDependencies";
            this.lblNumDependencies.Size = new System.Drawing.Size(68, 26);
            this.lblNumDependencies.TabIndex = 6;
            this.lblNumDependencies.Text = "Number of \r\nDependents:\r\n";
            // 
            // txtNumDependencies
            // 
            this.txtNumDependencies.Location = new System.Drawing.Point(483, 26);
            this.txtNumDependencies.Name = "txtNumDependencies";
            this.txtNumDependencies.Size = new System.Drawing.Size(158, 20);
            this.txtNumDependencies.TabIndex = 12;
            this.txtNumDependencies.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // lblPaydate
            // 
            this.lblPaydate.AutoSize = true;
            this.lblPaydate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPaydate.Location = new System.Drawing.Point(384, 61);
            this.lblPaydate.Name = "lblPaydate";
            this.lblPaydate.Size = new System.Drawing.Size(49, 13);
            this.lblPaydate.TabIndex = 13;
            this.lblPaydate.Text = "Paydate:\r\n";
            this.lblPaydate.Click += new System.EventHandler(this.lblPaydate_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(483, 52);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(158, 20);
            this.dateTimePicker1.TabIndex = 14;
            // 
            // lblEmployeeStatus
            // 
            this.lblEmployeeStatus.AutoSize = true;
            this.lblEmployeeStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmployeeStatus.Location = new System.Drawing.Point(384, 84);
            this.lblEmployeeStatus.Name = "lblEmployeeStatus";
            this.lblEmployeeStatus.Size = new System.Drawing.Size(89, 13);
            this.lblEmployeeStatus.TabIndex = 15;
            this.lblEmployeeStatus.Text = "Employee Status:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(483, 78);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(158, 20);
            this.textBox1.TabIndex = 16;
            // 
            // txtDepartment
            // 
            this.txtDepartment.Location = new System.Drawing.Point(483, 104);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(158, 20);
            this.txtDepartment.TabIndex = 17;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDepartment.Location = new System.Drawing.Point(384, 110);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(65, 13);
            this.lblDepartment.TabIndex = 18;
            this.lblDepartment.Text = "Department:";
            // 
            // grpBasicPay
            // 
            this.grpBasicPay.Controls.Add(this.txtIncomePerCutoff);
            this.grpBasicPay.Controls.Add(this.txtHoursBasic);
            this.grpBasicPay.Controls.Add(this.txtRateBasic);
            this.grpBasicPay.Controls.Add(this.lblIncome);
            this.grpBasicPay.Controls.Add(this.lblNumHours);
            this.grpBasicPay.Controls.Add(this.lblRate);
            this.grpBasicPay.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBasicPay.Location = new System.Drawing.Point(19, 213);
            this.grpBasicPay.Name = "grpBasicPay";
            this.grpBasicPay.Size = new System.Drawing.Size(404, 125);
            this.grpBasicPay.TabIndex = 1;
            this.grpBasicPay.TabStop = false;
            this.grpBasicPay.Text = "Basic Pay";
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRate.Location = new System.Drawing.Point(16, 30);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(67, 13);
            this.lblRate.TabIndex = 0;
            this.lblRate.Text = "Rate / Hour:";
            this.lblRate.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // lblNumHours
            // 
            this.lblNumHours.AutoSize = true;
            this.lblNumHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumHours.Location = new System.Drawing.Point(16, 56);
            this.lblNumHours.Name = "lblNumHours";
            this.lblNumHours.Size = new System.Drawing.Size(112, 13);
            this.lblNumHours.TabIndex = 1;
            this.lblNumHours.Text = "No. of Hours / Cut off:";
            // 
            // lblIncome
            // 
            this.lblIncome.AutoSize = true;
            this.lblIncome.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIncome.Location = new System.Drawing.Point(16, 82);
            this.lblIncome.Name = "lblIncome";
            this.lblIncome.Size = new System.Drawing.Size(100, 13);
            this.lblIncome.TabIndex = 2;
            this.lblIncome.Text = "Income Per Cut Off:";
            // 
            // txtRateBasic
            // 
            this.txtRateBasic.Location = new System.Drawing.Point(148, 27);
            this.txtRateBasic.Name = "txtRateBasic";
            this.txtRateBasic.Size = new System.Drawing.Size(220, 20);
            this.txtRateBasic.TabIndex = 3;
            // 
            // txtHoursBasic
            // 
            this.txtHoursBasic.Location = new System.Drawing.Point(148, 53);
            this.txtHoursBasic.Name = "txtHoursBasic";
            this.txtHoursBasic.Size = new System.Drawing.Size(220, 20);
            this.txtHoursBasic.TabIndex = 4;
            // 
            // txtIncomePerCutoff
            // 
            this.txtIncomePerCutoff.Location = new System.Drawing.Point(148, 79);
            this.txtIncomePerCutoff.Name = "txtIncomePerCutoff";
            this.txtIncomePerCutoff.Size = new System.Drawing.Size(220, 20);
            this.txtIncomePerCutoff.TabIndex = 5;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblTax);
            this.groupBox1.Controls.Add(this.txtTax);
            this.groupBox1.Controls.Add(this.txtPagibig);
            this.groupBox1.Controls.Add(this.txtPhilHealth);
            this.groupBox1.Controls.Add(this.txtSSS);
            this.groupBox1.Controls.Add(this.lblPagibigcontr);
            this.groupBox1.Controls.Add(this.lblPHcontr);
            this.groupBox1.Controls.Add(this.lblSSScontr);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(429, 213);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(397, 152);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Regular Deductions";
            // 
            // txtPagibig
            // 
            this.txtPagibig.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPagibig.Location = new System.Drawing.Point(138, 79);
            this.txtPagibig.Name = "txtPagibig";
            this.txtPagibig.Size = new System.Drawing.Size(220, 20);
            this.txtPagibig.TabIndex = 5;
            this.txtPagibig.Text = "0.00";
            this.txtPagibig.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtPhilHealth
            // 
            this.txtPhilHealth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhilHealth.Location = new System.Drawing.Point(138, 53);
            this.txtPhilHealth.Name = "txtPhilHealth";
            this.txtPhilHealth.Size = new System.Drawing.Size(220, 20);
            this.txtPhilHealth.TabIndex = 4;
            this.txtPhilHealth.Text = "0.00";
            this.txtPhilHealth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtSSS
            // 
            this.txtSSS.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSSS.Location = new System.Drawing.Point(138, 27);
            this.txtSSS.Name = "txtSSS";
            this.txtSSS.Size = new System.Drawing.Size(220, 20);
            this.txtSSS.TabIndex = 3;
            this.txtSSS.Text = "0.00";
            this.txtSSS.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblPagibigcontr
            // 
            this.lblPagibigcontr.AutoSize = true;
            this.lblPagibigcontr.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPagibigcontr.Location = new System.Drawing.Point(16, 82);
            this.lblPagibigcontr.Name = "lblPagibigcontr";
            this.lblPagibigcontr.Size = new System.Drawing.Size(109, 13);
            this.lblPagibigcontr.TabIndex = 2;
            this.lblPagibigcontr.Text = "Pagibig Contributions:";
            // 
            // lblPHcontr
            // 
            this.lblPHcontr.AutoSize = true;
            this.lblPHcontr.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPHcontr.Location = new System.Drawing.Point(16, 56);
            this.lblPHcontr.Name = "lblPHcontr";
            this.lblPHcontr.Size = new System.Drawing.Size(122, 13);
            this.lblPHcontr.TabIndex = 1;
            this.lblPHcontr.Text = "PhilHealth Contributions:";
            // 
            // lblSSScontr
            // 
            this.lblSSScontr.AutoSize = true;
            this.lblSSScontr.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSSScontr.Location = new System.Drawing.Point(16, 30);
            this.lblSSScontr.Name = "lblSSScontr";
            this.lblSSScontr.Size = new System.Drawing.Size(95, 13);
            this.lblSSScontr.TabIndex = 0;
            this.lblSSScontr.Text = "SSS Contributions:";
            // 
            // txtTax
            // 
            this.txtTax.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTax.Location = new System.Drawing.Point(138, 105);
            this.txtTax.Name = "txtTax";
            this.txtTax.Size = new System.Drawing.Size(220, 20);
            this.txtTax.TabIndex = 6;
            this.txtTax.Text = "0.00";
            this.txtTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblTax
            // 
            this.lblTax.AutoSize = true;
            this.lblTax.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTax.Location = new System.Drawing.Point(97, 108);
            this.lblTax.Name = "lblTax";
            this.lblTax.Size = new System.Drawing.Size(28, 13);
            this.lblTax.TabIndex = 7;
            this.lblTax.Text = "Tax:";
            this.lblTax.Click += new System.EventHandler(this.lblTax_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtTotalHonorarium);
            this.groupBox2.Controls.Add(this.txtHoursHonorarium);
            this.groupBox2.Controls.Add(this.txtRateHonorarium);
            this.groupBox2.Controls.Add(this.lblTotalHonor);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(19, 344);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(404, 125);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Honorarium";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // txtTotalHonorarium
            // 
            this.txtTotalHonorarium.Location = new System.Drawing.Point(148, 79);
            this.txtTotalHonorarium.Name = "txtTotalHonorarium";
            this.txtTotalHonorarium.Size = new System.Drawing.Size(220, 20);
            this.txtTotalHonorarium.TabIndex = 5;
            // 
            // txtHoursHonorarium
            // 
            this.txtHoursHonorarium.Location = new System.Drawing.Point(148, 53);
            this.txtHoursHonorarium.Name = "txtHoursHonorarium";
            this.txtHoursHonorarium.Size = new System.Drawing.Size(220, 20);
            this.txtHoursHonorarium.TabIndex = 4;
            // 
            // txtRateHonorarium
            // 
            this.txtRateHonorarium.Location = new System.Drawing.Point(148, 27);
            this.txtRateHonorarium.Name = "txtRateHonorarium";
            this.txtRateHonorarium.Size = new System.Drawing.Size(220, 20);
            this.txtRateHonorarium.TabIndex = 3;
            this.txtRateHonorarium.TextChanged += new System.EventHandler(this.txtHonorRate_TextChanged);
            // 
            // lblTotalHonor
            // 
            this.lblTotalHonor.AutoSize = true;
            this.lblTotalHonor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalHonor.Location = new System.Drawing.Point(16, 82);
            this.lblTotalHonor.Name = "lblTotalHonor";
            this.lblTotalHonor.Size = new System.Drawing.Size(112, 13);
            this.lblTotalHonor.TabIndex = 2;
            this.lblTotalHonor.Text = "Total Honorarium Pay:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "No. of Hours / Cut off:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Rate / Hour:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtTotalOtherIncome);
            this.groupBox3.Controls.Add(this.txtHoursOther);
            this.groupBox3.Controls.Add(this.txtRateOther);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(19, 475);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(404, 125);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Other Income";
            // 
            // txtTotalOtherIncome
            // 
            this.txtTotalOtherIncome.Location = new System.Drawing.Point(148, 79);
            this.txtTotalOtherIncome.Name = "txtTotalOtherIncome";
            this.txtTotalOtherIncome.Size = new System.Drawing.Size(220, 20);
            this.txtTotalOtherIncome.TabIndex = 5;
            // 
            // txtHoursOther
            // 
            this.txtHoursOther.Location = new System.Drawing.Point(148, 53);
            this.txtHoursOther.Name = "txtHoursOther";
            this.txtHoursOther.Size = new System.Drawing.Size(220, 20);
            this.txtHoursOther.TabIndex = 4;
            // 
            // txtRateOther
            // 
            this.txtRateOther.Location = new System.Drawing.Point(148, 27);
            this.txtRateOther.Name = "txtRateOther";
            this.txtRateOther.Size = new System.Drawing.Size(220, 20);
            this.txtRateOther.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(16, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Total Other Income Pay:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(16, 56);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "No. of Hours / Cut off:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(16, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Rate / Hour:";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.txtSalaryLoan);
            this.groupBox4.Controls.Add(this.txtFacultyLoan);
            this.groupBox4.Controls.Add(this.txtFacultyDeposit);
            this.groupBox4.Controls.Add(this.txtPagibigLoan);
            this.groupBox4.Controls.Add(this.lblOthers);
            this.groupBox4.Controls.Add(this.txtOtherAmount);
            this.groupBox4.Controls.Add(this.cboOthers);
            this.groupBox4.Controls.Add(this.lblSalaryLoan);
            this.groupBox4.Controls.Add(this.lblFacultySavingsLoan);
            this.groupBox4.Controls.Add(this.txtSSSLoan);
            this.groupBox4.Controls.Add(this.lblFacultySavingsDeposit);
            this.groupBox4.Controls.Add(this.lblPAGIBIGLoan);
            this.groupBox4.Controls.Add(this.lblSSSloan);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(429, 371);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(397, 229);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Other Deductions";
            // 
            // txtSSSLoan
            // 
            this.txtSSSLoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSSSLoan.Location = new System.Drawing.Point(148, 31);
            this.txtSSSLoan.Name = "txtSSSLoan";
            this.txtSSSLoan.Size = new System.Drawing.Size(220, 20);
            this.txtSSSLoan.TabIndex = 9;
            this.txtSSSLoan.Text = "0.00";
            this.txtSSSLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblFacultySavingsDeposit
            // 
            this.lblFacultySavingsDeposit.AutoSize = true;
            this.lblFacultySavingsDeposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacultySavingsDeposit.Location = new System.Drawing.Point(16, 86);
            this.lblFacultySavingsDeposit.Name = "lblFacultySavingsDeposit";
            this.lblFacultySavingsDeposit.Size = new System.Drawing.Size(124, 13);
            this.lblFacultySavingsDeposit.TabIndex = 8;
            this.lblFacultySavingsDeposit.Text = "Faculty Savings Deposit:";
            // 
            // lblPAGIBIGLoan
            // 
            this.lblPAGIBIGLoan.AutoSize = true;
            this.lblPAGIBIGLoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPAGIBIGLoan.Location = new System.Drawing.Point(16, 60);
            this.lblPAGIBIGLoan.Name = "lblPAGIBIGLoan";
            this.lblPAGIBIGLoan.Size = new System.Drawing.Size(80, 13);
            this.lblPAGIBIGLoan.TabIndex = 7;
            this.lblPAGIBIGLoan.Text = "PAGIBIG Loan:";
            // 
            // lblSSSloan
            // 
            this.lblSSSloan.AutoSize = true;
            this.lblSSSloan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSSSloan.Location = new System.Drawing.Point(16, 34);
            this.lblSSSloan.Name = "lblSSSloan";
            this.lblSSSloan.Size = new System.Drawing.Size(58, 13);
            this.lblSSSloan.TabIndex = 6;
            this.lblSSSloan.Text = "SSS Loan:";
            // 
            // lblSalaryLoan
            // 
            this.lblSalaryLoan.AutoSize = true;
            this.lblSalaryLoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalaryLoan.Location = new System.Drawing.Point(16, 138);
            this.lblSalaryLoan.Name = "lblSalaryLoan";
            this.lblSalaryLoan.Size = new System.Drawing.Size(66, 13);
            this.lblSalaryLoan.TabIndex = 13;
            this.lblSalaryLoan.Text = "Salary Loan:";
            // 
            // lblFacultySavingsLoan
            // 
            this.lblFacultySavingsLoan.AutoSize = true;
            this.lblFacultySavingsLoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFacultySavingsLoan.Location = new System.Drawing.Point(16, 112);
            this.lblFacultySavingsLoan.Name = "lblFacultySavingsLoan";
            this.lblFacultySavingsLoan.Size = new System.Drawing.Size(112, 13);
            this.lblFacultySavingsLoan.TabIndex = 12;
            this.lblFacultySavingsLoan.Text = "Faculty Savings Loan:";
            // 
            // cboOthers
            // 
            this.cboOthers.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboOthers.FormattingEnabled = true;
            this.cboOthers.Location = new System.Drawing.Point(148, 161);
            this.cboOthers.Name = "cboOthers";
            this.cboOthers.Size = new System.Drawing.Size(220, 21);
            this.cboOthers.TabIndex = 6;
            this.cboOthers.Text = "Select other deduction";
            // 
            // txtOtherAmount
            // 
            this.txtOtherAmount.Location = new System.Drawing.Point(148, 188);
            this.txtOtherAmount.Name = "txtOtherAmount";
            this.txtOtherAmount.Size = new System.Drawing.Size(220, 20);
            this.txtOtherAmount.TabIndex = 17;
            // 
            // lblOthers
            // 
            this.lblOthers.AutoSize = true;
            this.lblOthers.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOthers.Location = new System.Drawing.Point(16, 164);
            this.lblOthers.Name = "lblOthers";
            this.lblOthers.Size = new System.Drawing.Size(41, 13);
            this.lblOthers.TabIndex = 18;
            this.lblOthers.Text = "Others:";
            // 
            // txtPagibigLoan
            // 
            this.txtPagibigLoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPagibigLoan.Location = new System.Drawing.Point(148, 57);
            this.txtPagibigLoan.Name = "txtPagibigLoan";
            this.txtPagibigLoan.Size = new System.Drawing.Size(220, 20);
            this.txtPagibigLoan.TabIndex = 19;
            this.txtPagibigLoan.Text = "0.00";
            this.txtPagibigLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtFacultyDeposit
            // 
            this.txtFacultyDeposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFacultyDeposit.Location = new System.Drawing.Point(148, 83);
            this.txtFacultyDeposit.Name = "txtFacultyDeposit";
            this.txtFacultyDeposit.Size = new System.Drawing.Size(220, 20);
            this.txtFacultyDeposit.TabIndex = 20;
            this.txtFacultyDeposit.Text = "0.00";
            this.txtFacultyDeposit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtFacultyLoan
            // 
            this.txtFacultyLoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFacultyLoan.Location = new System.Drawing.Point(148, 109);
            this.txtFacultyLoan.Name = "txtFacultyLoan";
            this.txtFacultyLoan.Size = new System.Drawing.Size(220, 20);
            this.txtFacultyLoan.TabIndex = 21;
            this.txtFacultyLoan.Text = "0.00";
            this.txtFacultyLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtSalaryLoan
            // 
            this.txtSalaryLoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSalaryLoan.Location = new System.Drawing.Point(148, 135);
            this.txtSalaryLoan.Name = "txtSalaryLoan";
            this.txtSalaryLoan.Size = new System.Drawing.Size(220, 20);
            this.txtSalaryLoan.TabIndex = 22;
            this.txtSalaryLoan.Text = "0.00";
            this.txtSalaryLoan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtNetIncome);
            this.groupBox5.Controls.Add(this.txtGrossIncome);
            this.groupBox5.Controls.Add(this.lblNet);
            this.groupBox5.Controls.Add(this.lblGross);
            this.groupBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(19, 606);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(404, 99);
            this.groupBox5.TabIndex = 6;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Income Summary";
            // 
            // txtNetIncome
            // 
            this.txtNetIncome.Location = new System.Drawing.Point(148, 53);
            this.txtNetIncome.Name = "txtNetIncome";
            this.txtNetIncome.Size = new System.Drawing.Size(220, 20);
            this.txtNetIncome.TabIndex = 4;
            // 
            // txtGrossIncome
            // 
            this.txtGrossIncome.Location = new System.Drawing.Point(148, 27);
            this.txtGrossIncome.Name = "txtGrossIncome";
            this.txtGrossIncome.Size = new System.Drawing.Size(220, 20);
            this.txtGrossIncome.TabIndex = 3;
            // 
            // lblNet
            // 
            this.lblNet.AutoSize = true;
            this.lblNet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNet.Location = new System.Drawing.Point(16, 56);
            this.lblNet.Name = "lblNet";
            this.lblNet.Size = new System.Drawing.Size(77, 13);
            this.lblNet.TabIndex = 1;
            this.lblNet.Text = "NET INCOME:";
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGross.Location = new System.Drawing.Point(16, 30);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(93, 13);
            this.lblGross.TabIndex = 0;
            this.lblGross.Text = "GROSS INCOME:";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.txtTotalDeductions);
            this.groupBox6.Controls.Add(this.lblTotalDeductions);
            this.groupBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox6.Location = new System.Drawing.Point(429, 606);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(397, 99);
            this.groupBox6.TabIndex = 7;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Deduction Summary";
            // 
            // txtTotalDeductions
            // 
            this.txtTotalDeductions.Location = new System.Drawing.Point(148, 27);
            this.txtTotalDeductions.Name = "txtTotalDeductions";
            this.txtTotalDeductions.Size = new System.Drawing.Size(220, 20);
            this.txtTotalDeductions.TabIndex = 3;
            // 
            // lblTotalDeductions
            // 
            this.lblTotalDeductions.AutoSize = true;
            this.lblTotalDeductions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDeductions.Location = new System.Drawing.Point(16, 30);
            this.lblTotalDeductions.Name = "lblTotalDeductions";
            this.lblTotalDeductions.Size = new System.Drawing.Size(91, 13);
            this.lblTotalDeductions.TabIndex = 0;
            this.lblTotalDeductions.Text = "Total Deductions:";
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(19, 711);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(121, 39);
            this.btnCalculate.TabIndex = 8;
            this.btnCalculate.Text = "CALCULATE";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(146, 711);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(121, 39);
            this.btnNew.TabIndex = 9;
            this.btnNew.Text = "NEW";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(273, 711);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(121, 39);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnPrintPayslip
            // 
            this.btnPrintPayslip.Location = new System.Drawing.Point(400, 711);
            this.btnPrintPayslip.Name = "btnPrintPayslip";
            this.btnPrintPayslip.Size = new System.Drawing.Size(121, 39);
            this.btnPrintPayslip.TabIndex = 11;
            this.btnPrintPayslip.Text = "PRINT PAYSLIP";
            this.btnPrintPayslip.UseVisualStyleBackColor = true;
            // 
            // btnPreview
            // 
            this.btnPreview.Location = new System.Drawing.Point(527, 711);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(172, 39);
            this.btnPreview.TabIndex = 12;
            this.btnPreview.Text = "PREVIEW PAYSLIP DETAILS";
            this.btnPreview.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(705, 711);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(121, 39);
            this.btnExit.TabIndex = 13;
            this.btnExit.Text = "EXIT";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1550, 1010);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.btnPrintPayslip);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnCalculate);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpBasicPay);
            this.Controls.Add(this.grpEmployeeInfo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpEmployeeInfo.ResumeLayout(false);
            this.grpEmployeeInfo.PerformLayout();
            this.grpBasicPay.ResumeLayout(false);
            this.grpBasicPay.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpEmployeeInfo;
        private System.Windows.Forms.Label lblEmployeeNumber;
        private System.Windows.Forms.Label lblMiddleName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblSurname;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.TextBox txtCivilStatus;
        private System.Windows.Forms.TextBox txtSurname;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.TextBox txtFirstname;
        private System.Windows.Forms.TextBox txtEmployeeNumber;
        private System.Windows.Forms.Label lblDesignation;
        private System.Windows.Forms.Label lblCivilStatus;
        private System.Windows.Forms.TextBox txtNumDependencies;
        private System.Windows.Forms.Label lblNumDependencies;
        private System.Windows.Forms.Label lblPaydate;
        private System.Windows.Forms.Label lblDepartment;
        private System.Windows.Forms.TextBox txtDepartment;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lblEmployeeStatus;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.GroupBox grpBasicPay;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.TextBox txtIncomePerCutoff;
        private System.Windows.Forms.TextBox txtHoursBasic;
        private System.Windows.Forms.TextBox txtRateBasic;
        private System.Windows.Forms.Label lblIncome;
        private System.Windows.Forms.Label lblNumHours;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblTax;
        private System.Windows.Forms.TextBox txtTax;
        private System.Windows.Forms.TextBox txtPagibig;
        private System.Windows.Forms.TextBox txtPhilHealth;
        private System.Windows.Forms.TextBox txtSSS;
        private System.Windows.Forms.Label lblPagibigcontr;
        private System.Windows.Forms.Label lblPHcontr;
        private System.Windows.Forms.Label lblSSScontr;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtTotalHonorarium;
        private System.Windows.Forms.TextBox txtHoursHonorarium;
        private System.Windows.Forms.TextBox txtRateHonorarium;
        private System.Windows.Forms.Label lblTotalHonor;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtTotalOtherIncome;
        private System.Windows.Forms.TextBox txtHoursOther;
        private System.Windows.Forms.TextBox txtRateOther;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label lblOthers;
        private System.Windows.Forms.TextBox txtOtherAmount;
        private System.Windows.Forms.ComboBox cboOthers;
        private System.Windows.Forms.Label lblSalaryLoan;
        private System.Windows.Forms.Label lblFacultySavingsLoan;
        private System.Windows.Forms.TextBox txtSSSLoan;
        private System.Windows.Forms.Label lblFacultySavingsDeposit;
        private System.Windows.Forms.Label lblPAGIBIGLoan;
        private System.Windows.Forms.Label lblSSSloan;
        private System.Windows.Forms.TextBox txtSalaryLoan;
        private System.Windows.Forms.TextBox txtFacultyLoan;
        private System.Windows.Forms.TextBox txtFacultyDeposit;
        private System.Windows.Forms.TextBox txtPagibigLoan;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtNetIncome;
        private System.Windows.Forms.TextBox txtGrossIncome;
        private System.Windows.Forms.Label lblNet;
        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.TextBox txtTotalDeductions;
        private System.Windows.Forms.Label lblTotalDeductions;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnPrintPayslip;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.Button btnExit;
    }
}

