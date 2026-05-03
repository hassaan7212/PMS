namespace PMS.UI
{
    partial class tasks_record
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
            this.lbl_tasks = new System.Windows.Forms.Label();
            this.lbl_task_name = new System.Windows.Forms.Label();
            this.txt_task_name = new System.Windows.Forms.TextBox();
            this.lbl_emp_name = new System.Windows.Forms.Label();
            this.cmbx_emp_name = new System.Windows.Forms.ComboBox();
            this.cmbx_emp_cnic = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_start_time = new System.Windows.Forms.Label();
            this.dt_start_time = new System.Windows.Forms.DateTimePicker();
            this.dt_end_time = new System.Windows.Forms.DateTimePicker();
            this.lbl_end_time = new System.Windows.Forms.Label();
            this.lbl_status = new System.Windows.Forms.Label();
            this.cmbx_status = new System.Windows.Forms.ComboBox();
            this.btn_add_task = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_tasks
            // 
            this.lbl_tasks.AutoSize = true;
            this.lbl_tasks.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tasks.Location = new System.Drawing.Point(532, 51);
            this.lbl_tasks.Name = "lbl_tasks";
            this.lbl_tasks.Size = new System.Drawing.Size(90, 36);
            this.lbl_tasks.TabIndex = 0;
            this.lbl_tasks.Text = "Tasks";
            // 
            // lbl_task_name
            // 
            this.lbl_task_name.AutoSize = true;
            this.lbl_task_name.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_task_name.Location = new System.Drawing.Point(22, 234);
            this.lbl_task_name.Name = "lbl_task_name";
            this.lbl_task_name.Size = new System.Drawing.Size(94, 21);
            this.lbl_task_name.TabIndex = 1;
            this.lbl_task_name.Text = "Task Name";
            // 
            // txt_task_name
            // 
            this.txt_task_name.Location = new System.Drawing.Point(213, 234);
            this.txt_task_name.Name = "txt_task_name";
            this.txt_task_name.Size = new System.Drawing.Size(267, 20);
            this.txt_task_name.TabIndex = 2;
            // 
            // lbl_emp_name
            // 
            this.lbl_emp_name.AutoSize = true;
            this.lbl_emp_name.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emp_name.Location = new System.Drawing.Point(22, 130);
            this.lbl_emp_name.Name = "lbl_emp_name";
            this.lbl_emp_name.Size = new System.Drawing.Size(132, 21);
            this.lbl_emp_name.TabIndex = 3;
            this.lbl_emp_name.Text = "Employee Name";
            // 
            // cmbx_emp_name
            // 
            this.cmbx_emp_name.FormattingEnabled = true;
            this.cmbx_emp_name.Location = new System.Drawing.Point(213, 129);
            this.cmbx_emp_name.Name = "cmbx_emp_name";
            this.cmbx_emp_name.Size = new System.Drawing.Size(267, 21);
            this.cmbx_emp_name.TabIndex = 4;
            this.cmbx_emp_name.SelectedIndexChanged += new System.EventHandler(this.cmbx_emp_name_SelectedIndexChanged);
            // 
            // cmbx_emp_cnic
            // 
            this.cmbx_emp_cnic.FormattingEnabled = true;
            this.cmbx_emp_cnic.Location = new System.Drawing.Point(781, 132);
            this.cmbx_emp_cnic.Name = "cmbx_emp_cnic";
            this.cmbx_emp_cnic.Size = new System.Drawing.Size(267, 21);
            this.cmbx_emp_cnic.TabIndex = 6;
            this.cmbx_emp_cnic.SelectedIndexChanged += new System.EventHandler(this.cmbx_emp_cnic_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(590, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 21);
            this.label1.TabIndex = 5;
            this.label1.Text = "Employee CNIC";
            // 
            // lbl_start_time
            // 
            this.lbl_start_time.AutoSize = true;
            this.lbl_start_time.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_start_time.Location = new System.Drawing.Point(590, 234);
            this.lbl_start_time.Name = "lbl_start_time";
            this.lbl_start_time.Size = new System.Drawing.Size(128, 21);
            this.lbl_start_time.TabIndex = 7;
            this.lbl_start_time.Text = "Task Start Time";
            // 
            // dt_start_time
            // 
            this.dt_start_time.Checked = false;
            this.dt_start_time.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_start_time.Location = new System.Drawing.Point(781, 234);
            this.dt_start_time.Name = "dt_start_time";
            this.dt_start_time.Size = new System.Drawing.Size(267, 20);
            this.dt_start_time.TabIndex = 8;
            this.dt_start_time.ValueChanged += new System.EventHandler(this.dt_start_time_ValueChanged);
            // 
            // dt_end_time
            // 
            this.dt_end_time.Checked = false;
            this.dt_end_time.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_end_time.Location = new System.Drawing.Point(213, 345);
            this.dt_end_time.Name = "dt_end_time";
            this.dt_end_time.Size = new System.Drawing.Size(267, 20);
            this.dt_end_time.TabIndex = 10;
            this.dt_end_time.ValueChanged += new System.EventHandler(this.dt_end_time_ValueChanged);
            // 
            // lbl_end_time
            // 
            this.lbl_end_time.AutoSize = true;
            this.lbl_end_time.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_end_time.Location = new System.Drawing.Point(22, 345);
            this.lbl_end_time.Name = "lbl_end_time";
            this.lbl_end_time.Size = new System.Drawing.Size(123, 21);
            this.lbl_end_time.TabIndex = 9;
            this.lbl_end_time.Text = "Task End Time";
            // 
            // lbl_status
            // 
            this.lbl_status.AutoSize = true;
            this.lbl_status.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_status.Location = new System.Drawing.Point(590, 344);
            this.lbl_status.Name = "lbl_status";
            this.lbl_status.Size = new System.Drawing.Size(56, 21);
            this.lbl_status.TabIndex = 11;
            this.lbl_status.Text = "Status";
            // 
            // cmbx_status
            // 
            this.cmbx_status.FormattingEnabled = true;
            this.cmbx_status.Items.AddRange(new object[] {
            "Delivered",
            "Cancled",
            "Pending",
            "Failed",
            "Completed"});
            this.cmbx_status.Location = new System.Drawing.Point(781, 344);
            this.cmbx_status.Name = "cmbx_status";
            this.cmbx_status.Size = new System.Drawing.Size(267, 21);
            this.cmbx_status.TabIndex = 12;
            // 
            // btn_add_task
            // 
            this.btn_add_task.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_add_task.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add_task.ForeColor = System.Drawing.Color.White;
            this.btn_add_task.Location = new System.Drawing.Point(955, 505);
            this.btn_add_task.Name = "btn_add_task";
            this.btn_add_task.Size = new System.Drawing.Size(93, 32);
            this.btn_add_task.TabIndex = 13;
            this.btn_add_task.Text = "Add Task";
            this.btn_add_task.UseVisualStyleBackColor = false;
            this.btn_add_task.Click += new System.EventHandler(this.btn_add_task_Click);
            // 
            // tasks_record
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1154, 632);
            this.Controls.Add(this.btn_add_task);
            this.Controls.Add(this.cmbx_status);
            this.Controls.Add(this.lbl_status);
            this.Controls.Add(this.dt_end_time);
            this.Controls.Add(this.lbl_end_time);
            this.Controls.Add(this.dt_start_time);
            this.Controls.Add(this.lbl_start_time);
            this.Controls.Add(this.cmbx_emp_cnic);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbx_emp_name);
            this.Controls.Add(this.lbl_emp_name);
            this.Controls.Add(this.txt_task_name);
            this.Controls.Add(this.lbl_task_name);
            this.Controls.Add(this.lbl_tasks);
            this.Name = "tasks_record";
            this.Text = "admin_tasks";
            this.Load += new System.EventHandler(this.tasks_record_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_tasks;
        private System.Windows.Forms.Label lbl_task_name;
        private System.Windows.Forms.TextBox txt_task_name;
        private System.Windows.Forms.Label lbl_emp_name;
        private System.Windows.Forms.ComboBox cmbx_emp_name;
        private System.Windows.Forms.ComboBox cmbx_emp_cnic;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_start_time;
        private System.Windows.Forms.DateTimePicker dt_start_time;
        private System.Windows.Forms.DateTimePicker dt_end_time;
        private System.Windows.Forms.Label lbl_end_time;
        private System.Windows.Forms.Label lbl_status;
        private System.Windows.Forms.ComboBox cmbx_status;
        private System.Windows.Forms.Button btn_add_task;
    }
}