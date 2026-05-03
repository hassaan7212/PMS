namespace PMS.UI
{
    partial class Upload_file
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
            this.txt_file_name = new System.Windows.Forms.TextBox();
            this.btn_upload_file = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_save_file = new System.Windows.Forms.Button();
            this.dt_submit_task = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // txt_file_name
            // 
            this.txt_file_name.BackColor = System.Drawing.Color.White;
            this.txt_file_name.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_file_name.Location = new System.Drawing.Point(65, 147);
            this.txt_file_name.Multiline = true;
            this.txt_file_name.Name = "txt_file_name";
            this.txt_file_name.ReadOnly = true;
            this.txt_file_name.Size = new System.Drawing.Size(185, 62);
            this.txt_file_name.TabIndex = 0;
            // 
            // btn_upload_file
            // 
            this.btn_upload_file.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_upload_file.Location = new System.Drawing.Point(35, 286);
            this.btn_upload_file.Name = "btn_upload_file";
            this.btn_upload_file.Size = new System.Drawing.Size(75, 23);
            this.btn_upload_file.TabIndex = 1;
            this.btn_upload_file.Text = "Upload";
            this.btn_upload_file.UseVisualStyleBackColor = true;
            this.btn_upload_file.Click += new System.EventHandler(this.btn_upload_file_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(81, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "Upload The File";
            // 
            // btn_save_file
            // 
            this.btn_save_file.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save_file.Location = new System.Drawing.Point(205, 286);
            this.btn_save_file.Name = "btn_save_file";
            this.btn_save_file.Size = new System.Drawing.Size(75, 23);
            this.btn_save_file.TabIndex = 3;
            this.btn_save_file.Text = "Save";
            this.btn_save_file.UseVisualStyleBackColor = true;
            this.btn_save_file.Click += new System.EventHandler(this.btn_save_file_Click);
            // 
            // dt_submit_task
            // 
            this.dt_submit_task.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dt_submit_task.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dt_submit_task.Location = new System.Drawing.Point(65, 89);
            this.dt_submit_task.Name = "dt_submit_task";
            this.dt_submit_task.Size = new System.Drawing.Size(185, 20);
            this.dt_submit_task.TabIndex = 4;
            this.dt_submit_task.ValueChanged += new System.EventHandler(this.dt_submit_task_ValueChanged);
            // 
            // Upload_file
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(314, 411);
            this.Controls.Add(this.dt_submit_task);
            this.Controls.Add(this.btn_save_file);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_upload_file);
            this.Controls.Add(this.txt_file_name);
            this.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Upload_file";
            this.Text = "Upload_file";
            this.Load += new System.EventHandler(this.Upload_file_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_file_name;
        private System.Windows.Forms.Button btn_upload_file;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_save_file;
        private System.Windows.Forms.DateTimePicker dt_submit_task;
    }
}