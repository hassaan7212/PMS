namespace PMS.UI
{
    partial class reward_table_data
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
            this.heading = new System.Windows.Forms.Label();
            this.salary = new System.Windows.Forms.Label();
            this.txt_salary = new System.Windows.Forms.TextBox();
            this.txt_rank = new System.Windows.Forms.TextBox();
            this.lbl_rank = new System.Windows.Forms.Label();
            this.txt_serv_duration = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_save_reward_table = new System.Windows.Forms.Button();
            this.txt_cnic = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // heading
            // 
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Modern No. 20", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.heading.Location = new System.Drawing.Point(100, 52);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(237, 25);
            this.heading.TabIndex = 0;
            this.heading.Text = "Service Related Data";
            // 
            // salary
            // 
            this.salary.AutoSize = true;
            this.salary.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salary.Location = new System.Drawing.Point(71, 191);
            this.salary.Name = "salary";
            this.salary.Size = new System.Drawing.Size(52, 19);
            this.salary.TabIndex = 1;
            this.salary.Text = "Salary";
            // 
            // txt_salary
            // 
            this.txt_salary.Location = new System.Drawing.Point(163, 191);
            this.txt_salary.Name = "txt_salary";
            this.txt_salary.Size = new System.Drawing.Size(200, 20);
            this.txt_salary.TabIndex = 2;
            // 
            // txt_rank
            // 
            this.txt_rank.Location = new System.Drawing.Point(163, 275);
            this.txt_rank.Name = "txt_rank";
            this.txt_rank.Size = new System.Drawing.Size(200, 20);
            this.txt_rank.TabIndex = 4;
            // 
            // lbl_rank
            // 
            this.lbl_rank.AutoSize = true;
            this.lbl_rank.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_rank.Location = new System.Drawing.Point(71, 275);
            this.lbl_rank.Name = "lbl_rank";
            this.lbl_rank.Size = new System.Drawing.Size(46, 19);
            this.lbl_rank.TabIndex = 3;
            this.lbl_rank.Text = "Rank";
            // 
            // txt_serv_duration
            // 
            this.txt_serv_duration.Location = new System.Drawing.Point(163, 363);
            this.txt_serv_duration.Name = "txt_serv_duration";
            this.txt_serv_duration.Size = new System.Drawing.Size(200, 20);
            this.txt_serv_duration.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(71, 345);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 38);
            this.label1.TabIndex = 5;
            this.label1.Text = "Service\r\nDuration";
            // 
            // btn_save_reward_table
            // 
            this.btn_save_reward_table.Location = new System.Drawing.Point(288, 435);
            this.btn_save_reward_table.Name = "btn_save_reward_table";
            this.btn_save_reward_table.Size = new System.Drawing.Size(75, 23);
            this.btn_save_reward_table.TabIndex = 7;
            this.btn_save_reward_table.Text = "Save";
            this.btn_save_reward_table.UseVisualStyleBackColor = true;
            this.btn_save_reward_table.Click += new System.EventHandler(this.btn_save_reward_table_Click);
            // 
            // txt_cnic
            // 
            this.txt_cnic.Location = new System.Drawing.Point(163, 114);
            this.txt_cnic.Name = "txt_cnic";
            this.txt_cnic.Size = new System.Drawing.Size(200, 20);
            this.txt_cnic.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(71, 114);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 19);
            this.label2.TabIndex = 8;
            this.label2.Text = "CNIC Again";
            // 
            // reward_table_data
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 511);
            this.Controls.Add(this.txt_cnic);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_save_reward_table);
            this.Controls.Add(this.txt_serv_duration);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_rank);
            this.Controls.Add(this.lbl_rank);
            this.Controls.Add(this.txt_salary);
            this.Controls.Add(this.salary);
            this.Controls.Add(this.heading);
            this.Name = "reward_table_data";
            this.Text = "reward_table_data";
            this.Load += new System.EventHandler(this.reward_table_data_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label salary;
        private System.Windows.Forms.TextBox txt_salary;
        private System.Windows.Forms.TextBox txt_rank;
        private System.Windows.Forms.Label lbl_rank;
        private System.Windows.Forms.TextBox txt_serv_duration;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_save_reward_table;
        private System.Windows.Forms.TextBox txt_cnic;
        private System.Windows.Forms.Label label2;
    }
}