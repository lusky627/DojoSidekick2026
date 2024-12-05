namespace DojoSidekick
{
    partial class frmNewEvent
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
            this.ddlEventType = new System.Windows.Forms.ComboBox();
            this.tblEventCodesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DojoSidekickData = new DojoSidekick.DojoSidekickData();
            this.label1 = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEventData = new System.Windows.Forms.TextBox();
            this.lblEventData = new System.Windows.Forms.Label();
            this.lblEventValue = new System.Windows.Forms.Label();
            this.txtEventValue = new System.Windows.Forms.TextBox();
            this.txtStudentUID = new System.Windows.Forms.TextBox();
            this.lblStudentName = new System.Windows.Forms.Label();
            this.btnAddEvent = new System.Windows.Forms.Button();
            this.txtStudentID = new System.Windows.Forms.TextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHours = new System.Windows.Forms.Label();
            this.txtHours = new System.Windows.Forms.TextBox();
            this.dtNextDueDate = new System.Windows.Forms.DateTimePicker();
            this.lblNextDueDate = new System.Windows.Forms.Label();
            this.tblEventCodesTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblEventCodesTableAdapter();
            this.dtEventDate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.txtEventCodeStart = new System.Windows.Forms.TextBox();
            this.txtMonthly = new System.Windows.Forms.TextBox();
            this.lblMontly = new System.Windows.Forms.Label();
            this.txtMonths = new System.Windows.Forms.TextBox();
            this.lblMonths = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tblEventCodesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).BeginInit();
            this.SuspendLayout();
            // 
            // ddlEventType
            // 
            this.ddlEventType.DataSource = this.tblEventCodesBindingSource;
            this.ddlEventType.DisplayMember = "eventDescription";
            this.ddlEventType.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlEventType.FormattingEnabled = true;
            this.ddlEventType.Location = new System.Drawing.Point(189, 124);
            this.ddlEventType.Name = "ddlEventType";
            this.ddlEventType.Size = new System.Drawing.Size(413, 33);
            this.ddlEventType.TabIndex = 0;
            this.ddlEventType.ValueMember = "eventCode";
            this.ddlEventType.SelectedIndexChanged += new System.EventHandler(this.ddlEventType_SelectedIndexChanged);
            // 
            // tblEventCodesBindingSource
            // 
            this.tblEventCodesBindingSource.DataMember = "tblEventCodes";
            this.tblEventCodesBindingSource.DataSource = this.DojoSidekickData;
            // 
            // DojoSidekickData
            // 
            this.DojoSidekickData.DataSetName = "DojoSidekickData";
            this.DojoSidekickData.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label1.Location = new System.Drawing.Point(40, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Event Type:";
            // 
            // txtComment
            // 
            this.txtComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtComment.Location = new System.Drawing.Point(189, 192);
            this.txtComment.Name = "txtComment";
            this.txtComment.Size = new System.Drawing.Size(413, 31);
            this.txtComment.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label2.Location = new System.Drawing.Point(58, 195);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(109, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Comment:";
            // 
            // txtEventData
            // 
            this.txtEventData.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtEventData.Location = new System.Drawing.Point(189, 310);
            this.txtEventData.Name = "txtEventData";
            this.txtEventData.Size = new System.Drawing.Size(413, 31);
            this.txtEventData.TabIndex = 4;
            // 
            // lblEventData
            // 
            this.lblEventData.AutoSize = true;
            this.lblEventData.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblEventData.Location = new System.Drawing.Point(40, 313);
            this.lblEventData.Name = "lblEventData";
            this.lblEventData.Size = new System.Drawing.Size(124, 25);
            this.lblEventData.TabIndex = 3;
            this.lblEventData.Text = "Event Data:";
            // 
            // lblEventValue
            // 
            this.lblEventValue.AutoSize = true;
            this.lblEventValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblEventValue.Location = new System.Drawing.Point(33, 254);
            this.lblEventValue.Name = "lblEventValue";
            this.lblEventValue.Size = new System.Drawing.Size(134, 25);
            this.lblEventValue.TabIndex = 3;
            this.lblEventValue.Text = "Event Value:";
            // 
            // txtEventValue
            // 
            this.txtEventValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtEventValue.Location = new System.Drawing.Point(189, 251);
            this.txtEventValue.Name = "txtEventValue";
            this.txtEventValue.Size = new System.Drawing.Size(140, 31);
            this.txtEventValue.TabIndex = 5;
            // 
            // txtStudentUID
            // 
            this.txtStudentUID.Location = new System.Drawing.Point(20, 498);
            this.txtStudentUID.Name = "txtStudentUID";
            this.txtStudentUID.Size = new System.Drawing.Size(100, 20);
            this.txtStudentUID.TabIndex = 6;
            this.txtStudentUID.Visible = false;
            // 
            // lblStudentName
            // 
            this.lblStudentName.AutoSize = true;
            this.lblStudentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblStudentName.Location = new System.Drawing.Point(136, 9);
            this.lblStudentName.Name = "lblStudentName";
            this.lblStudentName.Size = new System.Drawing.Size(148, 25);
            this.lblStudentName.TabIndex = 1;
            this.lblStudentName.Text = "Student Name";
            // 
            // btnAddEvent
            // 
            this.btnAddEvent.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.btnAddEvent.Image = global::DojoSidekick.Properties.Resources.Add_h;
            this.btnAddEvent.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddEvent.Location = new System.Drawing.Point(189, 442);
            this.btnAddEvent.Name = "btnAddEvent";
            this.btnAddEvent.Size = new System.Drawing.Size(96, 84);
            this.btnAddEvent.TabIndex = 7;
            this.btnAddEvent.Text = "Add";
            this.btnAddEvent.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddEvent.UseVisualStyleBackColor = true;
            this.btnAddEvent.Click += new System.EventHandler(this.btnAddEvent_Click);
            // 
            // txtStudentID
            // 
            this.txtStudentID.Location = new System.Drawing.Point(20, 521);
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.Size = new System.Drawing.Size(100, 20);
            this.txtStudentID.TabIndex = 8;
            this.txtStudentID.Visible = false;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.Control;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DojoSidekick.Properties.Resources.exit_48x48;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.Location = new System.Drawing.Point(440, 442);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(96, 84);
            this.btnClose.TabIndex = 202;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblHours
            // 
            this.lblHours.AutoSize = true;
            this.lblHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblHours.Location = new System.Drawing.Point(92, 377);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(75, 25);
            this.lblHours.TabIndex = 3;
            this.lblHours.Text = "Hours:";
            // 
            // txtHours
            // 
            this.txtHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtHours.Location = new System.Drawing.Point(189, 374);
            this.txtHours.Name = "txtHours";
            this.txtHours.Size = new System.Drawing.Size(140, 31);
            this.txtHours.TabIndex = 4;
            // 
            // dtNextDueDate
            // 
            this.dtNextDueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.dtNextDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNextDueDate.Location = new System.Drawing.Point(189, 310);
            this.dtNextDueDate.Name = "dtNextDueDate";
            this.dtNextDueDate.Size = new System.Drawing.Size(140, 31);
            this.dtNextDueDate.TabIndex = 203;
            this.dtNextDueDate.Visible = false;
            // 
            // lblNextDueDate
            // 
            this.lblNextDueDate.AutoSize = true;
            this.lblNextDueDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblNextDueDate.Location = new System.Drawing.Point(9, 313);
            this.lblNextDueDate.Name = "lblNextDueDate";
            this.lblNextDueDate.Size = new System.Drawing.Size(158, 25);
            this.lblNextDueDate.TabIndex = 204;
            this.lblNextDueDate.Text = "Next Due Date:";
            this.lblNextDueDate.Visible = false;
            // 
            // tblEventCodesTableAdapter
            // 
            this.tblEventCodesTableAdapter.ClearBeforeFill = true;
            // 
            // dtEventDate
            // 
            this.dtEventDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.dtEventDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEventDate.Location = new System.Drawing.Point(189, 70);
            this.dtEventDate.Name = "dtEventDate";
            this.dtEventDate.Size = new System.Drawing.Size(162, 31);
            this.dtEventDate.TabIndex = 205;
            this.dtEventDate.ValueChanged += new System.EventHandler(this.dtEventDate_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.label3.Location = new System.Drawing.Point(40, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 25);
            this.label3.TabIndex = 206;
            this.label3.Text = "Event Date:";
            // 
            // txtEventCodeStart
            // 
            this.txtEventCodeStart.Location = new System.Drawing.Point(626, 31);
            this.txtEventCodeStart.Name = "txtEventCodeStart";
            this.txtEventCodeStart.Size = new System.Drawing.Size(27, 20);
            this.txtEventCodeStart.TabIndex = 207;
            this.txtEventCodeStart.Visible = false;
            // 
            // txtMonthly
            // 
            this.txtMonthly.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtMonthly.Location = new System.Drawing.Point(440, 233);
            this.txtMonthly.Name = "txtMonthly";
            this.txtMonthly.Size = new System.Drawing.Size(57, 31);
            this.txtMonthly.TabIndex = 209;
            this.txtMonthly.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMonthly.TextChanged += new System.EventHandler(this.txtMonthly_TextChanged);
            // 
            // lblMontly
            // 
            this.lblMontly.AutoSize = true;
            this.lblMontly.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblMontly.Location = new System.Drawing.Point(503, 237);
            this.lblMontly.Name = "lblMontly";
            this.lblMontly.Size = new System.Drawing.Size(88, 25);
            this.lblMontly.TabIndex = 210;
            this.lblMontly.Text = "Monthly";
            // 
            // txtMonths
            // 
            this.txtMonths.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.txtMonths.Location = new System.Drawing.Point(440, 267);
            this.txtMonths.Name = "txtMonths";
            this.txtMonths.Size = new System.Drawing.Size(57, 31);
            this.txtMonths.TabIndex = 209;
            this.txtMonths.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMonths.TextChanged += new System.EventHandler(this.txtMonths_TextChanged);
            // 
            // lblMonths
            // 
            this.lblMonths.AutoSize = true;
            this.lblMonths.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F);
            this.lblMonths.Location = new System.Drawing.Point(503, 271);
            this.lblMonths.Name = "lblMonths";
            this.lblMonths.Size = new System.Drawing.Size(83, 25);
            this.lblMonths.TabIndex = 210;
            this.lblMonths.Text = "Months";
            // 
            // frmNewEvent
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(696, 609);
            this.Controls.Add(this.lblMonths);
            this.Controls.Add(this.txtMonths);
            this.Controls.Add(this.lblMontly);
            this.Controls.Add(this.txtMonthly);
            this.Controls.Add(this.txtEventCodeStart);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtEventDate);
            this.Controls.Add(this.lblNextDueDate);
            this.Controls.Add(this.dtNextDueDate);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtStudentID);
            this.Controls.Add(this.btnAddEvent);
            this.Controls.Add(this.txtStudentUID);
            this.Controls.Add(this.txtEventValue);
            this.Controls.Add(this.txtHours);
            this.Controls.Add(this.txtEventData);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.lblEventValue);
            this.Controls.Add(this.lblEventData);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtComment);
            this.Controls.Add(this.lblStudentName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ddlEventType);
            this.Name = "frmNewEvent";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New Event";
            this.Load += new System.EventHandler(this.frmNewEvent_Load);
            this.Shown += new System.EventHandler(this.frmNewEvent_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.tblEventCodesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox ddlEventType;
        
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEventData;
        private System.Windows.Forms.Label lblEventData;
        private System.Windows.Forms.Label lblEventValue;
        private System.Windows.Forms.TextBox txtEventValue;
        private System.Windows.Forms.TextBox txtStudentUID;
        private System.Windows.Forms.Label lblStudentName;
        private System.Windows.Forms.Button btnAddEvent;
        private System.Windows.Forms.TextBox txtStudentID;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.DateTimePicker dtNextDueDate;
        private System.Windows.Forms.Label lblNextDueDate;
        private DojoSidekickData DojoSidekickData;
        private System.Windows.Forms.BindingSource tblEventCodesBindingSource;
        private DojoSidekickDataTableAdapters.tblEventCodesTableAdapter tblEventCodesTableAdapter;
        private System.Windows.Forms.DateTimePicker dtEventDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtEventCodeStart;
        private System.Windows.Forms.TextBox txtMonthly;
        private System.Windows.Forms.Label lblMontly;
        private System.Windows.Forms.TextBox txtMonths;
        private System.Windows.Forms.Label lblMonths;
    }
}