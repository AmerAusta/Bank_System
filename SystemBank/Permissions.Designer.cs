namespace SystemBank
{
    partial class frmPermissions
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
            this.btnAddPermissions = new System.Windows.Forms.Button();
            this.ckbTransactions = new System.Windows.Forms.CheckBox();
            this.ckbDeleteClient = new System.Windows.Forms.CheckBox();
            this.ckbAddClient = new System.Windows.Forms.CheckBox();
            this.ckbMangeUsers = new System.Windows.Forms.CheckBox();
            this.ckbUpdateClient = new System.Windows.Forms.CheckBox();
            this.ckbAllPermissions = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnAddPermissions
            // 
            this.btnAddPermissions.Font = new System.Drawing.Font("Lucida Fax", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.btnAddPermissions.Location = new System.Drawing.Point(32, 166);
            this.btnAddPermissions.Name = "btnAddPermissions";
            this.btnAddPermissions.Size = new System.Drawing.Size(200, 42);
            this.btnAddPermissions.TabIndex = 37;
            this.btnAddPermissions.Text = "Add Permissions";
            this.btnAddPermissions.UseVisualStyleBackColor = true;
            this.btnAddPermissions.Click += new System.EventHandler(this.btnAddPermissions_Click);
            // 
            // ckbTransactions
            // 
            this.ckbTransactions.AutoSize = true;
            this.ckbTransactions.Location = new System.Drawing.Point(146, 127);
            this.ckbTransactions.Name = "ckbTransactions";
            this.ckbTransactions.Size = new System.Drawing.Size(86, 17);
            this.ckbTransactions.TabIndex = 36;
            this.ckbTransactions.Text = "Transsctions";
            this.ckbTransactions.UseVisualStyleBackColor = true;
            // 
            // ckbDeleteClient
            // 
            this.ckbDeleteClient.AutoSize = true;
            this.ckbDeleteClient.Location = new System.Drawing.Point(146, 73);
            this.ckbDeleteClient.Name = "ckbDeleteClient";
            this.ckbDeleteClient.Size = new System.Drawing.Size(87, 17);
            this.ckbDeleteClient.TabIndex = 35;
            this.ckbDeleteClient.Text = "Delete Client";
            this.ckbDeleteClient.UseVisualStyleBackColor = true;
            // 
            // ckbAddClient
            // 
            this.ckbAddClient.AutoSize = true;
            this.ckbAddClient.Location = new System.Drawing.Point(146, 19);
            this.ckbAddClient.Name = "ckbAddClient";
            this.ckbAddClient.Size = new System.Drawing.Size(75, 17);
            this.ckbAddClient.TabIndex = 34;
            this.ckbAddClient.Text = "Add Client";
            this.ckbAddClient.UseVisualStyleBackColor = true;
            // 
            // ckbMangeUsers
            // 
            this.ckbMangeUsers.AutoSize = true;
            this.ckbMangeUsers.Location = new System.Drawing.Point(17, 127);
            this.ckbMangeUsers.Name = "ckbMangeUsers";
            this.ckbMangeUsers.Size = new System.Drawing.Size(88, 17);
            this.ckbMangeUsers.TabIndex = 33;
            this.ckbMangeUsers.Text = "Mange Users";
            this.ckbMangeUsers.UseVisualStyleBackColor = true;
            // 
            // ckbUpdateClient
            // 
            this.ckbUpdateClient.AutoSize = true;
            this.ckbUpdateClient.Location = new System.Drawing.Point(17, 73);
            this.ckbUpdateClient.Name = "ckbUpdateClient";
            this.ckbUpdateClient.Size = new System.Drawing.Size(91, 17);
            this.ckbUpdateClient.TabIndex = 32;
            this.ckbUpdateClient.Text = "Update Client";
            this.ckbUpdateClient.UseVisualStyleBackColor = true;
            // 
            // ckbAllPermissions
            // 
            this.ckbAllPermissions.AutoSize = true;
            this.ckbAllPermissions.Location = new System.Drawing.Point(17, 19);
            this.ckbAllPermissions.Name = "ckbAllPermissions";
            this.ckbAllPermissions.Size = new System.Drawing.Size(95, 17);
            this.ckbAllPermissions.TabIndex = 31;
            this.ckbAllPermissions.Text = "All Permissions";
            this.ckbAllPermissions.UseVisualStyleBackColor = true;
            this.ckbAllPermissions.CheckedChanged += new System.EventHandler(this.ckbAllPermissions_CheckedChanged);
            // 
            // frmPermissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleTurquoise;
            this.ClientSize = new System.Drawing.Size(266, 232);
            this.Controls.Add(this.btnAddPermissions);
            this.Controls.Add(this.ckbTransactions);
            this.Controls.Add(this.ckbDeleteClient);
            this.Controls.Add(this.ckbAddClient);
            this.Controls.Add(this.ckbMangeUsers);
            this.Controls.Add(this.ckbUpdateClient);
            this.Controls.Add(this.ckbAllPermissions);
            this.Name = "frmPermissions";
            this.Text = "Permissions";
            this.Load += new System.EventHandler(this.frmPermissions_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAddPermissions;
        private System.Windows.Forms.CheckBox ckbTransactions;
        private System.Windows.Forms.CheckBox ckbDeleteClient;
        private System.Windows.Forms.CheckBox ckbAddClient;
        private System.Windows.Forms.CheckBox ckbMangeUsers;
        private System.Windows.Forms.CheckBox ckbUpdateClient;
        private System.Windows.Forms.CheckBox ckbAllPermissions;
    }
}