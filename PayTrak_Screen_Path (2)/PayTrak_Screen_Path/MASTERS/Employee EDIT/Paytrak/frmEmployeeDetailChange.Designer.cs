namespace PayTrak
{
    partial class frmEmployeeDetailChange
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
            this.txtNewEmpCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtOldEmpCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmdUpdate = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtNewEmpCode
            // 
            this.txtNewEmpCode.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtNewEmpCode.Location = new System.Drawing.Point(97, 124);
            this.txtNewEmpCode.MaxLength = 20;
            this.txtNewEmpCode.Name = "txtNewEmpCode";
            this.txtNewEmpCode.Size = new System.Drawing.Size(117, 22);
            this.txtNewEmpCode.TabIndex = 203;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label2.Location = new System.Drawing.Point(32, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 205;
            this.label2.Text = "Gl.Code";
            // 
            // txtOldEmpCode
            // 
            this.txtOldEmpCode.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.txtOldEmpCode.Location = new System.Drawing.Point(97, 93);
            this.txtOldEmpCode.MaxLength = 20;
            this.txtOldEmpCode.Name = "txtOldEmpCode";
            this.txtOldEmpCode.Size = new System.Drawing.Size(117, 22);
            this.txtOldEmpCode.TabIndex = 202;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.label1.Location = new System.Drawing.Point(32, 96);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 204;
            this.label1.Text = "Emp.Code";
            // 
            // cmdUpdate
            // 
            this.cmdUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdUpdate.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.cmdUpdate.Location = new System.Drawing.Point(97, 171);
            this.cmdUpdate.Name = "cmdUpdate";
            this.cmdUpdate.Size = new System.Drawing.Size(70, 28);
            this.cmdUpdate.TabIndex = 206;
            this.cmdUpdate.Text = "&UPDATE";
            this.cmdUpdate.UseVisualStyleBackColor = true;
            this.cmdUpdate.Click += new System.EventHandler(this.cmdUpdate_Click);
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.button1.Location = new System.Drawing.Point(173, 171);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(70, 28);
            this.button1.TabIndex = 207;
            this.button1.Text = "&X-CLOSE";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // frmEmployeeDetailChange
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(486, 404);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cmdUpdate);
            this.Controls.Add(this.txtNewEmpCode);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtOldEmpCode);
            this.Controls.Add(this.label1);
            this.Name = "frmEmployeeDetailChange";
            this.Text = "Employee Detail Change";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmEmployeeDetailChange_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNewEmpCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtOldEmpCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button cmdUpdate;
        private System.Windows.Forms.Button button1;
    }
}