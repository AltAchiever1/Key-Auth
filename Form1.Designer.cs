namespace Auth_Check
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblKey = new Label();
            txtKey = new TextBox();
            btnCheck = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblKey
            // 
            lblKey.AutoSize = true;
            lblKey.Location = new Point(12, 15);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(58, 15);
            lblKey.TabIndex = 0;
            lblKey.Text = "Enter Key:";
            // 
            // txtKey
            // 
            txtKey.Location = new Point(76, 12);
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(200, 23);
            txtKey.TabIndex = 1;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(282, 12);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(75, 23);
            btnCheck.TabIndex = 2;
            btnCheck.Text = "Check";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.Location = new Point(76, 42);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(42, 15);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 71);
            Controls.Add(lblStatus);
            Controls.Add(btnCheck);
            Controls.Add(txtKey);
            Controls.Add(lblKey);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Key Auth";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label lblStatus;
    }
}
