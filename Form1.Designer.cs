namespace PMS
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_assign_tasks = new System.Windows.Forms.Button();
            this.btn_emp_bio = new System.Windows.Forms.Button();
            this.btn_add_emp = new System.Windows.Forms.Button();
            this.btn_delete_emp = new System.Windows.Forms.Button();
            this.btn_update_emp = new System.Windows.Forms.Button();
            this.btn_admin_tasks = new System.Windows.Forms.Button();
            this.btn_report = new System.Windows.Forms.Button();
            this.btn_permution = new System.Windows.Forms.Button();
            this.btn_ranks = new System.Windows.Forms.Button();
            this.btn_tasks = new System.Windows.Forms.Button();
            this.btn_view_emp = new System.Windows.Forms.Button();
            this.parent_panel = new System.Windows.Forms.FlowLayoutPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.parent_panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1370, 78);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Stencil", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(365, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(641, 42);
            this.label1.TabIndex = 2;
            this.label1.Text = "Performance Management System";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.MidnightBlue;
            this.panel2.Controls.Add(this.btn_assign_tasks);
            this.panel2.Controls.Add(this.btn_emp_bio);
            this.panel2.Controls.Add(this.btn_add_emp);
            this.panel2.Controls.Add(this.btn_delete_emp);
            this.panel2.Controls.Add(this.btn_update_emp);
            this.panel2.Controls.Add(this.btn_admin_tasks);
            this.panel2.Controls.Add(this.btn_report);
            this.panel2.Controls.Add(this.btn_permution);
            this.panel2.Controls.Add(this.btn_ranks);
            this.panel2.Controls.Add(this.btn_tasks);
            this.panel2.Controls.Add(this.btn_view_emp);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 78);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 671);
            this.panel2.TabIndex = 1;
            // 
            // btn_assign_tasks
            // 
            this.btn_assign_tasks.BackColor = System.Drawing.Color.Gray;
            this.btn_assign_tasks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_assign_tasks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_assign_tasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_assign_tasks.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_assign_tasks.ForeColor = System.Drawing.Color.White;
            this.btn_assign_tasks.Location = new System.Drawing.Point(0, 472);
            this.btn_assign_tasks.Name = "btn_assign_tasks";
            this.btn_assign_tasks.Size = new System.Drawing.Size(200, 34);
            this.btn_assign_tasks.TabIndex = 12;
            this.btn_assign_tasks.Text = "Assign Tasks";
            this.btn_assign_tasks.UseVisualStyleBackColor = false;
            this.btn_assign_tasks.Visible = false;
            this.btn_assign_tasks.Click += new System.EventHandler(this.btn_assign_tasks_Click);
            // 
            // btn_emp_bio
            // 
            this.btn_emp_bio.BackColor = System.Drawing.Color.Gray;
            this.btn_emp_bio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_emp_bio.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_emp_bio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_emp_bio.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_emp_bio.ForeColor = System.Drawing.Color.White;
            this.btn_emp_bio.Location = new System.Drawing.Point(0, 438);
            this.btn_emp_bio.Name = "btn_emp_bio";
            this.btn_emp_bio.Size = new System.Drawing.Size(200, 34);
            this.btn_emp_bio.TabIndex = 11;
            this.btn_emp_bio.Text = "Employee Bio";
            this.btn_emp_bio.UseVisualStyleBackColor = false;
            this.btn_emp_bio.Visible = false;
            this.btn_emp_bio.Click += new System.EventHandler(this.btn_emp_bio_Click);
            // 
            // btn_add_emp
            // 
            this.btn_add_emp.BackColor = System.Drawing.Color.Gray;
            this.btn_add_emp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_add_emp.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_add_emp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add_emp.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add_emp.ForeColor = System.Drawing.Color.White;
            this.btn_add_emp.Location = new System.Drawing.Point(0, 404);
            this.btn_add_emp.Name = "btn_add_emp";
            this.btn_add_emp.Size = new System.Drawing.Size(200, 34);
            this.btn_add_emp.TabIndex = 10;
            this.btn_add_emp.Text = "Add Employee";
            this.btn_add_emp.UseVisualStyleBackColor = false;
            this.btn_add_emp.Visible = false;
            this.btn_add_emp.Click += new System.EventHandler(this.btn_add_emp_Click_1);
            // 
            // btn_delete_emp
            // 
            this.btn_delete_emp.BackColor = System.Drawing.Color.Gray;
            this.btn_delete_emp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_delete_emp.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_delete_emp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_delete_emp.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delete_emp.ForeColor = System.Drawing.Color.White;
            this.btn_delete_emp.Location = new System.Drawing.Point(0, 370);
            this.btn_delete_emp.Name = "btn_delete_emp";
            this.btn_delete_emp.Size = new System.Drawing.Size(200, 34);
            this.btn_delete_emp.TabIndex = 9;
            this.btn_delete_emp.Text = "Delete Employee";
            this.btn_delete_emp.UseVisualStyleBackColor = false;
            this.btn_delete_emp.Visible = false;
            this.btn_delete_emp.Click += new System.EventHandler(this.btn_delete_emp_Click);
            // 
            // btn_update_emp
            // 
            this.btn_update_emp.BackColor = System.Drawing.Color.Gray;
            this.btn_update_emp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_update_emp.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_update_emp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_update_emp.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_update_emp.ForeColor = System.Drawing.Color.White;
            this.btn_update_emp.Location = new System.Drawing.Point(0, 336);
            this.btn_update_emp.Name = "btn_update_emp";
            this.btn_update_emp.Size = new System.Drawing.Size(200, 34);
            this.btn_update_emp.TabIndex = 8;
            this.btn_update_emp.Text = "Update Employee";
            this.btn_update_emp.UseVisualStyleBackColor = false;
            this.btn_update_emp.Visible = false;
            this.btn_update_emp.Click += new System.EventHandler(this.btn_update_emp_Click);
            // 
            // btn_admin_tasks
            // 
            this.btn_admin_tasks.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_admin_tasks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_admin_tasks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_admin_tasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_admin_tasks.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_admin_tasks.ForeColor = System.Drawing.Color.White;
            this.btn_admin_tasks.Location = new System.Drawing.Point(0, 280);
            this.btn_admin_tasks.Name = "btn_admin_tasks";
            this.btn_admin_tasks.Size = new System.Drawing.Size(200, 56);
            this.btn_admin_tasks.TabIndex = 6;
            this.btn_admin_tasks.Text = "Admin Tasks";
            this.btn_admin_tasks.UseVisualStyleBackColor = false;
            this.btn_admin_tasks.Click += new System.EventHandler(this.btn_admin_tasks_Click_1);
            // 
            // btn_report
            // 
            this.btn_report.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_report.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_report.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_report.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_report.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_report.ForeColor = System.Drawing.Color.White;
            this.btn_report.Location = new System.Drawing.Point(0, 224);
            this.btn_report.Name = "btn_report";
            this.btn_report.Size = new System.Drawing.Size(200, 56);
            this.btn_report.TabIndex = 5;
            this.btn_report.Text = "Reports";
            this.btn_report.UseVisualStyleBackColor = false;
            this.btn_report.Click += new System.EventHandler(this.btn_report_Click);
            // 
            // btn_permution
            // 
            this.btn_permution.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_permution.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_permution.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_permution.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_permution.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_permution.ForeColor = System.Drawing.Color.White;
            this.btn_permution.Location = new System.Drawing.Point(0, 168);
            this.btn_permution.Name = "btn_permution";
            this.btn_permution.Size = new System.Drawing.Size(200, 56);
            this.btn_permution.TabIndex = 3;
            this.btn_permution.Text = "Promotion";
            this.btn_permution.UseVisualStyleBackColor = false;
            // 
            // btn_ranks
            // 
            this.btn_ranks.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_ranks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_ranks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_ranks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ranks.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ranks.ForeColor = System.Drawing.Color.White;
            this.btn_ranks.Location = new System.Drawing.Point(0, 112);
            this.btn_ranks.Name = "btn_ranks";
            this.btn_ranks.Size = new System.Drawing.Size(200, 56);
            this.btn_ranks.TabIndex = 2;
            this.btn_ranks.Text = "Ranks";
            this.btn_ranks.UseVisualStyleBackColor = false;
            // 
            // btn_tasks
            // 
            this.btn_tasks.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_tasks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_tasks.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_tasks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_tasks.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_tasks.ForeColor = System.Drawing.Color.White;
            this.btn_tasks.Location = new System.Drawing.Point(0, 56);
            this.btn_tasks.Name = "btn_tasks";
            this.btn_tasks.Size = new System.Drawing.Size(200, 56);
            this.btn_tasks.TabIndex = 1;
            this.btn_tasks.Text = "Tasks Record";
            this.btn_tasks.UseVisualStyleBackColor = false;
            this.btn_tasks.Click += new System.EventHandler(this.btn_tasks_Click);
            // 
            // btn_view_emp
            // 
            this.btn_view_emp.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_view_emp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_view_emp.Dock = System.Windows.Forms.DockStyle.Top;
            this.btn_view_emp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_view_emp.Font = new System.Drawing.Font("Myanmar Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_view_emp.ForeColor = System.Drawing.Color.White;
            this.btn_view_emp.Location = new System.Drawing.Point(0, 0);
            this.btn_view_emp.Name = "btn_view_emp";
            this.btn_view_emp.Size = new System.Drawing.Size(200, 56);
            this.btn_view_emp.TabIndex = 0;
            this.btn_view_emp.Text = "View Employees";
            this.btn_view_emp.UseVisualStyleBackColor = false;
            this.btn_view_emp.Click += new System.EventHandler(this.btn_view_emp_Click);
            // 
            // parent_panel
            // 
            this.parent_panel.AutoScroll = true;
            this.parent_panel.Controls.Add(this.pictureBox1);
            this.parent_panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.parent_panel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.parent_panel.Location = new System.Drawing.Point(200, 78);
            this.parent_panel.Name = "parent_panel";
            this.parent_panel.Size = new System.Drawing.Size(1170, 671);
            this.parent_panel.TabIndex = 2;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::PMS.Properties.Resources.Performance_Management_ezgif_com_webp_to_jpg_converter;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1167, 577);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.parent_panel);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.parent_panel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_view_emp;
        private System.Windows.Forms.Button btn_report;
        private System.Windows.Forms.Button btn_permution;
        private System.Windows.Forms.Button btn_ranks;
        private System.Windows.Forms.Button btn_delete_emp;
        private System.Windows.Forms.Button btn_update_emp;
        private System.Windows.Forms.Button btn_admin_tasks;
        private System.Windows.Forms.FlowLayoutPanel parent_panel;
        private System.Windows.Forms.Button btn_add_emp;
        private System.Windows.Forms.Button btn_emp_bio;
        private System.Windows.Forms.Button btn_assign_tasks;
        private System.Windows.Forms.Button btn_tasks;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

