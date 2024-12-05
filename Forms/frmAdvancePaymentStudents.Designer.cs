namespace DojoSidekick
{
    partial class frmAdvancePaymentStudents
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tblAdvancePaymentDataGridView = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgActivePrepayStudents = new System.Windows.Forms.DataGridView();
            this.activePrePayBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.lastnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.monthlyDuesDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentTypeDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nextPaymentDueDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dojoSidekickDataBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dojoSidekickData = new DojoSidekick.DojoSidekickData();
            this.fullNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eventDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.monthlyDuesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eventDescriptionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentAmountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eventCommentsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nextPaymentDueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eventUIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblAdvancePaymentBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tblAdvancePaymentTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblAdvancePaymentTableAdapter();
            this.tableAdapterManager = new DojoSidekick.DojoSidekickDataTableAdapters.TableAdapterManager();
            this.tblstudentsTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblstudentsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.tblAdvancePaymentDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgActivePrepayStudents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.activePrePayBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickDataBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblAdvancePaymentBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // tblAdvancePaymentDataGridView
            // 
            this.tblAdvancePaymentDataGridView.AllowUserToAddRows = false;
            this.tblAdvancePaymentDataGridView.AllowUserToDeleteRows = false;
            this.tblAdvancePaymentDataGridView.AutoGenerateColumns = false;
            this.tblAdvancePaymentDataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tblAdvancePaymentDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.tblAdvancePaymentDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblAdvancePaymentDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fullNameDataGridViewTextBoxColumn,
            this.eventDateDataGridViewTextBoxColumn,
            this.monthlyDuesDataGridViewTextBoxColumn,
            this.eventDescriptionDataGridViewTextBoxColumn,
            this.paymentAmountDataGridViewTextBoxColumn,
            this.eventCommentsDataGridViewTextBoxColumn,
            this.nextPaymentDueDataGridViewTextBoxColumn,
            this.studentIDDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
            this.eventUIDDataGridViewTextBoxColumn,
            this.paymentTypeDataGridViewTextBoxColumn});
            this.tblAdvancePaymentDataGridView.DataSource = this.tblAdvancePaymentBindingSource;
            this.tblAdvancePaymentDataGridView.Location = new System.Drawing.Point(25, 345);
            this.tblAdvancePaymentDataGridView.Margin = new System.Windows.Forms.Padding(6);
            this.tblAdvancePaymentDataGridView.Name = "tblAdvancePaymentDataGridView";
            this.tblAdvancePaymentDataGridView.Size = new System.Drawing.Size(1220, 356);
            this.tblAdvancePaymentDataGridView.TabIndex = 2;
            this.tblAdvancePaymentDataGridView.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.tblAdvancePaymentDataGridView_CellEndEdit);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.Control;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DojoSidekick.Properties.Resources.exit_48x48;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.Location = new System.Drawing.Point(1133, 15);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 79);
            this.btnClose.TabIndex = 203;
            this.btnClose.Text = "Done";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(407, 293);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(468, 46);
            this.label1.TabIndex = 204;
            this.label1.Text = "Pre-Pay Payment History";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dgActivePrepayStudents
            // 
            this.dgActivePrepayStudents.AllowUserToAddRows = false;
            this.dgActivePrepayStudents.AllowUserToDeleteRows = false;
            this.dgActivePrepayStudents.AutoGenerateColumns = false;
            this.dgActivePrepayStudents.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgActivePrepayStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgActivePrepayStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgActivePrepayStudents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.lastnameDataGridViewTextBoxColumn,
            this.firstnameDataGridViewTextBoxColumn,
            this.monthlyDuesDataGridViewTextBoxColumn1,
            this.paymentTypeDataGridViewTextBoxColumn1,
            this.nextPaymentDueDataGridViewTextBoxColumn1});
            this.dgActivePrepayStudents.DataSource = this.activePrePayBindingSource;
            this.dgActivePrepayStudents.Location = new System.Drawing.Point(220, 67);
            this.dgActivePrepayStudents.Margin = new System.Windows.Forms.Padding(6);
            this.dgActivePrepayStudents.Name = "dgActivePrepayStudents";
            this.dgActivePrepayStudents.Size = new System.Drawing.Size(823, 220);
            this.dgActivePrepayStudents.TabIndex = 2;
            this.dgActivePrepayStudents.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.tblAdvancePaymentDataGridView_CellEndEdit);
            // 
            // activePrePayBindingSource
            // 
            this.activePrePayBindingSource.DataMember = "tblstudents";
            this.activePrePayBindingSource.DataSource = this.dojoSidekickDataBindingSource;
            this.activePrePayBindingSource.Filter = "status=\'active\'";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(423, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(452, 46);
            this.label2.TabIndex = 204;
            this.label2.Text = "Active Pre-Pay Students";
            this.label2.Click += new System.EventHandler(this.label1_Click);
            // 
            // lastnameDataGridViewTextBoxColumn
            // 
            this.lastnameDataGridViewTextBoxColumn.DataPropertyName = "Lastname";
            this.lastnameDataGridViewTextBoxColumn.HeaderText = "Lastname";
            this.lastnameDataGridViewTextBoxColumn.Name = "lastnameDataGridViewTextBoxColumn";
            this.lastnameDataGridViewTextBoxColumn.Width = 150;
            // 
            // firstnameDataGridViewTextBoxColumn
            // 
            this.firstnameDataGridViewTextBoxColumn.DataPropertyName = "Firstname";
            this.firstnameDataGridViewTextBoxColumn.HeaderText = "Firstname";
            this.firstnameDataGridViewTextBoxColumn.Name = "firstnameDataGridViewTextBoxColumn";
            this.firstnameDataGridViewTextBoxColumn.Width = 150;
            // 
            // monthlyDuesDataGridViewTextBoxColumn1
            // 
            this.monthlyDuesDataGridViewTextBoxColumn1.DataPropertyName = "MonthlyDues";
            this.monthlyDuesDataGridViewTextBoxColumn1.HeaderText = "PrePay Amount";
            this.monthlyDuesDataGridViewTextBoxColumn1.Name = "monthlyDuesDataGridViewTextBoxColumn1";
            this.monthlyDuesDataGridViewTextBoxColumn1.Width = 150;
            // 
            // paymentTypeDataGridViewTextBoxColumn1
            // 
            this.paymentTypeDataGridViewTextBoxColumn1.DataPropertyName = "PaymentType";
            this.paymentTypeDataGridViewTextBoxColumn1.HeaderText = "Payment Type";
            this.paymentTypeDataGridViewTextBoxColumn1.Name = "paymentTypeDataGridViewTextBoxColumn1";
            // 
            // nextPaymentDueDataGridViewTextBoxColumn1
            // 
            this.nextPaymentDueDataGridViewTextBoxColumn1.DataPropertyName = "NextPaymentDue";
            this.nextPaymentDueDataGridViewTextBoxColumn1.HeaderText = "Next Payment Due";
            this.nextPaymentDueDataGridViewTextBoxColumn1.Name = "nextPaymentDueDataGridViewTextBoxColumn1";
            this.nextPaymentDueDataGridViewTextBoxColumn1.Width = 200;
            // 
            // dojoSidekickDataBindingSource
            // 
            this.dojoSidekickDataBindingSource.DataSource = this.dojoSidekickData;
            this.dojoSidekickDataBindingSource.Position = 0;
            // 
            // dojoSidekickData
            // 
            this.dojoSidekickData.DataSetName = "DojoSidekickData";
            this.dojoSidekickData.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // fullNameDataGridViewTextBoxColumn
            // 
            this.fullNameDataGridViewTextBoxColumn.DataPropertyName = "Full Name";
            this.fullNameDataGridViewTextBoxColumn.HeaderText = "Full Name";
            this.fullNameDataGridViewTextBoxColumn.Name = "fullNameDataGridViewTextBoxColumn";
            this.fullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.fullNameDataGridViewTextBoxColumn.Width = 175;
            // 
            // eventDateDataGridViewTextBoxColumn
            // 
            this.eventDateDataGridViewTextBoxColumn.DataPropertyName = "EventDate";
            this.eventDateDataGridViewTextBoxColumn.HeaderText = "Paid Date";
            this.eventDateDataGridViewTextBoxColumn.Name = "eventDateDataGridViewTextBoxColumn";
            this.eventDateDataGridViewTextBoxColumn.Width = 150;
            // 
            // monthlyDuesDataGridViewTextBoxColumn
            // 
            this.monthlyDuesDataGridViewTextBoxColumn.DataPropertyName = "MonthlyDues";
            this.monthlyDuesDataGridViewTextBoxColumn.HeaderText = "Prepay Amount";
            this.monthlyDuesDataGridViewTextBoxColumn.Name = "monthlyDuesDataGridViewTextBoxColumn";
            // 
            // eventDescriptionDataGridViewTextBoxColumn
            // 
            this.eventDescriptionDataGridViewTextBoxColumn.DataPropertyName = "eventDescription";
            this.eventDescriptionDataGridViewTextBoxColumn.HeaderText = "Payment Description";
            this.eventDescriptionDataGridViewTextBoxColumn.Name = "eventDescriptionDataGridViewTextBoxColumn";
            this.eventDescriptionDataGridViewTextBoxColumn.Width = 300;
            // 
            // paymentAmountDataGridViewTextBoxColumn
            // 
            this.paymentAmountDataGridViewTextBoxColumn.DataPropertyName = "PaymentAmount";
            this.paymentAmountDataGridViewTextBoxColumn.HeaderText = "Paid Amt";
            this.paymentAmountDataGridViewTextBoxColumn.Name = "paymentAmountDataGridViewTextBoxColumn";
            // 
            // eventCommentsDataGridViewTextBoxColumn
            // 
            this.eventCommentsDataGridViewTextBoxColumn.DataPropertyName = "EventComments";
            this.eventCommentsDataGridViewTextBoxColumn.HeaderText = "Comments";
            this.eventCommentsDataGridViewTextBoxColumn.Name = "eventCommentsDataGridViewTextBoxColumn";
            this.eventCommentsDataGridViewTextBoxColumn.Width = 200;
            // 
            // nextPaymentDueDataGridViewTextBoxColumn
            // 
            this.nextPaymentDueDataGridViewTextBoxColumn.DataPropertyName = "NextPaymentDue";
            this.nextPaymentDueDataGridViewTextBoxColumn.HeaderText = "Next Due";
            this.nextPaymentDueDataGridViewTextBoxColumn.Name = "nextPaymentDueDataGridViewTextBoxColumn";
            this.nextPaymentDueDataGridViewTextBoxColumn.Width = 150;
            // 
            // studentIDDataGridViewTextBoxColumn
            // 
            this.studentIDDataGridViewTextBoxColumn.DataPropertyName = "studentID";
            this.studentIDDataGridViewTextBoxColumn.HeaderText = "studentID";
            this.studentIDDataGridViewTextBoxColumn.Name = "studentIDDataGridViewTextBoxColumn";
            this.studentIDDataGridViewTextBoxColumn.Visible = false;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "status";
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            this.statusDataGridViewTextBoxColumn.Visible = false;
            // 
            // eventUIDDataGridViewTextBoxColumn
            // 
            this.eventUIDDataGridViewTextBoxColumn.DataPropertyName = "eventUID";
            this.eventUIDDataGridViewTextBoxColumn.HeaderText = "eventUID";
            this.eventUIDDataGridViewTextBoxColumn.Name = "eventUIDDataGridViewTextBoxColumn";
            this.eventUIDDataGridViewTextBoxColumn.Visible = false;
            // 
            // paymentTypeDataGridViewTextBoxColumn
            // 
            this.paymentTypeDataGridViewTextBoxColumn.DataPropertyName = "paymentType";
            this.paymentTypeDataGridViewTextBoxColumn.HeaderText = "paymentType";
            this.paymentTypeDataGridViewTextBoxColumn.Name = "paymentTypeDataGridViewTextBoxColumn";
            this.paymentTypeDataGridViewTextBoxColumn.Visible = false;
            // 
            // tblAdvancePaymentBindingSource
            // 
            this.tblAdvancePaymentBindingSource.DataMember = "tblAdvancePayment";
            this.tblAdvancePaymentBindingSource.DataSource = this.dojoSidekickData;
            this.tblAdvancePaymentBindingSource.Filter = "status = \'active\' and paymentType > 1";
            // 
            // tblAdvancePaymentTableAdapter
            // 
            this.tblAdvancePaymentTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.tblClassSetupTableAdapter = null;
            this.tableAdapterManager.tblDojosTableAdapter = null;
            this.tableAdapterManager.tblEventCodesTableAdapter = null;
            this.tableAdapterManager.tblEventsTableAdapter = null;
            this.tableAdapterManager.tblMemberTypesTableAdapter = null;
            this.tableAdapterManager.tblPaymentTypesTableAdapter = null;
            this.tableAdapterManager.tblRankTableAdapter = null;
            this.tableAdapterManager.tblStudentsByRankTableAdapter = null;
            this.tableAdapterManager.tblstudentsTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = DojoSidekick.DojoSidekickDataTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // tblstudentsTableAdapter
            // 
            this.tblstudentsTableAdapter.ClearBeforeFill = true;
            // 
            // frmAdvancePaymentStudents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1270, 716);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.dgActivePrepayStudents);
            this.Controls.Add(this.tblAdvancePaymentDataGridView);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "frmAdvancePaymentStudents";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Advance Payment Students";
            this.Load += new System.EventHandler(this.frmAdvancePaymentStudents_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblAdvancePaymentDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgActivePrepayStudents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.activePrePayBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickDataBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblAdvancePaymentBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DojoSidekickData dojoSidekickData;
        private System.Windows.Forms.BindingSource tblAdvancePaymentBindingSource;
        private DojoSidekickDataTableAdapters.tblAdvancePaymentTableAdapter tblAdvancePaymentTableAdapter;
        private DojoSidekickDataTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.DataGridView tblAdvancePaymentDataGridView;
        private DojoSidekickDataTableAdapters.tblstudentsTableAdapter tblstudentsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgActivePrepayStudents;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.BindingSource activePrePayBindingSource;
        private System.Windows.Forms.BindingSource dojoSidekickDataBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn eventDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn monthlyDuesDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn eventDescriptionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentAmountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn eventCommentsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nextPaymentDueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn eventUIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn firstnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn monthlyDuesDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentTypeDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn nextPaymentDueDataGridViewTextBoxColumn1;
    }
}