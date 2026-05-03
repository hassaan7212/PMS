namespace PMS
{
    partial class delete_emp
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
            this.txt_emp_cnic = new System.Windows.Forms.TextBox();
            this.txt_emp_name = new System.Windows.Forms.TextBox();
            this.btn_delete = new System.Windows.Forms.Button();
            this.lbl_emp_cnic = new System.Windows.Forms.Label();
            this.lbl_emp_name = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txt_emp_cnic
            // 
            this.txt_emp_cnic.Location = new System.Drawing.Point(546, 349);
            this.txt_emp_cnic.Name = "txt_emp_cnic";
            this.txt_emp_cnic.Size = new System.Drawing.Size(212, 20);
            this.txt_emp_cnic.TabIndex = 21;
            // 
            // txt_emp_name
            // 
            this.txt_emp_name.Location = new System.Drawing.Point(546, 258);
            this.txt_emp_name.Name = "txt_emp_name";
            this.txt_emp_name.Size = new System.Drawing.Size(212, 20);
            this.txt_emp_name.TabIndex = 19;
            // 
            // btn_delete
            // 
            this.btn_delete.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btn_delete.Font = new System.Drawing.Font("High Tower Text", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_delete.ForeColor = System.Drawing.Color.White;
            this.btn_delete.Location = new System.Drawing.Point(656, 452);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(93, 39);
            this.btn_delete.TabIndex = 18;
            this.btn_delete.Text = "Delete";
            this.btn_delete.UseVisualStyleBackColor = false;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // lbl_emp_cnic
            // 
            this.lbl_emp_cnic.AutoSize = true;
            this.lbl_emp_cnic.Font = new System.Drawing.Font("Century Schoolbook", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emp_cnic.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_emp_cnic.Location = new System.Drawing.Point(397, 344);
            this.lbl_emp_cnic.Name = "lbl_emp_cnic";
            this.lbl_emp_cnic.Size = new System.Drawing.Size(88, 25);
            this.lbl_emp_cnic.TabIndex = 14;
            this.lbl_emp_cnic.Text = "CNIC *";
            // 
            // lbl_emp_name
            // 
            this.lbl_emp_name.AutoSize = true;
            this.lbl_emp_name.Font = new System.Drawing.Font("Century Schoolbook", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_emp_name.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lbl_emp_name.Location = new System.Drawing.Point(397, 253);
            this.lbl_emp_name.Name = "lbl_emp_name";
            this.lbl_emp_name.Size = new System.Drawing.Size(92, 25);
            this.lbl_emp_name.TabIndex = 13;
            this.lbl_emp_name.Text = "Name *";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.label1.Location = new System.Drawing.Point(422, 148);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(311, 44);
            this.label1.TabIndex = 12;
            this.label1.Text = "Delete an Employee";
            // 
            // delete_emp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1154, 632);
            this.Controls.Add(this.txt_emp_cnic);
            this.Controls.Add(this.txt_emp_name);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.lbl_emp_cnic);
            this.Controls.Add(this.lbl_emp_name);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.Chartreuse;
            this.Name = "delete_emp";
            this.Text = "delete_emp";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_emp_cnic;
        private System.Windows.Forms.TextBox txt_emp_name;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Label lbl_emp_cnic;
        private System.Windows.Forms.Label lbl_emp_name;
        private System.Windows.Forms.Label label1;
    }
}