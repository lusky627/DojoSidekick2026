namespace DojoSidekick
{
    partial class frmStudentReport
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
            this.components = new System.ComponentModel.Container();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.dojoSidekickData1 = new DojoSidekick.DojoSidekickData();
            this.tblStudentsWithMemberTypesTableAdapter1 = new DojoSidekick.DojoSidekickDataTableAdapters.tblStudentsWithMemberTypesTableAdapter();
            this.tblStudentsWithMemberTypesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnEmail = new System.Windows.Forms.Button();
            this.txtDistribution = new System.Windows.Forms.TextBox();
            this.lblDistribution = new System.Windows.Forms.Label();
            this.btnSaveDefaultEmail = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickData1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsWithMemberTypesBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "DojoSidekick.Reports.rptStudents4.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(21, 145);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1439, 553);
            this.reportViewer1.TabIndex = 0;
            this.reportViewer1.Load += new System.EventHandler(this.reportViewer1_Load);
            // 
            // dojoSidekickData1
            // 
            this.dojoSidekickData1.DataSetName = "DojoSidekickData";
            this.dojoSidekickData1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblStudentsWithMemberTypesTableAdapter1
            // 
            this.tblStudentsWithMemberTypesTableAdapter1.ClearBeforeFill = true;
            // 
            // tblStudentsWithMemberTypesBindingSource
            // 
            this.tblStudentsWithMemberTypesBindingSource.DataMember = "tblStudentsWithMemberTypes";
            this.tblStudentsWithMemberTypesBindingSource.DataSource = this.dojoSidekickData1;
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Image = global::DojoSidekick.Properties.Resources.printer;
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrint.Location = new System.Drawing.Point(21, 12);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(87, 81);
            this.btnPrint.TabIndex = 207;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.MouseClick += new System.Windows.Forms.MouseEventHandler(this.btnPrint_MouseClick);
            // 
            // btnExit
            // 
            this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnExit.BackColor = System.Drawing.SystemColors.Control;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnExit.Location = new System.Drawing.Point(1363, 17);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(97, 76);
            this.btnExit.TabIndex = 208;
            this.btnExit.Text = "Close";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnEmail
            // 
            this.btnEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmail.Image = global::DojoSidekick.Properties.Resources.Email;
            this.btnEmail.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEmail.Location = new System.Drawing.Point(123, 12);
            this.btnEmail.Name = "btnEmail";
            this.btnEmail.Size = new System.Drawing.Size(87, 81);
            this.btnEmail.TabIndex = 207;
            this.btnEmail.Text = "Email";
            this.btnEmail.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEmail.UseVisualStyleBackColor = true;
            this.btnEmail.Click += new System.EventHandler(this.btnEmail_Click);
            // 
            // txtDistribution
            // 
            this.txtDistribution.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDistribution.Location = new System.Drawing.Point(351, 45);
            this.txtDistribution.Name = "txtDistribution";
            this.txtDistribution.Size = new System.Drawing.Size(988, 29);
            this.txtDistribution.TabIndex = 209;
            // 
            // lblDistribution
            // 
            this.lblDistribution.AutoSize = true;
            this.lblDistribution.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDistribution.Location = new System.Drawing.Point(238, 45);
            this.lblDistribution.Name = "lblDistribution";
            this.lblDistribution.Size = new System.Drawing.Size(107, 24);
            this.lblDistribution.TabIndex = 210;
            this.lblDistribution.Text = "Distribution:";
            // 
            // btnSaveDefaultEmail
            // 
            this.btnSaveDefaultEmail.Location = new System.Drawing.Point(1231, 80);
            this.btnSaveDefaultEmail.Name = "btnSaveDefaultEmail";
            this.btnSaveDefaultEmail.Size = new System.Drawing.Size(108, 35);
            this.btnSaveDefaultEmail.TabIndex = 211;
            this.btnSaveDefaultEmail.Text = "Save as Default";
            this.btnSaveDefaultEmail.UseVisualStyleBackColor = true;
            this.btnSaveDefaultEmail.Click += new System.EventHandler(this.btnSaveDefaultEmail_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(351, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(650, 13);
            this.label1.TabIndex = 212;
            this.label1.Text = "NOTE:  Email address must be followed by the name of the recipient, so each recip" +
    "ient has two values (ie Bugs@gmail.com,Bugs Bunny)\r\n";
            // 
            // frmStudentReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1492, 756);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSaveDefaultEmail);
            this.Controls.Add(this.lblDistribution);
            this.Controls.Add(this.txtDistribution);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnEmail);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.reportViewer1);
            this.Name = "frmStudentReport";
            this.Text = "frmStudentReport";
            this.Load += new System.EventHandler(this.frmStudentReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickData1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsWithMemberTypesBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DojoSidekickData dojoSidekickData1;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private DojoSidekickDataTableAdapters.tblStudentsWithMemberTypesTableAdapter tblStudentsWithMemberTypesTableAdapter1;
        private System.Windows.Forms.BindingSource tblStudentsWithMemberTypesBindingSource;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnEmail;
        private System.Windows.Forms.TextBox txtDistribution;
        private System.Windows.Forms.Label lblDistribution;
        private System.Windows.Forms.Button btnSaveDefaultEmail;
        private System.Windows.Forms.Label label1;
    }
}