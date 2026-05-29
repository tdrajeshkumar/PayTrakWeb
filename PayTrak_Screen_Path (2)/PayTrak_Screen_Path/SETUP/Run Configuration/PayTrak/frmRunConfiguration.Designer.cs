namespace PayTrak
{
    partial class frmRunConfiguration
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
            this.cmdRun = new System.Windows.Forms.Button();
            this.ActivityLog = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmdRun
            // 
            this.cmdRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdRun.Location = new System.Drawing.Point(27, 79);
            this.cmdRun.Name = "cmdRun";
            this.cmdRun.Size = new System.Drawing.Size(70, 23);
            this.cmdRun.TabIndex = 0;
            this.cmdRun.Text = "&RUN";
            this.cmdRun.UseVisualStyleBackColor = true;
            this.cmdRun.Click += new System.EventHandler(this.cmdRun_Click);
            // 
            // ActivityLog
            // 
            this.ActivityLog.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.ActivityLog.Location = new System.Drawing.Point(27, 108);
            this.ActivityLog.Multiline = true;
            this.ActivityLog.Name = "ActivityLog";
            this.ActivityLog.ReadOnly = true;
            this.ActivityLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.ActivityLog.Size = new System.Drawing.Size(429, 167);
            this.ActivityLog.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(386, 281);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(70, 23);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "&X-CLOSE";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmRunConfiguration
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(479, 327);
            this.ControlBox = false;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ActivityLog);
            this.Controls.Add(this.cmdRun);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmRunConfiguration";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "RUN CONFIGURATION";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmRunConfiguration_FormClosing);
            this.Load += new System.EventHandler(this.frmRunConfiguration_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button cmdRun;
        private System.Windows.Forms.TextBox ActivityLog;
        private System.Windows.Forms.Button btnClose;
    }
}