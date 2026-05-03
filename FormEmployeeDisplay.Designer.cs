namespace PMS
{
    partial class FormEmployeeDisplay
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
            this.lbl_name_emp = new System.Windows.Forms.Label();
            this.lbl_phone_emp = new System.Windows.Forms.Label();
            this.lbl_cnic_emp = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_name_emp
            // 
            this.lbl_name_emp.AutoSize = true;
            this.lbl_name_emp.Font = new System.Drawing.Font("Britannic Bold", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_name_emp.Location = new System.Drawing.Point(107, 13);
            this.lbl_name_emp.Name = "lbl_name_emp";
            this.lbl_name_emp.Size = new System.Drawing.Size(84, 32);
            this.lbl_name_emp.TabIndex = 0;
            this.lbl_name_emp.Text = "Name";
            // 
            // lbl_phone_emp
            // 
            this.lbl_phone_emp.AutoSize = true;
            this.lbl_phone_emp.Font = new System.Drawing.Font("Britannic Bold", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_phone_emp.Location = new System.Drawing.Point(772, 13);
            this.lbl_phone_emp.Name = "lbl_phone_emp";
            this.lbl_phone_emp.Size = new System.Drawing.Size(93, 32);
            this.lbl_phone_emp.TabIndex = 1;
            this.lbl_phone_emp.Text = "Phone";
            // 
            // lbl_cnic_emp
            // 
            this.lbl_cnic_emp.AutoSize = true;
            this.lbl_cnic_emp.Font = new System.Drawing.Font("Britannic Bold", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cnic_emp.Location = new System.Drawing.Point(413, 13);
            this.lbl_cnic_emp.Name = "lbl_cnic_emp";
            this.lbl_cnic_emp.Size = new System.Drawing.Size(66, 32);
            this.lbl_cnic_emp.TabIndex = 2;
            this.lbl_cnic_emp.Text = "cnic";
            this.lbl_cnic_emp.Click += new System.EventHandler(this.lbl_cnic_emp_Click);
            // 
            // FormEmployeeDisplay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1154, 632);
            this.Controls.Add(this.lbl_cnic_emp);
            this.Controls.Add(this.lbl_phone_emp);
            this.Controls.Add(this.lbl_name_emp);
            this.Name = "FormEmployeeDisplay";
            this.Text = "FormEmployeeDisplay";
            this.Load += new System.EventHandler(this.FormEmployeeDisplay_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_name_emp;
        private System.Windows.Forms.Label lbl_phone_emp;
        private System.Windows.Forms.Label lbl_cnic_emp;
    }
}