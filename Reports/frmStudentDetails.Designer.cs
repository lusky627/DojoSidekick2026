namespace DojoSidekick
{
    partial class frmStudentDetails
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
            //this.tblstudentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DojoSidekickData = new DojoSidekick.DojoSidekickData();
            this.tbleventsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.vwhoursanalysisBindingSource = new System.Windows.Forms.BindingSource(this.components);
           
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.txtStudentID = new System.Windows.Forms.TextBox();
            this.tblEventsTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblEventsTableAdapter();
            this.tblstudentsTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblstudentsTableAdapter();
            this.tableAdapterManager = new DojoSidekick.DojoSidekickDataTableAdapters.TableAdapterManager();
            ((System.ComponentModel.ISupportInitialize)(this.tblstudentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbleventsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwhoursanalysisBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // tblstudentsBindingSource
            // 
            this.tblstudentsBindingSource.DataMember = "tblstudents";
            this.tblstudentsBindingSource.DataSource = this.DojoSidekickData;
            // 
            // DojoSidekickData
            // 
            this.DojoSidekickData.DataSetName = "DojoSideKickData";
            this.DojoSidekickData.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tbleventsBindingSource
            // 
            this.tbleventsBindingSource.DataMember = "tblEvents";
            this.tbleventsBindingSource.DataSource = this.DojoSidekickData;
            // 
            // vwhoursanalysisBindingSource
            // 
            this.vwhoursanalysisBindingSource.DataMember = "vwhoursanalysis";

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
            this.btnPrint.TabIndex = 1;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.SystemColors.Control;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnExit.Location = new System.Drawing.Point(831, 12);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(97, 76);
            this.btnExit.TabIndex = 15;
            this.btnExit.Text = "Close";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // txtStudentID
            // 
            this.txtStudentID.Location = new System.Drawing.Point(12, 738);
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.Size = new System.Drawing.Size(348, 20);
            this.txtStudentID.TabIndex = 16;
            // 
            // tblEventsTableAdapter
            // 
            this.tblEventsTableAdapter.ClearBeforeFill = true;
            // 
            // tblstudentsTableAdapter
            // 
            this.tblstudentsTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.tblClassSetupTableAdapter = null;
            this.tableAdapterManager.tblDojosTableAdapter = null;
            this.tableAdapterManager.tblEventCodesTableAdapter = null;
            this.tableAdapterManager.tblEventsTableAdapter = this.tblEventsTableAdapter;
            this.tableAdapterManager.tblMemberTypesTableAdapter = null;
            this.tableAdapterManager.tblPaymentTypesTableAdapter = null;
            this.tableAdapterManager.tblRankTableAdapter = null;
            this.tableAdapterManager.tblstudentsTableAdapter = this.tblstudentsTableAdapter;
            this.tableAdapterManager.UpdateOrder = DojoSidekick.DojoSidekickDataTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // frmStudentDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGray;
            this.ClientSize = new System.Drawing.Size(953, 749);
            this.Controls.Add(this.txtStudentID);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnPrint);
            this.Name = "frmStudentDetails";
            this.Text = "Student Information Report";
            this.Load += new System.EventHandler(this.frmStudentDetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblstudentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbleventsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.vwhoursanalysisBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion


        //private dbLebanonDojoDataSetTableAdapters.dtStudentsWithHoursTableAdapter dtStudentsWithHoursTableAdapter;
        private System.Windows.Forms.BindingSource tbleventsBindingSource;
       // private dbLebanonDojoDataSetTableAdapters.tbleventsTableAdapter tbleventsTableAdapter;
        private System.Windows.Forms.BindingSource vwhoursanalysisBindingSource;
        //private dbLebanonDojoDataSetTableAdapters.vwhoursanalysisTableAdapter vwhoursanalysisTableAdapter;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.TextBox txtStudentID;
        private DojoSidekickData DojoSidekickData;
        private DojoSidekickDataTableAdapters.tblEventsTableAdapter tblEventsTableAdapter;
        private System.Windows.Forms.BindingSource tblstudentsBindingSource;
        private DojoSidekickDataTableAdapters.tblstudentsTableAdapter tblstudentsTableAdapter;
        private DojoSidekickDataTableAdapters.TableAdapterManager tableAdapterManager;
    }
}