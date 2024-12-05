namespace DojoSidekick
{
    partial class frmStudentReview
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ddlSelectStudent = new System.Windows.Forms.ComboBox();
            this.dtStudentsOnlyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DojoSidekickData = new DojoSidekick.DojoSidekickData();
            this.dgKidsAttendance = new System.Windows.Forms.DataGridView();
            this.txtStudentUID = new System.Windows.Forms.TextBox();
            this.dgAdultAttendance = new System.Windows.Forms.DataGridView();
            this.txtAvgKidsClasses = new System.Windows.Forms.TextBox();
            this.lblKidsClassesPerMonth = new System.Windows.Forms.Label();
            this.txtAvgAdultClasses = new System.Windows.Forms.TextBox();
            this.lblAdultClassesPerMonth = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAvgKidsHrs = new System.Windows.Forms.TextBox();
            this.txtAvgAdultHrs = new System.Windows.Forms.TextBox();
            this.txtAvgKidsMissed = new System.Windows.Forms.TextBox();
            this.txtAvgAdultMissed = new System.Windows.Forms.TextBox();
            this.btnClassInfo = new System.Windows.Forms.Button();
            this.btnStudentInfo = new System.Windows.Forms.Button();
            this.dgKidsByClass = new System.Windows.Forms.DataGridView();
            this.dgAdultByMonth = new System.Windows.Forms.DataGridView();
            this.pnlCover = new System.Windows.Forms.Panel();
            this.txtTotalKidsHrs = new System.Windows.Forms.TextBox();
            this.txtTotalAdultHrs = new System.Windows.Forms.TextBox();
            this.tblstudentsTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblstudentsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dtStudentsOnlyBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgKidsAttendance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgAdultAttendance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgKidsByClass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgAdultByMonth)).BeginInit();
            this.SuspendLayout();
            // 
            // ddlSelectStudent
            // 
            this.ddlSelectStudent.DataSource = this.dtStudentsOnlyBindingSource;
            this.ddlSelectStudent.DisplayMember = "FullName";
            this.ddlSelectStudent.DropDownWidth = 300;
            this.ddlSelectStudent.Font = new System.Drawing.Font("Comic Sans MS", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlSelectStudent.FormattingEnabled = true;
            this.ddlSelectStudent.Location = new System.Drawing.Point(12, 26);
            this.ddlSelectStudent.Name = "ddlSelectStudent";
            this.ddlSelectStudent.Size = new System.Drawing.Size(381, 46);
            this.ddlSelectStudent.TabIndex = 88;
            this.ddlSelectStudent.ValueMember = "StUID";
            this.ddlSelectStudent.SelectedIndexChanged += new System.EventHandler(this.ddlSelectStudent_SelectedIndexChanged);
            // 
            // dtStudentsOnlyBindingSource
            // 
            this.dtStudentsOnlyBindingSource.DataMember = "tblstudents";
            this.dtStudentsOnlyBindingSource.DataSource = this.DojoSidekickData;
            // 
            // DojoSidekickData
            // 
            this.DojoSidekickData.DataSetName = "DojoSideKickData";
            this.DojoSidekickData.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dgKidsAttendance
            // 
            this.dgKidsAttendance.AllowUserToAddRows = false;
            this.dgKidsAttendance.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgKidsAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgKidsAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgKidsAttendance.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgKidsAttendance.Location = new System.Drawing.Point(1053, 88);
            this.dgKidsAttendance.Name = "dgKidsAttendance";
            this.dgKidsAttendance.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgKidsAttendance.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgKidsAttendance.Size = new System.Drawing.Size(286, 306);
            this.dgKidsAttendance.TabIndex = 89;
            // 
            // txtStudentUID
            // 
            this.txtStudentUID.Location = new System.Drawing.Point(874, 667);
            this.txtStudentUID.Name = "txtStudentUID";
            this.txtStudentUID.Size = new System.Drawing.Size(209, 20);
            this.txtStudentUID.TabIndex = 91;
            this.txtStudentUID.Visible = false;
            // 
            // dgAdultAttendance
            // 
            this.dgAdultAttendance.AllowUserToAddRows = false;
            this.dgAdultAttendance.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAdultAttendance.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgAdultAttendance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgAdultAttendance.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgAdultAttendance.Location = new System.Drawing.Point(1053, 400);
            this.dgAdultAttendance.Name = "dgAdultAttendance";
            this.dgAdultAttendance.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAdultAttendance.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgAdultAttendance.Size = new System.Drawing.Size(286, 306);
            this.dgAdultAttendance.TabIndex = 89;
           
            // 
            // txtAvgKidsClasses
            // 
            this.txtAvgKidsClasses.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAvgKidsClasses.Location = new System.Drawing.Point(592, 27);
            this.txtAvgKidsClasses.Name = "txtAvgKidsClasses";
            this.txtAvgKidsClasses.Size = new System.Drawing.Size(42, 26);
            this.txtAvgKidsClasses.TabIndex = 93;
            this.txtAvgKidsClasses.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblKidsClassesPerMonth
            // 
            this.lblKidsClassesPerMonth.AutoSize = true;
            this.lblKidsClassesPerMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKidsClassesPerMonth.Location = new System.Drawing.Point(403, 29);
            this.lblKidsClassesPerMonth.Name = "lblKidsClassesPerMonth";
            this.lblKidsClassesPerMonth.Size = new System.Drawing.Size(179, 20);
            this.lblKidsClassesPerMonth.TabIndex = 94;
            this.lblKidsClassesPerMonth.Text = "Kids Classes per Month:";
            // 
            // txtAvgAdultClasses
            // 
            this.txtAvgAdultClasses.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAvgAdultClasses.Location = new System.Drawing.Point(592, 54);
            this.txtAvgAdultClasses.Name = "txtAvgAdultClasses";
            this.txtAvgAdultClasses.Size = new System.Drawing.Size(42, 26);
            this.txtAvgAdultClasses.TabIndex = 93;
            this.txtAvgAdultClasses.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblAdultClassesPerMonth
            // 
            this.lblAdultClassesPerMonth.AutoSize = true;
            this.lblAdultClassesPerMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdultClassesPerMonth.Location = new System.Drawing.Point(396, 55);
            this.lblAdultClassesPerMonth.Name = "lblAdultClassesPerMonth";
            this.lblAdultClassesPerMonth.Size = new System.Drawing.Size(186, 20);
            this.lblAdultClassesPerMonth.TabIndex = 94;
            this.lblAdultClassesPerMonth.Text = "Adult Classes per Month:";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.Control;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.Location = new System.Drawing.Point(1252, 6);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(87, 76);
            this.btnClose.TabIndex = 202;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(568, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(399, 20);
            this.label3.TabIndex = 94;
            this.label3.Text = "Avg Classes  Total Hrs  Avg Hours  Avg Missed Classes";
            // 
            // txtAvgKidsHrs
            // 
            this.txtAvgKidsHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAvgKidsHrs.Location = new System.Drawing.Point(762, 27);
            this.txtAvgKidsHrs.Name = "txtAvgKidsHrs";
            this.txtAvgKidsHrs.Size = new System.Drawing.Size(42, 26);
            this.txtAvgKidsHrs.TabIndex = 93;
            this.txtAvgKidsHrs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtAvgAdultHrs
            // 
            this.txtAvgAdultHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAvgAdultHrs.Location = new System.Drawing.Point(762, 54);
            this.txtAvgAdultHrs.Name = "txtAvgAdultHrs";
            this.txtAvgAdultHrs.Size = new System.Drawing.Size(42, 26);
            this.txtAvgAdultHrs.TabIndex = 93;
            this.txtAvgAdultHrs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtAvgKidsMissed
            // 
            this.txtAvgKidsMissed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAvgKidsMissed.Location = new System.Drawing.Point(853, 27);
            this.txtAvgKidsMissed.Name = "txtAvgKidsMissed";
            this.txtAvgKidsMissed.Size = new System.Drawing.Size(42, 26);
            this.txtAvgKidsMissed.TabIndex = 93;
            this.txtAvgKidsMissed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtAvgAdultMissed
            // 
            this.txtAvgAdultMissed.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAvgAdultMissed.Location = new System.Drawing.Point(853, 54);
            this.txtAvgAdultMissed.Name = "txtAvgAdultMissed";
            this.txtAvgAdultMissed.Size = new System.Drawing.Size(42, 26);
            this.txtAvgAdultMissed.TabIndex = 93;
            this.txtAvgAdultMissed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnClassInfo
            // 
            this.btnClassInfo.BackColor = System.Drawing.SystemColors.Control;
            this.btnClassInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClassInfo.Image = global::DojoSidekick.Properties.Resources.studentEdit;
            this.btnClassInfo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClassInfo.Location = new System.Drawing.Point(971, 4);
            this.btnClassInfo.Name = "btnClassInfo";
            this.btnClassInfo.Size = new System.Drawing.Size(112, 76);
            this.btnClassInfo.TabIndex = 202;
            this.btnClassInfo.Text = "Class Info";
            this.btnClassInfo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnClassInfo.UseVisualStyleBackColor = false;
            this.btnClassInfo.Click += new System.EventHandler(this.btnClassInfo_Click);
            // 
            // btnStudentInfo
            // 
            this.btnStudentInfo.BackColor = System.Drawing.SystemColors.Control;
            this.btnStudentInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStudentInfo.Image = global::DojoSidekick.Properties.Resources.Attendance;
            this.btnStudentInfo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnStudentInfo.Location = new System.Drawing.Point(1104, 6);
            this.btnStudentInfo.Name = "btnStudentInfo";
            this.btnStudentInfo.Size = new System.Drawing.Size(120, 76);
            this.btnStudentInfo.TabIndex = 202;
            this.btnStudentInfo.Text = "Student Info";
            this.btnStudentInfo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnStudentInfo.UseVisualStyleBackColor = false;
            this.btnStudentInfo.Click += new System.EventHandler(this.btnStudentInfo_Click);
            // 
            // dgKidsByClass
            // 
            this.dgKidsByClass.AllowUserToAddRows = false;
            this.dgKidsByClass.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgKidsByClass.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgKidsByClass.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgKidsByClass.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgKidsByClass.Location = new System.Drawing.Point(1053, 88);
            this.dgKidsByClass.Name = "dgKidsByClass";
            this.dgKidsByClass.ReadOnly = true;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgKidsByClass.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgKidsByClass.Size = new System.Drawing.Size(286, 306);
            this.dgKidsByClass.TabIndex = 204;
            this.dgKidsByClass.Visible = false;
            // 
            // dgAdultByMonth
            // 
            this.dgAdultByMonth.AllowUserToAddRows = false;
            this.dgAdultByMonth.AllowUserToDeleteRows = false;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAdultByMonth.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgAdultByMonth.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgAdultByMonth.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgAdultByMonth.Location = new System.Drawing.Point(1053, 400);
            this.dgAdultByMonth.Name = "dgAdultByMonth";
            this.dgAdultByMonth.ReadOnly = true;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgAdultByMonth.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgAdultByMonth.Size = new System.Drawing.Size(286, 306);
            this.dgAdultByMonth.TabIndex = 204;
            this.dgAdultByMonth.Visible = false;
            // 
            // pnlCover
            // 
            this.pnlCover.Location = new System.Drawing.Point(38, 138);
            this.pnlCover.Name = "pnlCover";
            this.pnlCover.Size = new System.Drawing.Size(953, 79);
            this.pnlCover.TabIndex = 205;
            this.pnlCover.Visible = false;
            // 
            // txtTotalKidsHrs
            // 
            this.txtTotalKidsHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalKidsHrs.Location = new System.Drawing.Point(678, 27);
            this.txtTotalKidsHrs.Name = "txtTotalKidsHrs";
            this.txtTotalKidsHrs.Size = new System.Drawing.Size(42, 26);
            this.txtTotalKidsHrs.TabIndex = 93;
            this.txtTotalKidsHrs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtTotalAdultHrs
            // 
            this.txtTotalAdultHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalAdultHrs.Location = new System.Drawing.Point(678, 54);
            this.txtTotalAdultHrs.Name = "txtTotalAdultHrs";
            this.txtTotalAdultHrs.Size = new System.Drawing.Size(42, 26);
            this.txtTotalAdultHrs.TabIndex = 93;
            this.txtTotalAdultHrs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tblstudentsTableAdapter
            // 
            this.tblstudentsTableAdapter.ClearBeforeFill = true;
            // 
            // frmStudentReview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1351, 735);
            this.Controls.Add(this.pnlCover);
            this.Controls.Add(this.dgAdultByMonth);
            this.Controls.Add(this.dgKidsByClass);
            this.Controls.Add(this.btnStudentInfo);
            this.Controls.Add(this.btnClassInfo);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblAdultClassesPerMonth);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblKidsClassesPerMonth);
            this.Controls.Add(this.txtAvgAdultMissed);
            this.Controls.Add(this.txtTotalAdultHrs);
            this.Controls.Add(this.txtAvgAdultHrs);
            this.Controls.Add(this.txtTotalKidsHrs);
            this.Controls.Add(this.txtAvgKidsMissed);
            this.Controls.Add(this.txtAvgKidsHrs);
            this.Controls.Add(this.txtAvgAdultClasses);
            this.Controls.Add(this.txtAvgKidsClasses);
            this.Controls.Add(this.txtStudentUID);
            this.Controls.Add(this.dgAdultAttendance);
            this.Controls.Add(this.dgKidsAttendance);
            this.Controls.Add(this.ddlSelectStudent);
            this.Name = "frmStudentReview";
            this.Text = "Attendance Review";
            this.Load += new System.EventHandler(this.frmStudentReview_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtStudentsOnlyBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgKidsAttendance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgAdultAttendance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgKidsByClass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgAdultByMonth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox ddlSelectStudent;
        private System.Windows.Forms.DataGridView dgKidsAttendance;
        private System.Windows.Forms.BindingSource dtStudentsOnlyBindingSource;
        private System.Windows.Forms.TextBox txtStudentUID;
        private System.Windows.Forms.DataGridView dgAdultAttendance;
        private System.Windows.Forms.TextBox txtAvgKidsClasses;
        private System.Windows.Forms.Label lblKidsClassesPerMonth;
        private System.Windows.Forms.TextBox txtAvgAdultClasses;
        private System.Windows.Forms.Label lblAdultClassesPerMonth;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAvgKidsHrs;
        private System.Windows.Forms.TextBox txtAvgAdultHrs;
        private System.Windows.Forms.TextBox txtAvgKidsMissed;
        private System.Windows.Forms.TextBox txtAvgAdultMissed;
        private System.Windows.Forms.Button btnClassInfo;
        private System.Windows.Forms.Button btnStudentInfo;
        private System.Windows.Forms.DataGridView dgKidsByClass;
        private System.Windows.Forms.DataGridView dgAdultByMonth;
        private System.Windows.Forms.Panel pnlCover;
        private System.Windows.Forms.TextBox txtTotalKidsHrs;
        private System.Windows.Forms.TextBox txtTotalAdultHrs;
        private DojoSidekickData DojoSidekickData;
        private DojoSidekickDataTableAdapters.tblstudentsTableAdapter tblstudentsTableAdapter;
    }
}

namespace DojoSidekick.dbLebanonDojoDataSetTableAdapters
{
    class dtStudentsOnlyTableAdapter
    {
        public dtStudentsOnlyTableAdapter()
        {
        }
    }

    class vwAttendanceSummaryTableAdapter
    {
        public vwAttendanceSummaryTableAdapter()
        {
        }
    }
}