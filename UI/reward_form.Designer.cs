namespace PMS.UI
{
    partial class reward_form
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbx_task_name = new System.Windows.Forms.ComboBox();
            this.txt_emp_name = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dt_submit_date = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_task_status = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_file_name = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbx_admin_status = new System.Windows.Forms.ComboBox();
            this.btn_save_admin_status = new System.Windows.Forms.Button();
            this.btn_download = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(477, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(201, 34);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tasks Record";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(130, 121);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Task name";
            // 
            // cmbx_task_name
            // 
            this.cmbx_task_name.FormattingEnabled = true;
            this.cmbx_task_name.Location = new System.Drawing.Point(280, 121);
            this.cmbx_task_name.Name = "cmbx_task_name";
            this.cmbx_task_name.Size = new System.Drawing.Size(251, 21);
            this.cmbx_task_name.TabIndex = 2;
            this.cmbx_task_name.SelectedIndexChanged += new System.EventHandler(this.cmbx_task_name_SelectedIndexChanged);
            // 
            // txt_emp_name
            // 
            this.txt_emp_name.BackColor = System.Drawing.Color.White;
            this.txt_emp_name.Location = new System.Drawing.Point(773, 122);
            this.txt_emp_name.Name = "txt_emp_name";
            this.txt_emp_name.ReadOnly = true;
            this.txt_emp_name.Size = new System.Drawing.Size(251, 20);
            this.txt_emp_name.TabIndex = 3;
            this.txt_emp_name.TextChanged += new System.EventHandler(this.txt_emp_name_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(625, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 22);
            this.label3.TabIndex = 4;
            this.label3.Text = "Emp. name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(130, 212);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 22);
            this.label4.TabIndex = 5;
            this.label4.Text = "Submit Date";
            // 
            // dt_submit_date
            // 
            this.dt_submit_date.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_submit_date.Location = new System.Drawing.Point(280, 213);
            this.dt_submit_date.Name = "dt_submit_date";
            this.dt_submit_date.Size = new System.Drawing.Size(251, 20);
            this.dt_submit_date.TabIndex = 6;
            this.dt_submit_date.ValueChanged += new System.EventHandler(this.dt_submit_date_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(625, 213);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 22);
            this.label5.TabIndex = 8;
            this.label5.Text = "Status";
            // 
            // txt_task_status
            // 
            this.txt_task_status.BackColor = System.Drawing.Color.White;
            this.txt_task_status.Location = new System.Drawing.Point(773, 213);
            this.txt_task_status.Name = "txt_task_status";
            this.txt_task_status.ReadOnly = true;
            this.txt_task_status.Size = new System.Drawing.Size(251, 20);
            this.txt_task_status.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(130, 307);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(123, 22);
            this.label6.TabIndex = 9;
            this.label6.Text = "Uploaded File";
            // 
            // txt_file_name
            // 
            this.txt_file_name.BackColor = System.Drawing.Color.White;
            this.txt_file_name.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_file_name.Location = new System.Drawing.Point(280, 307);
            this.txt_file_name.Multiline = true;
            this.txt_file_name.Name = "txt_file_name";
            this.txt_file_name.ReadOnly = true;
            this.txt_file_name.Size = new System.Drawing.Size(251, 78);
            this.txt_file_name.TabIndex = 10;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(130, 468);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(151, 44);
            this.label7.TabIndex = 11;
            this.label7.Text = "After Verification\r\nStatus";
            // 
            // cmbx_admin_status
            // 
            this.cmbx_admin_status.FormattingEnabled = true;
            this.cmbx_admin_status.Items.AddRange(new object[] {
            "Verified",
            "Cancled",
            "Failed"});
            this.cmbx_admin_status.Location = new System.Drawing.Point(280, 471);
            this.cmbx_admin_status.Name = "cmbx_admin_status";
            this.cmbx_admin_status.Size = new System.Drawing.Size(251, 21);
            this.cmbx_admin_status.TabIndex = 12;
            // 
            // btn_save_admin_status
            // 
            this.btn_save_admin_status.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_save_admin_status.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save_admin_status.ForeColor = System.Drawing.Color.White;
            this.btn_save_admin_status.Location = new System.Drawing.Point(906, 478);
            this.btn_save_admin_status.Name = "btn_save_admin_status";
            this.btn_save_admin_status.Size = new System.Drawing.Size(118, 34);
            this.btn_save_admin_status.TabIndex = 13;
            this.btn_save_admin_status.Text = "Save Changes";
            this.btn_save_admin_status.UseVisualStyleBackColor = false;
            this.btn_save_admin_status.Click += new System.EventHandler(this.btn_save_admin_status_Click);
            // 
            // btn_download
            // 
            this.btn_download.BackColor = System.Drawing.Color.Gainsboro;
            this.btn_download.Location = new System.Drawing.Point(134, 361);
            this.btn_download.Name = "btn_download";
            this.btn_download.Size = new System.Drawing.Size(107, 23);
            this.btn_download.TabIndex = 14;
            this.btn_download.Text = "Download File";
            this.btn_download.UseVisualStyleBackColor = false;
            this.btn_download.Click += new System.EventHandler(this.btn_download_Click);
            // 
            // reward_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1154, 632);
            this.Controls.Add(this.btn_download);
            this.Controls.Add(this.btn_save_admin_status);
            this.Controls.Add(this.cmbx_admin_status);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_file_name);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_task_status);
            this.Controls.Add(this.dt_submit_date);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_emp_name);
            this.Controls.Add(this.cmbx_task_name);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "reward_form";
            this.Text = "reward_form";
            this.Load += new System.EventHandler(this.reward_form_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbx_task_name;
        private System.Windows.Forms.TextBox txt_emp_name;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dt_submit_date;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_task_status;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_file_name;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbx_admin_status;
        private System.Windows.Forms.Button btn_save_admin_status;
        private System.Windows.Forms.Button btn_download;
    }
}