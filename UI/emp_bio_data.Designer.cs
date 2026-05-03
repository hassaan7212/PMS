namespace PMS.UI
{
    partial class emp_bio_data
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
            this.txt_bio_search = new System.Windows.Forms.TextBox();
            this.lbl_search = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_bio_name = new System.Windows.Forms.TextBox();
            this.txt_bio_email = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_bio_phone = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_bio_cnic = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_bio_serv_dur = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_bio_salary = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_bio_rank = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_bio_quali = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_bio_task_name = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.dt_end_task = new System.Windows.Forms.DateTimePicker();
            this.dt_start_task = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Location = new System.Drawing.Point(216, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(336, 44);
            this.label1.TabIndex = 1;
            this.label1.Text = "Bio Data of Employee";
            // 
            // txt_bio_search
            // 
            this.txt_bio_search.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_search.Location = new System.Drawing.Point(742, 48);
            this.txt_bio_search.Name = "txt_bio_search";
            this.txt_bio_search.Size = new System.Drawing.Size(242, 26);
            this.txt_bio_search.TabIndex = 2;
            this.txt_bio_search.TextChanged += new System.EventHandler(this.txt_bio_search_TextChanged);
            // 
            // lbl_search
            // 
            this.lbl_search.AutoSize = true;
            this.lbl_search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_search.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_search.Location = new System.Drawing.Point(990, 54);
            this.lbl_search.Name = "lbl_search";
            this.lbl_search.Size = new System.Drawing.Size(99, 19);
            this.lbl_search.TabIndex = 3;
            this.lbl_search.Text = "Search CNIC";
            this.lbl_search.Click += new System.EventHandler(this.lbl_search_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(161, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 22);
            this.label2.TabIndex = 4;
            this.label2.Text = "Name";
            this.label2.Visible = false;
            // 
            // txt_bio_name
            // 
            this.txt_bio_name.BackColor = System.Drawing.Color.White;
            this.txt_bio_name.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_name.Location = new System.Drawing.Point(291, 129);
            this.txt_bio_name.Name = "txt_bio_name";
            this.txt_bio_name.ReadOnly = true;
            this.txt_bio_name.Size = new System.Drawing.Size(216, 29);
            this.txt_bio_name.TabIndex = 5;
            this.txt_bio_name.Visible = false;
            // 
            // txt_bio_email
            // 
            this.txt_bio_email.BackColor = System.Drawing.Color.White;
            this.txt_bio_email.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_email.Location = new System.Drawing.Point(291, 201);
            this.txt_bio_email.Name = "txt_bio_email";
            this.txt_bio_email.ReadOnly = true;
            this.txt_bio_email.Size = new System.Drawing.Size(216, 29);
            this.txt_bio_email.TabIndex = 7;
            this.txt_bio_email.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(161, 208);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 22);
            this.label3.TabIndex = 6;
            this.label3.Text = "Email";
            this.label3.Visible = false;
            // 
            // txt_bio_phone
            // 
            this.txt_bio_phone.BackColor = System.Drawing.Color.White;
            this.txt_bio_phone.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_phone.Location = new System.Drawing.Point(745, 201);
            this.txt_bio_phone.Name = "txt_bio_phone";
            this.txt_bio_phone.ReadOnly = true;
            this.txt_bio_phone.Size = new System.Drawing.Size(216, 29);
            this.txt_bio_phone.TabIndex = 11;
            this.txt_bio_phone.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(590, 208);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 22);
            this.label4.TabIndex = 10;
            this.label4.Text = "Phone";
            this.label4.Visible = false;
            // 
            // txt_bio_cnic
            // 
            this.txt_bio_cnic.BackColor = System.Drawing.Color.White;
            this.txt_bio_cnic.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_cnic.Location = new System.Drawing.Point(745, 129);
            this.txt_bio_cnic.Name = "txt_bio_cnic";
            this.txt_bio_cnic.ReadOnly = true;
            this.txt_bio_cnic.Size = new System.Drawing.Size(216, 29);
            this.txt_bio_cnic.TabIndex = 9;
            this.txt_bio_cnic.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(590, 136);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 22);
            this.label5.TabIndex = 8;
            this.label5.Text = "Cnic";
            this.label5.Visible = false;
            // 
            // txt_bio_serv_dur
            // 
            this.txt_bio_serv_dur.BackColor = System.Drawing.Color.White;
            this.txt_bio_serv_dur.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_serv_dur.Location = new System.Drawing.Point(744, 349);
            this.txt_bio_serv_dur.Name = "txt_bio_serv_dur";
            this.txt_bio_serv_dur.ReadOnly = true;
            this.txt_bio_serv_dur.Size = new System.Drawing.Size(216, 29);
            this.txt_bio_serv_dur.TabIndex = 19;
            this.txt_bio_serv_dur.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(589, 356);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(120, 22);
            this.label6.TabIndex = 18;
            this.label6.Text = "Serv_Duration";
            this.label6.Visible = false;
            // 
            // txt_bio_salary
            // 
            this.txt_bio_salary.BackColor = System.Drawing.Color.White;
            this.txt_bio_salary.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_salary.Location = new System.Drawing.Point(744, 277);
            this.txt_bio_salary.Name = "txt_bio_salary";
            this.txt_bio_salary.ReadOnly = true;
            this.txt_bio_salary.Size = new System.Drawing.Size(216, 29);
            this.txt_bio_salary.TabIndex = 17;
            this.txt_bio_salary.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(589, 284);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 22);
            this.label7.TabIndex = 16;
            this.label7.Text = "Salary";
            this.label7.Visible = false;
            // 
            // txt_bio_rank
            // 
            this.txt_bio_rank.BackColor = System.Drawing.Color.White;
            this.txt_bio_rank.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_rank.Location = new System.Drawing.Point(290, 349);
            this.txt_bio_rank.Name = "txt_bio_rank";
            this.txt_bio_rank.ReadOnly = true;
            this.txt_bio_rank.Size = new System.Drawing.Size(216, 29);
            this.txt_bio_rank.TabIndex = 15;
            this.txt_bio_rank.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(160, 356);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 22);
            this.label8.TabIndex = 14;
            this.label8.Text = "Rank";
            this.label8.Visible = false;
            // 
            // txt_bio_quali
            // 
            this.txt_bio_quali.BackColor = System.Drawing.Color.White;
            this.txt_bio_quali.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_quali.Location = new System.Drawing.Point(290, 277);
            this.txt_bio_quali.Name = "txt_bio_quali";
            this.txt_bio_quali.ReadOnly = true;
            this.txt_bio_quali.Size = new System.Drawing.Size(216, 29);
            this.txt_bio_quali.TabIndex = 13;
            this.txt_bio_quali.Visible = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(160, 284);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(106, 22);
            this.label9.TabIndex = 12;
            this.label9.Text = "Qualification";
            this.label9.Visible = false;
            // 
            // txt_bio_task_name
            // 
            this.txt_bio_task_name.BackColor = System.Drawing.Color.White;
            this.txt_bio_task_name.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_bio_task_name.Location = new System.Drawing.Point(290, 427);
            this.txt_bio_task_name.Name = "txt_bio_task_name";
            this.txt_bio_task_name.ReadOnly = true;
            this.txt_bio_task_name.Size = new System.Drawing.Size(216, 29);
            this.txt_bio_task_name.TabIndex = 21;
            this.txt_bio_task_name.Visible = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(160, 434);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(117, 22);
            this.label11.TabIndex = 20;
            this.label11.Text = "Assigned Task";
            this.label11.Visible = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(160, 514);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(122, 22);
            this.label12.TabIndex = 26;
            this.label12.Text = "Task End Time";
            this.label12.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(590, 434);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(129, 22);
            this.label13.TabIndex = 24;
            this.label13.Text = "Task Start Time";
            this.label13.Visible = false;
            // 
            // dt_end_task
            // 
            this.dt_end_task.Enabled = false;
            this.dt_end_task.Location = new System.Drawing.Point(291, 514);
            this.dt_end_task.Name = "dt_end_task";
            this.dt_end_task.Size = new System.Drawing.Size(215, 20);
            this.dt_end_task.TabIndex = 27;
            this.dt_end_task.Visible = false;
            // 
            // dt_start_task
            // 
            this.dt_start_task.Enabled = false;
            this.dt_start_task.Location = new System.Drawing.Point(742, 430);
            this.dt_start_task.Name = "dt_start_task";
            this.dt_start_task.Size = new System.Drawing.Size(215, 20);
            this.dt_start_task.TabIndex = 28;
            this.dt_start_task.Value = new System.DateTime(2025, 4, 24, 16, 10, 17, 0);
            this.dt_start_task.Visible = false;
            // 
            // emp_bio_data
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1154, 632);
            this.Controls.Add(this.dt_start_task);
            this.Controls.Add(this.dt_end_task);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.txt_bio_task_name);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txt_bio_serv_dur);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_bio_salary);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txt_bio_rank);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txt_bio_quali);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txt_bio_phone);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txt_bio_cnic);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txt_bio_email);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_bio_name);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_search);
            this.Controls.Add(this.txt_bio_search);
            this.Controls.Add(this.label1);
            this.Name = "emp_bio_data";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "emp_bio_data";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.emp_bio_data_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_bio_search;
        private System.Windows.Forms.Label lbl_search;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_bio_name;
        private System.Windows.Forms.TextBox txt_bio_email;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_bio_phone;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_bio_cnic;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_bio_serv_dur;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_bio_salary;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_bio_rank;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_bio_quali;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_bio_task_name;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker dt_end_task;
        private System.Windows.Forms.DateTimePicker dt_start_task;
    }
}