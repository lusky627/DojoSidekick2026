namespace DojoSidekick
{
    partial class frmStudentReportInactive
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.dtStudentsWithHoursBindingSource = new System.Windows.Forms.BindingSource(this.components);
            //this.dbLebanonDojoDataSet = new DojoSidekick.dbLebanonDojoDataSet();
            this.dtLastClassEntryBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dtStudentsWithMemberTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);            
            //this.dtStudentsWithMemberTypeTableAdapter = new DojoSidekick.dbLebanonDojoDataSetTableAdapters.dtStudentsWithMemberTypeTableAdapter();
            //this.dtStudentsWithHoursTableAdapter = new DojoSidekick.dbLebanonDojoDataSetTableAdapters.dtStudentsWithHoursTableAdapter();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            //this.dtLastClassEntryTableAdapter1 = new DojoSidekick.dbLebanonDojoDataSetTableAdapters.dtLastClassEntryTableAdapter();
            //this.dtLastClassEntryTableAdapter = new DojoSidekick.dbLebanonDojoDataSetTableAdapters.dtLastClassEntryTableAdapter();
            this.btnPrint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtStudentsWithHoursBindingSource)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.dbLebanonDojoDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtLastClassEntryBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtStudentsWithMemberTypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // dtStudentsWithHoursBindingSource
            // 
            this.dtStudentsWithHoursBindingSource.DataMember = "dtStudentsWithHours";
            //this.dtStudentsWithHoursBindingSource.DataSource = this.dbLebanonDojoDataSet;
            // 
            // dbLebanonDojoDataSet
            // 
            //this.dbLebanonDojoDataSet.DataSetName = "dbLebanonDojoDataSet";
            //this.dbLebanonDojoDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dtLastClassEntryBindingSource
            // 
            this.dtLastClassEntryBindingSource.DataMember = "dtLastClassEntry";
           // this.dtLastClassEntryBindingSource.DataSource = this.dbLebanonDojoDataSet;
            // 
            // dtStudentsWithMemberTypeBindingSource
            // 
            this.dtStudentsWithMemberTypeBindingSource.DataMember = "dtStudentsWithMemberType";
            //this.dtStudentsWithMemberTypeBindingSource.DataSource = this.dbLebanonDojoDataSet;
            // 
            // reportViewer1
            // 
            reportDataSource1.Name = "dsStudentsWithMemberType";
            reportDataSource1.Value = this.dtStudentsWithHoursBindingSource;
            reportDataSource2.Name = "dsLastClassEntry";
            reportDataSource2.Value = this.dtLastClassEntryBindingSource;
         
            // 
            // dtStudentsWithMemberTypeTableAdapter
            // 
            //this.dtStudentsWithMemberTypeTableAdapter.ClearBeforeFill = true;
            // 
            // dtStudentsWithHoursTableAdapter
            // 
            //this.dtStudentsWithHoursTableAdapter.ClearBeforeFill = true;
            // 
            // dtLastClassEntryTableAdapter1
            // 
            //this.dtLastClassEntryTableAdapter1.ClearBeforeFill = true;
            // 
            // dtLastClassEntryTableAdapter
            // 
            //this.dtLastClassEntryTableAdapter.ClearBeforeFill = true;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.Gainsboro;
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Image = global::DojoSidekick.Properties.Resources.printer;
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrint.Location = new System.Drawing.Point(12, 12);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(96, 75);
            this.btnPrint.TabIndex = 2;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // frmStudentReportInactive
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1145, 1053);
            this.Controls.Add(this.btnPrint);         
            this.Name = "frmStudentReportInactive";
            this.Text = "Inactive Student Report";
            this.Load += new System.EventHandler(this.frmStudentReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtStudentsWithHoursBindingSource)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.dbLebanonDojoDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtLastClassEntryBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtStudentsWithMemberTypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion


        private System.Windows.Forms.BindingSource dtStudentsWithMemberTypeBindingSource;
        //private dbLebanonDojoDataSet dbLebanonDojoDataSet;
        //private dbLebanonDojoDataSetTableAdapters.dtStudentsWithMemberTypeTableAdapter dtStudentsWithMemberTypeTableAdapter;
        private System.Windows.Forms.BindingSource dtStudentsWithHoursBindingSource;
        //private dbLebanonDojoDataSetTableAdapters.dtStudentsWithHoursTableAdapter dtStudentsWithHoursTableAdapter;
        private System.Windows.Forms.BindingSource bindingSource1;
        //private dbLebanonDojoDataSetTableAdapters.dtLastClassEntryTableAdapter dtLastClassEntryTableAdapter1;
        private System.Windows.Forms.BindingSource dtLastClassEntryBindingSource;
        //private dbLebanonDojoDataSetTableAdapters.dtLastClassEntryTableAdapter dtLastClassEntryTableAdapter;
        private System.Windows.Forms.Button btnPrint;
    }
}