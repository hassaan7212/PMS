namespace PMS
{
    partial class add_emp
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
            this.lbl_emp_name = new System.Windows.Forms.Label();
            this.lbl_emp_cnic = new System.Windows.Forms.Label();
            this.lbl_phone_emp = new System.Windows.Forms.Label();
            this.lbl_emp_email = new System.Windows.Forms.Label();
            this.lbl_emp_quali = new System.Windows.Forms.Label();
            this.btn_add = new System.Windows.Forms.Button();
            this.txt_emp_name = new System.Windows.Forms.TextBox();
            this.txt_emp_phone = new System.Windows.Forms.TextBox();
            this.txt_emp_cnic = new System.Windows.Forms.TextBox();
            this.txt_emp_quali = new System.Windows.Forms.TextBox();
            this.txt_emp_email = new System.Windows.Forms.TextBox();
            this.btn_reward_table_data = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Location = new System.Drawing.Point(420, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(314, 44);
            this.label1.TabIndex = 0;
            this.label1.Text = "Add New Employee";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbl_emp_name
            // 
            this.lbl_emp_name.AutoSize = true;
            this.lbl_emp_name.Font = new System.Drawing.Font("Century Schoolbook", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emp_name.Location = new System.Drawing.Point(153, 162);
            this.lbl_emp_name.Name = "lbl_emp_name";
            this.lbl_emp_name.Size = new System.Drawing.Size(92, 25);
            this.lbl_emp_name.TabIndex = 1;
            this.lbl_emp_name.Text = "Name *";
            // 
            // lbl_emp_cnic
            // 
            this.lbl_emp_cnic.AutoSize = true;
            this.lbl_emp_cnic.Font = new System.Drawing.Font("Century Schoolbook", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emp_cnic.Location = new System.Drawing.Point(153, 253);
            this.lbl_emp_cnic.Name = "lbl_emp_cnic";
            this.lbl_emp_cnic.Size = new System.Drawing.Size(88, 25);
            this.lbl_emp_cnic.TabIndex = 2;
            this.lbl_emp_cnic.Text = "CNIC *";
            // 
            // lbl_phone_emp
            // 
            this.lbl_phone_emp.AutoSize = true;
            this.lbl_phone_emp.Font = new System.Drawing.Font("Century Schoolbook", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_phone_emp.Location = new System.Drawing.Point(153, 341);
            this.lbl_phone_emp.Name = "lbl_phone_emp";
            this.lbl_phone_emp.Size = new System.Drawing.Size(136, 25);
            this.lbl_phone_emp.TabIndex = 3;
            this.lbl_phone_emp.Text = "Phone_no *";
            // 
            // lbl_emp_email
            // 
            this.lbl_emp_email.AutoSize = true;
            this.lbl_emp_email.Font = new System.Drawing.Font("Century Schoolbook", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emp_email.Location = new System.Drawing.Point(579, 162);
            this.lbl_emp_email.Name = "lbl_emp_email";
            this.lbl_emp_email.Size = new System.Drawing.Size(93, 25);
            this.lbl_emp_email.TabIndex = 4;
            this.lbl_emp_email.Text = "Email *";
            // 
            // lbl_emp_quali
            // 
            this.lbl_emp_quali.AutoSize = true;
            this.lbl_emp_quali.Font = new System.Drawing.Font("Century Schoolbook", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emp_quali.Location = new System.Drawing.Point(579, 253);
            this.lbl_emp_quali.Name = "lbl_emp_quali";
            this.lbl_emp_quali.Size = new System.Drawing.Size(174, 25);
            this.lbl_emp_quali.TabIndex = 5;
            this.lbl_emp_quali.Text = "Qualification *";
            // 
            // btn_add
            // 
            this.btn_add.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_add.Font = new System.Drawing.Font("High Tower Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_add.ForeColor = System.Drawing.Color.White;
            this.btn_add.Location = new System.Drawing.Point(899, 438);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(93, 39);
            this.btn_add.TabIndex = 6;
            this.btn_add.Text = "Add ";
            this.btn_add.UseVisualStyleBackColor = false;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // txt_emp_name
            // 
            this.txt_emp_name.Location = new System.Drawing.Point(302, 167);
            this.txt_emp_name.Name = "txt_emp_name";
            this.txt_emp_name.Size = new System.Drawing.Size(212, 20);
            this.txt_emp_name.TabIndex = 7;
            this.txt_emp_name.TextChanged += new System.EventHandler(this.txt_emp_name_TextChanged);
            // 
            // txt_emp_phone
            // 
            this.txt_emp_phone.Location = new System.Drawing.Point(302, 347);
            this.txt_emp_phone.Name = "txt_emp_phone";
            this.txt_emp_phone.Size = new System.Drawing.Size(212, 20);
            this.txt_emp_phone.TabIndex = 8;
            // 
            // txt_emp_cnic
            // 
            this.txt_emp_cnic.Location = new System.Drawing.Point(302, 258);
            this.txt_emp_cnic.Name = "txt_emp_cnic";
            this.txt_emp_cnic.Size = new System.Drawing.Size(212, 20);
            this.txt_emp_cnic.TabIndex = 9;
            // 
            // txt_emp_quali
            // 
            this.txt_emp_quali.Location = new System.Drawing.Point(789, 258);
            this.txt_emp_quali.Name = "txt_emp_quali";
            this.txt_emp_quali.Size = new System.Drawing.Size(212, 20);
            this.txt_emp_quali.TabIndex = 11;
            // 
            // txt_emp_email
            // 
            this.txt_emp_email.Location = new System.Drawing.Point(789, 167);
            this.txt_emp_email.Name = "txt_emp_email";
            this.txt_emp_email.Size = new System.Drawing.Size(212, 20);
            this.txt_emp_email.TabIndex = 10;
            // 
            // btn_reward_table_data
            // 
            this.btn_reward_table_data.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_reward_table_data.Font = new System.Drawing.Font("High Tower Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_reward_table_data.ForeColor = System.Drawing.Color.White;
            this.btn_reward_table_data.Location = new System.Drawing.Point(899, 483);
            this.btn_reward_table_data.Name = "btn_reward_table_data";
            this.btn_reward_table_data.Size = new System.Drawing.Size(93, 39);
            this.btn_reward_table_data.TabIndex = 12;
            this.btn_reward_table_data.Text = "Click";
            this.btn_reward_table_data.UseVisualStyleBackColor = false;
            this.btn_reward_table_data.Click += new System.EventHandler(this.btn_reward_table_data_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Schoolbook", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(673, 490);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(216, 25);
            this.label2.TabIndex = 13;
            this.label2.Text = "For further details";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // add_emp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1154, 632);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btn_reward_table_data);
            this.Controls.Add(this.txt_emp_quali);
            this.Controls.Add(this.txt_emp_email);
            this.Controls.Add(this.txt_emp_cnic);
            this.Controls.Add(this.txt_emp_phone);
            this.Controls.Add(this.txt_emp_name);
            this.Controls.Add(this.btn_add);
            this.Controls.Add(this.lbl_emp_quali);
            this.Controls.Add(this.lbl_emp_email);
            this.Controls.Add(this.lbl_phone_emp);
            this.Controls.Add(this.lbl_emp_cnic);
            this.Controls.Add(this.lbl_emp_name);
            this.Controls.Add(this.label1);
            this.Name = "add_emp";
            this.Text = "add_emp";
            this.Load += new System.EventHandler(this.add_emp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_emp_name;
        private System.Windows.Forms.Label lbl_emp_cnic;
        private System.Windows.Forms.Label lbl_phone_emp;
        private System.Windows.Forms.Label lbl_emp_email;
        private System.Windows.Forms.Label lbl_emp_quali;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.TextBox txt_emp_name;
        private System.Windows.Forms.TextBox txt_emp_phone;
        private System.Windows.Forms.TextBox txt_emp_cnic;
        private System.Windows.Forms.TextBox txt_emp_quali;
        private System.Windows.Forms.TextBox txt_emp_email;
        private System.Windows.Forms.Button btn_reward_table_data;
        private System.Windows.Forms.Label label2;
    }
}