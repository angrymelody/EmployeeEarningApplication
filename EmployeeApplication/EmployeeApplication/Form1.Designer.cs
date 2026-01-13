namespace EmployeeApplication
{
    partial class frmComputeSalary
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
            this.txtFName = new System.Windows.Forms.Label();
            this.txtLName = new System.Windows.Forms.Label();
            this.txtDepartment = new System.Windows.Forms.Label();
            this.txtJobTitle = new System.Windows.Forms.Label();
            this.txtRateperHour = new System.Windows.Forms.Label();
            this.txtTotalHours = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtboxLastName = new System.Windows.Forms.TextBox();
            this.txtboxDepartment = new System.Windows.Forms.TextBox();
            this.txtboxJobTitle = new System.Windows.Forms.TextBox();
            this.txtboxRate = new System.Windows.Forms.TextBox();
            this.txtboxTotalhours = new System.Windows.Forms.TextBox();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblBasic = new System.Windows.Forms.Label();
            this.btnComputeSalary = new System.Windows.Forms.Button();
            this.txtFN = new System.Windows.Forms.Label();
            this.txtLN = new System.Windows.Forms.Label();
            this.txtSalary = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtFName
            // 
            this.txtFName.AutoSize = true;
            this.txtFName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFName.Location = new System.Drawing.Point(18, 18);
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(69, 16);
            this.txtFName.TabIndex = 0;
            this.txtFName.Text = "First name";
            // 
            // txtLName
            // 
            this.txtLName.AutoSize = true;
            this.txtLName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLName.Location = new System.Drawing.Point(232, 18);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(69, 16);
            this.txtLName.TabIndex = 1;
            this.txtLName.Text = "Last name";
            // 
            // txtDepartment
            // 
            this.txtDepartment.AutoSize = true;
            this.txtDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDepartment.Location = new System.Drawing.Point(18, 77);
            this.txtDepartment.Name = "txtDepartment";
            this.txtDepartment.Size = new System.Drawing.Size(77, 16);
            this.txtDepartment.TabIndex = 2;
            this.txtDepartment.Text = "Department";
            // 
            // txtJobTitle
            // 
            this.txtJobTitle.AutoSize = true;
            this.txtJobTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtJobTitle.Location = new System.Drawing.Point(222, 77);
            this.txtJobTitle.Name = "txtJobTitle";
            this.txtJobTitle.Size = new System.Drawing.Size(53, 16);
            this.txtJobTitle.TabIndex = 3;
            this.txtJobTitle.Text = "Job title";
            // 
            // txtRateperHour
            // 
            this.txtRateperHour.AutoSize = true;
            this.txtRateperHour.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRateperHour.Location = new System.Drawing.Point(18, 183);
            this.txtRateperHour.Name = "txtRateperHour";
            this.txtRateperHour.Size = new System.Drawing.Size(88, 16);
            this.txtRateperHour.TabIndex = 4;
            this.txtRateperHour.Text = "Rate per hour";
            this.txtRateperHour.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtTotalHours
            // 
            this.txtTotalHours.AutoSize = true;
            this.txtTotalHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalHours.Location = new System.Drawing.Point(211, 183);
            this.txtTotalHours.Name = "txtTotalHours";
            this.txtTotalHours.Size = new System.Drawing.Size(121, 16);
            this.txtTotalHours.TabIndex = 5;
            this.txtTotalHours.Text = "Total hours worked";
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(20, 37);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(145, 20);
            this.txtFirstName.TabIndex = 6;
            // 
            // txtboxLastName
            // 
            this.txtboxLastName.Location = new System.Drawing.Point(213, 37);
            this.txtboxLastName.Name = "txtboxLastName";
            this.txtboxLastName.Size = new System.Drawing.Size(145, 20);
            this.txtboxLastName.TabIndex = 7;
            // 
            // txtboxDepartment
            // 
            this.txtboxDepartment.Location = new System.Drawing.Point(20, 110);
            this.txtboxDepartment.Name = "txtboxDepartment";
            this.txtboxDepartment.Size = new System.Drawing.Size(145, 20);
            this.txtboxDepartment.TabIndex = 8;
            this.txtboxDepartment.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // txtboxJobTitle
            // 
            this.txtboxJobTitle.Location = new System.Drawing.Point(213, 110);
            this.txtboxJobTitle.Name = "txtboxJobTitle";
            this.txtboxJobTitle.Size = new System.Drawing.Size(145, 20);
            this.txtboxJobTitle.TabIndex = 9;
            // 
            // txtboxRate
            // 
            this.txtboxRate.Location = new System.Drawing.Point(21, 212);
            this.txtboxRate.Name = "txtboxRate";
            this.txtboxRate.Size = new System.Drawing.Size(145, 20);
            this.txtboxRate.TabIndex = 10;
            // 
            // txtboxTotalhours
            // 
            this.txtboxTotalhours.Location = new System.Drawing.Point(213, 212);
            this.txtboxTotalhours.Name = "txtboxTotalhours";
            this.txtboxTotalhours.Size = new System.Drawing.Size(145, 20);
            this.txtboxTotalhours.TabIndex = 11;
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.Location = new System.Drawing.Point(55, 302);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(72, 16);
            this.lblFirstName.TabIndex = 12;
            this.lblFirstName.Text = "First name:";
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastName.Location = new System.Drawing.Point(52, 338);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(72, 16);
            this.lblLastName.TabIndex = 13;
            this.lblLastName.Text = "Last name:";
            // 
            // lblBasic
            // 
            this.lblBasic.AutoSize = true;
            this.lblBasic.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBasic.Location = new System.Drawing.Point(55, 378);
            this.lblBasic.Name = "lblBasic";
            this.lblBasic.Size = new System.Drawing.Size(86, 16);
            this.lblBasic.TabIndex = 14;
            this.lblBasic.Text = "Basic Salary:";
            // 
            // btnComputeSalary
            // 
            this.btnComputeSalary.Location = new System.Drawing.Point(137, 253);
            this.btnComputeSalary.Name = "btnComputeSalary";
            this.btnComputeSalary.Size = new System.Drawing.Size(96, 31);
            this.btnComputeSalary.TabIndex = 15;
            this.btnComputeSalary.Text = "Compute Salary";
            this.btnComputeSalary.UseVisualStyleBackColor = true;
            this.btnComputeSalary.Click += new System.EventHandler(this.btnComputeSalary_Click);
            // 
            // txtFN
            // 
            this.txtFN.AutoSize = true;
            this.txtFN.Location = new System.Drawing.Point(155, 302);
            this.txtFN.Name = "txtFN";
            this.txtFN.Size = new System.Drawing.Size(94, 13);
            this.txtFN.TabIndex = 16;
            this.txtFN.Text = "< first name here >";
            // 
            // txtLN
            // 
            this.txtLN.AutoSize = true;
            this.txtLN.Location = new System.Drawing.Point(155, 341);
            this.txtLN.Name = "txtLN";
            this.txtLN.Size = new System.Drawing.Size(94, 13);
            this.txtLN.TabIndex = 17;
            this.txtLN.Text = "< last name here >";
            // 
            // txtSalary
            // 
            this.txtSalary.AutoSize = true;
            this.txtSalary.Location = new System.Drawing.Point(155, 381);
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new System.Drawing.Size(34, 13);
            this.txtSalary.TabIndex = 18;
            this.txtSalary.Text = "00.00";
            // 
            // frmComputeSalary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(479, 429);
            this.Controls.Add(this.txtSalary);
            this.Controls.Add(this.txtLN);
            this.Controls.Add(this.txtFN);
            this.Controls.Add(this.btnComputeSalary);
            this.Controls.Add(this.lblBasic);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.txtboxTotalhours);
            this.Controls.Add(this.txtboxRate);
            this.Controls.Add(this.txtboxJobTitle);
            this.Controls.Add(this.txtboxDepartment);
            this.Controls.Add(this.txtboxLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.txtTotalHours);
            this.Controls.Add(this.txtRateperHour);
            this.Controls.Add(this.txtJobTitle);
            this.Controls.Add(this.txtDepartment);
            this.Controls.Add(this.txtLName);
            this.Controls.Add(this.txtFName);
            this.Name = "frmComputeSalary";
            this.Text = "Employee Salary Calculator ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txtFName;
        private System.Windows.Forms.Label txtLName;
        private System.Windows.Forms.Label txtDepartment;
        private System.Windows.Forms.Label txtJobTitle;
        private System.Windows.Forms.Label txtRateperHour;
        private System.Windows.Forms.Label txtTotalHours;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtboxLastName;
        private System.Windows.Forms.TextBox txtboxDepartment;
        private System.Windows.Forms.TextBox txtboxJobTitle;
        private System.Windows.Forms.TextBox txtboxRate;
        private System.Windows.Forms.TextBox txtboxTotalhours;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblBasic;
        private System.Windows.Forms.Button btnComputeSalary;
        private System.Windows.Forms.Label txtFN;
        private System.Windows.Forms.Label txtLN;
        private System.Windows.Forms.Label txtSalary;
    }
}

