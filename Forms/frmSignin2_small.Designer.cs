namespace DojoSidekick
{
    partial class frmSignIn2_small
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
            System.Windows.Forms.Label lastPromotionLabel1;
            System.Windows.Forms.Label adultsClassCountLabel;
            System.Windows.Forms.Label kidsClassCountLabel;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label adultAttendanceLast6moLabel;
            System.Windows.Forms.Label kidsAttendanceLast6moLabel;
            System.Windows.Forms.Label label6;
            System.Windows.Forms.Label label7;
            System.Windows.Forms.Label label8;
            System.Windows.Forms.Label label5;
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
            this.dtpCurrentDate = new System.Windows.Forms.DateTimePicker();
            this.studentIDTextBox = new System.Windows.Forms.TextBox();
            this.tblStudentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DojoSidekickData = new DojoSidekick.DojoSidekickData();
            this.lblClass = new System.Windows.Forms.Label();
            this.dgInstructors = new System.Windows.Forms.DataGridView();
            this.InstructorStudentIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InstructorFullnameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InstructorKidsColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.InstructorAdultColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.instructorKidsIcon = new System.Windows.Forms.DataGridViewImageColumn();
            this.instructorAdultIcon = new System.Windows.Forms.DataGridViewImageColumn();
            this.MemberType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgStudents = new System.Windows.Forms.DataGridView();
            this.StudentStudentIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StudentFullNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentKidsIcon = new System.Windows.Forms.DataGridViewImageColumn();
            this.studentAdultIcon = new System.Windows.Forms.DataGridViewImageColumn();
            this.StudentKidsColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.StudentAdultColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.txtAdultHrs = new System.Windows.Forms.TextBox();
            this.txtKidsHrs = new System.Windows.Forms.TextBox();
            this.currentRankTextBox = new System.Windows.Forms.TextBox();
            this.currentRank_TextTextBox = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.pnlStudent = new System.Windows.Forms.Panel();
            this.kidsAttendanceLast6moTextBox = new System.Windows.Forms.TextBox();
            this.adultAttendanceLast6moTextBox = new System.Windows.Forms.TextBox();
            this.kidsAttendanceSincePromotionTextBox = new System.Windows.Forms.TextBox();
            this.adultAttendanceSincePromotionTextBox = new System.Windows.Forms.TextBox();
            this.txtPaymentType = new System.Windows.Forms.TextBox();
            this.txtNextPmtPanel = new System.Windows.Forms.TextBox();
            this.txtParents = new System.Windows.Forms.TextBox();
            this.dgClassesToday = new System.Windows.Forms.DataGridView();
            this.tblStudentsWithMemberTypesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.adultsClassCountTextBox = new System.Windows.Forms.TextBox();
            this.kidsClassCountTextBox = new System.Windows.Forms.TextBox();
            this.dgVisitors = new System.Windows.Forms.DataGridView();
            this.VisitorStudentIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VisitorFullNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.visitorKidsIcon = new System.Windows.Forms.DataGridViewImageColumn();
            this.visitorAdultIcon = new System.Windows.Forms.DataGridViewImageColumn();
            this.VisitorKidsColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.VisitorAdultColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tmrDateCheck = new System.Windows.Forms.Timer(this.components);
            this.lblTimerCheck = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbxAutoUpdate = new System.Windows.Forms.CheckBox();
            this.btnVisitor = new System.Windows.Forms.Button();
            this.btnEditStudent = new System.Windows.Forms.Button();
            this.btnClearClass = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.picAdultCheck = new System.Windows.Forms.PictureBox();
            this.picAdultX = new System.Windows.Forms.PictureBox();
            this.picKidsCheck = new System.Windows.Forms.PictureBox();
            this.picKidsX = new System.Windows.Forms.PictureBox();
            this.btnToday = new System.Windows.Forms.Button();
            this.txtStudentUID = new System.Windows.Forms.TextBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.txtNextPmtDateMain = new System.Windows.Forms.TextBox();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.lblKidsPct = new System.Windows.Forms.Label();
            this.lblAdultPct = new System.Windows.Forms.Label();
            this.btnStudentUP = new System.Windows.Forms.Button();
            this.btnStudentDown = new System.Windows.Forms.Button();
            this.tblRankTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblRankTableAdapter();
            this.tblstudentsTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblstudentsTableAdapter();
            this.btnNewVisitor = new System.Windows.Forms.Button();
            this.tblStudentsWithMemberTypesTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblStudentsWithMemberTypesTableAdapter();
            this.ckbxAutoClearInactiveStudents = new System.Windows.Forms.CheckBox();
            this.lblCurrentWeekday = new System.Windows.Forms.Label();
            this.pnlPrepay = new System.Windows.Forms.Panel();
            this.btnPrePayOK = new System.Windows.Forms.Button();
            this.dgPrepay = new System.Windows.Forms.DataGridView();
            this.pnlTimer = new System.Windows.Forms.Panel();
            this.cbxTest = new System.Windows.Forms.CheckBox();
            this.txtRoundCounter = new System.Windows.Forms.TextBox();
            this.lblStatusIndicator = new System.Windows.Forms.Label();
            this.lblRoundMode = new System.Windows.Forms.Label();
            this.btnSpotify = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btn2Bells = new System.Windows.Forms.Button();
            this.btnPlayChime = new System.Windows.Forms.Button();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnResume = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnGo = new System.Windows.Forms.Button();
            this.ddlRoundCounter = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblTime1 = new System.Windows.Forms.Label();
            this.lstRest = new System.Windows.Forms.ListBox();
            this.lstTime = new System.Windows.Forms.ListBox();
            this.cbxOpenSpotify = new System.Windows.Forms.CheckBox();
            this.btnTimer = new System.Windows.Forms.Button();
            this.btnSlideshow = new System.Windows.Forms.Button();
            lastPromotionLabel1 = new System.Windows.Forms.Label();
            adultsClassCountLabel = new System.Windows.Forms.Label();
            kidsClassCountLabel = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            adultAttendanceLast6moLabel = new System.Windows.Forms.Label();
            kidsAttendanceLast6moLabel = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgInstructors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgStudents)).BeginInit();
            this.pnlStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgClassesToday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsWithMemberTypesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgVisitors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAdultCheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAdultX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKidsCheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKidsX)).BeginInit();
            this.pnlPrepay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPrepay)).BeginInit();
            this.pnlTimer.SuspendLayout();
            this.SuspendLayout();
            // 
            // lastPromotionLabel1
            // 
            lastPromotionLabel1.AutoSize = true;
            lastPromotionLabel1.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lastPromotionLabel1.Location = new System.Drawing.Point(16, 61);
            lastPromotionLabel1.Name = "lastPromotionLabel1";
            lastPromotionLabel1.Size = new System.Drawing.Size(122, 23);
            lastPromotionLabel1.TabIndex = 133;
            lastPromotionLabel1.Text = "Last Promotion:";
            // 
            // adultsClassCountLabel
            // 
            adultsClassCountLabel.AutoSize = true;
            adultsClassCountLabel.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            adultsClassCountLabel.Location = new System.Drawing.Point(250, 81);
            adultsClassCountLabel.Name = "adultsClassCountLabel";
            adultsClassCountLabel.Size = new System.Drawing.Size(192, 23);
            adultsClassCountLabel.TabIndex = 136;
            adultsClassCountLabel.Text = "Adults Class Checked In:";
            // 
            // kidsClassCountLabel
            // 
            kidsClassCountLabel.AutoSize = true;
            kidsClassCountLabel.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            kidsClassCountLabel.Location = new System.Drawing.Point(16, 81);
            kidsClassCountLabel.Name = "kidsClassCountLabel";
            kidsClassCountLabel.Size = new System.Drawing.Size(175, 23);
            kidsClassCountLabel.TabIndex = 137;
            kidsClassCountLabel.Text = "Kids Class Checked In:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label3.Location = new System.Drawing.Point(65, 6);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(73, 23);
            label3.TabIndex = 136;
            label3.Text = "Started:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label2.Location = new System.Drawing.Point(25, 33);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(113, 23);
            label2.TabIndex = 137;
            label2.Text = "Current Rank:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label4.Location = new System.Drawing.Point(69, 89);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(69, 23);
            label4.TabIndex = 138;
            label4.Text = "Parents:";
            // 
            // adultAttendanceLast6moLabel
            // 
            adultAttendanceLast6moLabel.AutoSize = true;
            adultAttendanceLast6moLabel.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            adultAttendanceLast6moLabel.Location = new System.Drawing.Point(7, 179);
            adultAttendanceLast6moLabel.Name = "adultAttendanceLast6moLabel";
            adultAttendanceLast6moLabel.Size = new System.Drawing.Size(131, 23);
            adultAttendanceLast6moLabel.TabIndex = 223;
            adultAttendanceLast6moLabel.Text = "Since Promotion:";
            // 
            // kidsAttendanceLast6moLabel
            // 
            kidsAttendanceLast6moLabel.AutoSize = true;
            kidsAttendanceLast6moLabel.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            kidsAttendanceLast6moLabel.Location = new System.Drawing.Point(19, 208);
            kidsAttendanceLast6moLabel.Name = "kidsAttendanceLast6moLabel";
            kidsAttendanceLast6moLabel.Size = new System.Drawing.Size(119, 23);
            kidsAttendanceLast6moLabel.TabIndex = 224;
            kidsAttendanceLast6moLabel.Text = "Last 6 Months:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label6.Location = new System.Drawing.Point(261, 123);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(93, 23);
            label6.TabIndex = 226;
            label6.Text = "Attendance";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label7.Location = new System.Drawing.Point(204, 143);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(51, 23);
            label7.TabIndex = 227;
            label7.Text = "Adult";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label8.Location = new System.Drawing.Point(371, 143);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(41, 23);
            label8.TabIndex = 228;
            label8.Text = "Kids";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new System.Drawing.Font("Comic Sans MS", 15.75F);
            label5.Location = new System.Drawing.Point(318, 14);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(273, 29);
            label5.TabIndex = 230;
            label5.Text = "Upcoming Prepay Students";
            // 
            // dtpCurrentDate
            // 
            this.dtpCurrentDate.CalendarFont = new System.Drawing.Font("Arial Black", 35F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCurrentDate.CustomFormat = "MMM - dd - yyyy";
            this.dtpCurrentDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dtpCurrentDate.Font = new System.Drawing.Font("Arial Black", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCurrentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCurrentDate.Location = new System.Drawing.Point(1, 7);
            this.dtpCurrentDate.Margin = new System.Windows.Forms.Padding(0);
            this.dtpCurrentDate.Name = "dtpCurrentDate";
            this.dtpCurrentDate.Size = new System.Drawing.Size(602, 68);
            this.dtpCurrentDate.TabIndex = 3;
            this.dtpCurrentDate.ValueChanged += new System.EventHandler(this.dtpCurrentDate_ValueChanged);
            // 
            // studentIDTextBox
            // 
            this.studentIDTextBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.studentIDTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.studentIDTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "StudentID", true));
            this.studentIDTextBox.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentIDTextBox.Location = new System.Drawing.Point(717, 603);
            this.studentIDTextBox.Name = "studentIDTextBox";
            this.studentIDTextBox.Size = new System.Drawing.Size(79, 19);
            this.studentIDTextBox.TabIndex = 8;
            // 
            // tblStudentsBindingSource
            // 
            this.tblStudentsBindingSource.DataMember = "tblstudents";
            this.tblStudentsBindingSource.DataSource = this.DojoSidekickData;
            // 
            // DojoSidekickData
            // 
            this.DojoSidekickData.DataSetName = "DojoSidekickData";
            this.DojoSidekickData.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClass.Location = new System.Drawing.Point(900, 178);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(251, 45);
            this.lblClass.TabIndex = 119;
            this.lblClass.Text = "Kids      Adult";
            // 
            // dgInstructors
            // 
            this.dgInstructors.AllowUserToAddRows = false;
            this.dgInstructors.AllowUserToDeleteRows = false;
            this.dgInstructors.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgInstructors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgInstructors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgInstructors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.InstructorStudentIDColumn,
            this.InstructorFullnameColumn,
            this.InstructorKidsColumn,
            this.InstructorAdultColumn,
            this.instructorKidsIcon,
            this.instructorAdultIcon,
            this.MemberType});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgInstructors.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgInstructors.EnableHeadersVisualStyles = false;
            this.dgInstructors.Location = new System.Drawing.Point(2, 110);
            this.dgInstructors.Name = "dgInstructors";
            this.dgInstructors.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgInstructors.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgInstructors.RowHeadersVisible = false;
            this.dgInstructors.RowHeadersWidth = 10;
            this.dgInstructors.RowTemplate.Height = 25;
            this.dgInstructors.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgInstructors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgInstructors.Size = new System.Drawing.Size(288, 292);
            this.dgInstructors.TabIndex = 121;
            this.dgInstructors.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgInstructors_DataBindingComplete);
            this.dgInstructors.SelectionChanged += new System.EventHandler(this.dgInstructors_SelectionChanged);
            // 
            // InstructorStudentIDColumn
            // 
            this.InstructorStudentIDColumn.DataPropertyName = "StudentID";
            this.InstructorStudentIDColumn.HeaderText = "StudentID";
            this.InstructorStudentIDColumn.Name = "InstructorStudentIDColumn";
            this.InstructorStudentIDColumn.ReadOnly = true;
            this.InstructorStudentIDColumn.Visible = false;
            // 
            // InstructorFullnameColumn
            // 
            this.InstructorFullnameColumn.DataPropertyName = "FullName";
            this.InstructorFullnameColumn.HeaderText = "Instructors";
            this.InstructorFullnameColumn.Name = "InstructorFullnameColumn";
            this.InstructorFullnameColumn.ReadOnly = true;
            this.InstructorFullnameColumn.Width = 200;
            // 
            // InstructorKidsColumn
            // 
            this.InstructorKidsColumn.DataPropertyName = "KidsClassPresent";
            this.InstructorKidsColumn.HeaderText = "K";
            this.InstructorKidsColumn.Name = "InstructorKidsColumn";
            this.InstructorKidsColumn.ReadOnly = true;
            this.InstructorKidsColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.InstructorKidsColumn.Visible = false;
            this.InstructorKidsColumn.Width = 40;
            // 
            // InstructorAdultColumn
            // 
            this.InstructorAdultColumn.DataPropertyName = "AdultClassPresent";
            this.InstructorAdultColumn.HeaderText = "A";
            this.InstructorAdultColumn.Name = "InstructorAdultColumn";
            this.InstructorAdultColumn.ReadOnly = true;
            this.InstructorAdultColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.InstructorAdultColumn.Visible = false;
            this.InstructorAdultColumn.Width = 40;
            // 
            // instructorKidsIcon
            // 
            this.instructorKidsIcon.HeaderText = "K";
            this.instructorKidsIcon.Name = "instructorKidsIcon";
            this.instructorKidsIcon.ReadOnly = true;
            this.instructorKidsIcon.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.instructorKidsIcon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.instructorKidsIcon.Width = 40;
            // 
            // instructorAdultIcon
            // 
            this.instructorAdultIcon.HeaderText = "A";
            this.instructorAdultIcon.Name = "instructorAdultIcon";
            this.instructorAdultIcon.ReadOnly = true;
            this.instructorAdultIcon.Width = 40;
            // 
            // MemberType
            // 
            this.MemberType.DataPropertyName = "MemberType";
            this.MemberType.HeaderText = "Type";
            this.MemberType.Name = "MemberType";
            this.MemberType.ReadOnly = true;
            this.MemberType.Visible = false;
            // 
            // dgStudents
            // 
            this.dgStudents.AllowUserToAddRows = false;
            this.dgStudents.AllowUserToDeleteRows = false;
            this.dgStudents.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgStudents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.StudentStudentIDColumn,
            this.StudentFullNameColumn,
            this.studentKidsIcon,
            this.studentAdultIcon,
            this.StudentKidsColumn,
            this.StudentAdultColumn});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgStudents.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgStudents.Location = new System.Drawing.Point(296, 110);
            this.dgStudents.Name = "dgStudents";
            this.dgStudents.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgStudents.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgStudents.RowHeadersVisible = false;
            this.dgStudents.RowHeadersWidth = 10;
            this.dgStudents.RowTemplate.Height = 25;
            this.dgStudents.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgStudents.Size = new System.Drawing.Size(415, 569);
            this.dgStudents.TabIndex = 122;
            this.dgStudents.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgStudents_DataBindingComplete);
            this.dgStudents.SelectionChanged += new System.EventHandler(this.dgStudents_SelectionChanged);
            // 
            // StudentStudentIDColumn
            // 
            this.StudentStudentIDColumn.DataPropertyName = "StudentID";
            this.StudentStudentIDColumn.HeaderText = "StudentID";
            this.StudentStudentIDColumn.Name = "StudentStudentIDColumn";
            this.StudentStudentIDColumn.ReadOnly = true;
            this.StudentStudentIDColumn.Visible = false;
            // 
            // StudentFullNameColumn
            // 
            this.StudentFullNameColumn.DataPropertyName = "FullName";
            this.StudentFullNameColumn.HeaderText = "                Students";
            this.StudentFullNameColumn.Name = "StudentFullNameColumn";
            this.StudentFullNameColumn.ReadOnly = true;
            this.StudentFullNameColumn.Width = 325;
            // 
            // studentKidsIcon
            // 
            this.studentKidsIcon.HeaderText = "K";
            this.studentKidsIcon.Name = "studentKidsIcon";
            this.studentKidsIcon.ReadOnly = true;
            this.studentKidsIcon.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.studentKidsIcon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.studentKidsIcon.Width = 40;
            // 
            // studentAdultIcon
            // 
            this.studentAdultIcon.HeaderText = "A";
            this.studentAdultIcon.Name = "studentAdultIcon";
            this.studentAdultIcon.ReadOnly = true;
            this.studentAdultIcon.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.studentAdultIcon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.studentAdultIcon.Width = 40;
            // 
            // StudentKidsColumn
            // 
            this.StudentKidsColumn.DataPropertyName = "KidsClassPresent";
            this.StudentKidsColumn.HeaderText = "K";
            this.StudentKidsColumn.Name = "StudentKidsColumn";
            this.StudentKidsColumn.ReadOnly = true;
            this.StudentKidsColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.StudentKidsColumn.Visible = false;
            this.StudentKidsColumn.Width = 50;
            // 
            // StudentAdultColumn
            // 
            this.StudentAdultColumn.DataPropertyName = "AdultClassPresent";
            this.StudentAdultColumn.HeaderText = "A";
            this.StudentAdultColumn.Name = "StudentAdultColumn";
            this.StudentAdultColumn.ReadOnly = true;
            this.StudentAdultColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.StudentAdultColumn.Visible = false;
            this.StudentAdultColumn.Width = 50;
            // 
            // txtStudentName
            // 
            this.txtStudentName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(153)))));
            this.txtStudentName.Font = new System.Drawing.Font("Comic Sans MS", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStudentName.ForeColor = System.Drawing.SystemColors.Window;
            this.txtStudentName.Location = new System.Drawing.Point(717, 115);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(612, 56);
            this.txtStudentName.TabIndex = 123;
            this.txtStudentName.Text = "Jeff Lusk";
            this.txtStudentName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtStudentName.TextChanged += new System.EventHandler(this.txtStudentName_TextChanged);
            // 
            // txtAdultHrs
            // 
            this.txtAdultHrs.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdultHrs.Location = new System.Drawing.Point(717, 603);
            this.txtAdultHrs.Name = "txtAdultHrs";
            this.txtAdultHrs.Size = new System.Drawing.Size(44, 30);
            this.txtAdultHrs.TabIndex = 126;
            this.txtAdultHrs.Text = "1.5";
            this.txtAdultHrs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAdultHrs.Visible = false;
            // 
            // txtKidsHrs
            // 
            this.txtKidsHrs.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKidsHrs.Location = new System.Drawing.Point(717, 603);
            this.txtKidsHrs.Name = "txtKidsHrs";
            this.txtKidsHrs.Size = new System.Drawing.Size(44, 30);
            this.txtKidsHrs.TabIndex = 124;
            this.txtKidsHrs.Text = "1.5";
            this.txtKidsHrs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtKidsHrs.Visible = false;
            // 
            // currentRankTextBox
            // 
            this.currentRankTextBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.currentRankTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.currentRankTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "CurrentRank", true));
            this.currentRankTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentRankTextBox.Location = new System.Drawing.Point(157, 34);
            this.currentRankTextBox.Name = "currentRankTextBox";
            this.currentRankTextBox.Size = new System.Drawing.Size(93, 23);
            this.currentRankTextBox.TabIndex = 131;
            // 
            // currentRank_TextTextBox
            // 
            this.currentRank_TextTextBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.currentRank_TextTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.currentRank_TextTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "CurrentRank_Text", true));
            this.currentRank_TextTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentRank_TextTextBox.Location = new System.Drawing.Point(249, 34);
            this.currentRank_TextTextBox.Name = "currentRank_TextTextBox";
            this.currentRank_TextTextBox.Size = new System.Drawing.Size(239, 23);
            this.currentRank_TextTextBox.TabIndex = 132;
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox2.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "DateStart", true));
            this.textBox2.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(157, 6);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(135, 23);
            this.textBox2.TabIndex = 135;
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox3.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "LastPromotion", true));
            this.textBox3.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(157, 61);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(219, 23);
            this.textBox3.TabIndex = 135;
            // 
            // pnlStudent
            // 
            this.pnlStudent.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlStudent.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlStudent.Controls.Add(label8);
            this.pnlStudent.Controls.Add(label7);
            this.pnlStudent.Controls.Add(label6);
            this.pnlStudent.Controls.Add(kidsAttendanceLast6moLabel);
            this.pnlStudent.Controls.Add(this.kidsAttendanceLast6moTextBox);
            this.pnlStudent.Controls.Add(adultAttendanceLast6moLabel);
            this.pnlStudent.Controls.Add(this.adultAttendanceLast6moTextBox);
            this.pnlStudent.Controls.Add(this.kidsAttendanceSincePromotionTextBox);
            this.pnlStudent.Controls.Add(this.adultAttendanceSincePromotionTextBox);
            this.pnlStudent.Controls.Add(this.txtPaymentType);
            this.pnlStudent.Controls.Add(this.txtNextPmtPanel);
            this.pnlStudent.Controls.Add(this.txtParents);
            this.pnlStudent.Controls.Add(label4);
            this.pnlStudent.Controls.Add(label2);
            this.pnlStudent.Controls.Add(label3);
            this.pnlStudent.Controls.Add(this.textBox2);
            this.pnlStudent.Controls.Add(this.currentRankTextBox);
            this.pnlStudent.Controls.Add(this.textBox3);
            this.pnlStudent.Controls.Add(this.currentRank_TextTextBox);
            this.pnlStudent.Controls.Add(lastPromotionLabel1);
            this.pnlStudent.Location = new System.Drawing.Point(717, 319);
            this.pnlStudent.Name = "pnlStudent";
            this.pnlStudent.Size = new System.Drawing.Size(597, 242);
            this.pnlStudent.TabIndex = 136;
            // 
            // kidsAttendanceLast6moTextBox
            // 
            this.kidsAttendanceLast6moTextBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.kidsAttendanceLast6moTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kidsAttendanceLast6moTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "kidsAttendanceLast6mo", true));
            this.kidsAttendanceLast6moTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kidsAttendanceLast6moTextBox.Location = new System.Drawing.Point(324, 204);
            this.kidsAttendanceLast6moTextBox.Name = "kidsAttendanceLast6moTextBox";
            this.kidsAttendanceLast6moTextBox.Size = new System.Drawing.Size(128, 30);
            this.kidsAttendanceLast6moTextBox.TabIndex = 225;
            // 
            // adultAttendanceLast6moTextBox
            // 
            this.adultAttendanceLast6moTextBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.adultAttendanceLast6moTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.adultAttendanceLast6moTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "kidsAttendanceSincePromotion", true));
            this.adultAttendanceLast6moTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adultAttendanceLast6moTextBox.Location = new System.Drawing.Point(324, 171);
            this.adultAttendanceLast6moTextBox.Name = "adultAttendanceLast6moTextBox";
            this.adultAttendanceLast6moTextBox.Size = new System.Drawing.Size(128, 30);
            this.adultAttendanceLast6moTextBox.TabIndex = 224;
            // 
            // kidsAttendanceSincePromotionTextBox
            // 
            this.kidsAttendanceSincePromotionTextBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.kidsAttendanceSincePromotionTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.kidsAttendanceSincePromotionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "adultAttendanceLast6mo", true));
            this.kidsAttendanceSincePromotionTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kidsAttendanceSincePromotionTextBox.Location = new System.Drawing.Point(155, 204);
            this.kidsAttendanceSincePromotionTextBox.Name = "kidsAttendanceSincePromotionTextBox";
            this.kidsAttendanceSincePromotionTextBox.Size = new System.Drawing.Size(146, 30);
            this.kidsAttendanceSincePromotionTextBox.TabIndex = 223;
            // 
            // adultAttendanceSincePromotionTextBox
            // 
            this.adultAttendanceSincePromotionTextBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.adultAttendanceSincePromotionTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.adultAttendanceSincePromotionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "adultAttendanceSincePromotion", true));
            this.adultAttendanceSincePromotionTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adultAttendanceSincePromotionTextBox.Location = new System.Drawing.Point(155, 172);
            this.adultAttendanceSincePromotionTextBox.Name = "adultAttendanceSincePromotionTextBox";
            this.adultAttendanceSincePromotionTextBox.Size = new System.Drawing.Size(146, 30);
            this.adultAttendanceSincePromotionTextBox.TabIndex = 222;
            // 
            // txtPaymentType
            // 
            this.txtPaymentType.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtPaymentType.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPaymentType.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaymentType.Location = new System.Drawing.Point(360, 210);
            this.txtPaymentType.Name = "txtPaymentType";
            this.txtPaymentType.Size = new System.Drawing.Size(42, 23);
            this.txtPaymentType.TabIndex = 142;
            this.txtPaymentType.Visible = false;
            this.txtPaymentType.TextChanged += new System.EventHandler(this.txtPaymentType_TextChanged);
            // 
            // txtNextPmtPanel
            // 
            this.txtNextPmtPanel.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtNextPmtPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNextPmtPanel.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNextPmtPanel.Location = new System.Drawing.Point(252, 213);
            this.txtNextPmtPanel.Name = "txtNextPmtPanel";
            this.txtNextPmtPanel.Size = new System.Drawing.Size(131, 23);
            this.txtNextPmtPanel.TabIndex = 141;
            this.txtNextPmtPanel.Visible = false;
            // 
            // txtParents
            // 
            this.txtParents.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtParents.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtParents.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Parents", true));
            this.txtParents.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtParents.Location = new System.Drawing.Point(157, 89);
            this.txtParents.Name = "txtParents";
            this.txtParents.Size = new System.Drawing.Size(331, 23);
            this.txtParents.TabIndex = 139;
            // 
            // dgClassesToday
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgClassesToday.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgClassesToday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgClassesToday.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgClassesToday.Location = new System.Drawing.Point(717, 603);
            this.dgClassesToday.Name = "dgClassesToday";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgClassesToday.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgClassesToday.Size = new System.Drawing.Size(67, 30);
            this.dgClassesToday.TabIndex = 222;
            this.dgClassesToday.Visible = false;
            // 
            // tblStudentsWithMemberTypesBindingSource
            // 
            this.tblStudentsWithMemberTypesBindingSource.DataMember = "tblStudentsWithMemberTypes";
            this.tblStudentsWithMemberTypesBindingSource.DataSource = this.DojoSidekickData;
            // 
            // adultsClassCountTextBox
            // 
            this.adultsClassCountTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.adultsClassCountTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.adultsClassCountTextBox.Location = new System.Drawing.Point(451, 78);
            this.adultsClassCountTextBox.Name = "adultsClassCountTextBox";
            this.adultsClassCountTextBox.Size = new System.Drawing.Size(50, 30);
            this.adultsClassCountTextBox.TabIndex = 137;
            this.adultsClassCountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // kidsClassCountTextBox
            // 
            this.kidsClassCountTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.kidsClassCountTextBox.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kidsClassCountTextBox.Location = new System.Drawing.Point(197, 78);
            this.kidsClassCountTextBox.Name = "kidsClassCountTextBox";
            this.kidsClassCountTextBox.Size = new System.Drawing.Size(50, 30);
            this.kidsClassCountTextBox.TabIndex = 138;
            this.kidsClassCountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dgVisitors
            // 
            this.dgVisitors.AllowUserToAddRows = false;
            this.dgVisitors.AllowUserToDeleteRows = false;
            this.dgVisitors.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgVisitors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgVisitors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.VisitorStudentIDColumn,
            this.VisitorFullNameColumn,
            this.visitorKidsIcon,
            this.visitorAdultIcon,
            this.VisitorKidsColumn,
            this.VisitorAdultColumn});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgVisitors.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgVisitors.Location = new System.Drawing.Point(2, 408);
            this.dgVisitors.Name = "dgVisitors";
            this.dgVisitors.ReadOnly = true;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitors.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgVisitors.RowHeadersVisible = false;
            this.dgVisitors.RowHeadersWidth = 10;
            this.dgVisitors.RowTemplate.Height = 25;
            this.dgVisitors.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgVisitors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgVisitors.Size = new System.Drawing.Size(288, 271);
            this.dgVisitors.TabIndex = 141;
            this.dgVisitors.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgVisitors_DataBindingComplete);
            this.dgVisitors.SelectionChanged += new System.EventHandler(this.dgVisitors_SelectionChanged);
            // 
            // VisitorStudentIDColumn
            // 
            this.VisitorStudentIDColumn.DataPropertyName = "StudentID";
            this.VisitorStudentIDColumn.HeaderText = "StudentID";
            this.VisitorStudentIDColumn.Name = "VisitorStudentIDColumn";
            this.VisitorStudentIDColumn.ReadOnly = true;
            this.VisitorStudentIDColumn.Visible = false;
            // 
            // VisitorFullNameColumn
            // 
            this.VisitorFullNameColumn.DataPropertyName = "FullName";
            this.VisitorFullNameColumn.HeaderText = "          Visitors";
            this.VisitorFullNameColumn.Name = "VisitorFullNameColumn";
            this.VisitorFullNameColumn.ReadOnly = true;
            this.VisitorFullNameColumn.Width = 200;
            // 
            // visitorKidsIcon
            // 
            this.visitorKidsIcon.HeaderText = "K";
            this.visitorKidsIcon.Name = "visitorKidsIcon";
            this.visitorKidsIcon.ReadOnly = true;
            this.visitorKidsIcon.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.visitorKidsIcon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.visitorKidsIcon.Width = 40;
            // 
            // visitorAdultIcon
            // 
            this.visitorAdultIcon.HeaderText = "A";
            this.visitorAdultIcon.Name = "visitorAdultIcon";
            this.visitorAdultIcon.ReadOnly = true;
            this.visitorAdultIcon.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.visitorAdultIcon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.visitorAdultIcon.Width = 40;
            // 
            // VisitorKidsColumn
            // 
            this.VisitorKidsColumn.DataPropertyName = "KidsClassPresent";
            this.VisitorKidsColumn.HeaderText = "K";
            this.VisitorKidsColumn.Name = "VisitorKidsColumn";
            this.VisitorKidsColumn.ReadOnly = true;
            this.VisitorKidsColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.VisitorKidsColumn.Visible = false;
            this.VisitorKidsColumn.Width = 50;
            // 
            // VisitorAdultColumn
            // 
            this.VisitorAdultColumn.DataPropertyName = "AdultClassPresent";
            this.VisitorAdultColumn.HeaderText = "A";
            this.VisitorAdultColumn.Name = "VisitorAdultColumn";
            this.VisitorAdultColumn.ReadOnly = true;
            this.VisitorAdultColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.VisitorAdultColumn.Visible = false;
            this.VisitorAdultColumn.Width = 50;
            // 
            // tmrDateCheck
            // 
            this.tmrDateCheck.Enabled = true;
            this.tmrDateCheck.Interval = 1000;
            this.tmrDateCheck.Tick += new System.EventHandler(this.tmrDateCheck_Tick);
            // 
            // lblTimerCheck
            // 
            this.lblTimerCheck.AutoSize = true;
            this.lblTimerCheck.Location = new System.Drawing.Point(182, 57);
            this.lblTimerCheck.Name = "lblTimerCheck";
            this.lblTimerCheck.Size = new System.Drawing.Size(35, 13);
            this.lblTimerCheck.TabIndex = 142;
            this.lblTimerCheck.Text = "label4";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(-247, 57);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(35, 13);
            this.lblStatus.TabIndex = 143;
            this.lblStatus.Text = "label4";
            // 
            // cbxAutoUpdate
            // 
            this.cbxAutoUpdate.AutoSize = true;
            this.cbxAutoUpdate.Checked = true;
            this.cbxAutoUpdate.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbxAutoUpdate.Location = new System.Drawing.Point(793, 567);
            this.cbxAutoUpdate.Name = "cbxAutoUpdate";
            this.cbxAutoUpdate.Size = new System.Drawing.Size(255, 17);
            this.cbxAutoUpdate.TabIndex = 144;
            this.cbxAutoUpdate.Text = "Automatically Update Form When Date Changes";
            this.cbxAutoUpdate.UseVisualStyleBackColor = true;
            // 
            // btnVisitor
            // 
            this.btnVisitor.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVisitor.Image = global::DojoSidekick.Properties.Resources._4_4;
            this.btnVisitor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnVisitor.Location = new System.Drawing.Point(1184, 603);
            this.btnVisitor.Name = "btnVisitor";
            this.btnVisitor.Size = new System.Drawing.Size(97, 76);
            this.btnVisitor.TabIndex = 140;
            this.btnVisitor.Text = "Visitors";
            this.btnVisitor.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnVisitor.UseVisualStyleBackColor = true;
            this.btnVisitor.Visible = false;
            this.btnVisitor.Click += new System.EventHandler(this.btnVisitor_Click);
            // 
            // btnEditStudent
            // 
            this.btnEditStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditStudent.Image = global::DojoSidekick.Properties.Resources.addedit;
            this.btnEditStudent.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEditStudent.Location = new System.Drawing.Point(1074, 603);
            this.btnEditStudent.Name = "btnEditStudent";
            this.btnEditStudent.Size = new System.Drawing.Size(97, 76);
            this.btnEditStudent.TabIndex = 140;
            this.btnEditStudent.Text = "Edit";
            this.btnEditStudent.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEditStudent.UseVisualStyleBackColor = true;
            this.btnEditStudent.Click += new System.EventHandler(this.btnEditStudent_Click);
            // 
            // btnClearClass
            // 
            this.btnClearClass.BackColor = System.Drawing.Color.Transparent;
            this.btnClearClass.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnClearClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearClass.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnClearClass.Image = global::DojoSidekick.Properties.Resources.edit_clear;
            this.btnClearClass.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClearClass.Location = new System.Drawing.Point(834, 603);
            this.btnClearClass.Name = "btnClearClass";
            this.btnClearClass.Size = new System.Drawing.Size(97, 76);
            this.btnClearClass.TabIndex = 139;
            this.btnClearClass.Text = "Clear";
            this.btnClearClass.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnClearClass.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnClearClass.UseVisualStyleBackColor = false;
            this.btnClearClass.Click += new System.EventHandler(this.btnClearClass_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.SystemColors.Control;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnExit.Location = new System.Drawing.Point(1219, 9);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(95, 83);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "Close";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // picAdultCheck
            // 
            this.picAdultCheck.BackColor = System.Drawing.Color.Transparent;
            this.picAdultCheck.Image = global::DojoSidekick.Properties.Resources.martial_arts_2;
            this.picAdultCheck.Location = new System.Drawing.Point(1050, 218);
            this.picAdultCheck.Name = "picAdultCheck";
            this.picAdultCheck.Size = new System.Drawing.Size(92, 92);
            this.picAdultCheck.TabIndex = 7;
            this.picAdultCheck.TabStop = false;
            this.picAdultCheck.Click += new System.EventHandler(this.picAdultCheck_Click);
            // 
            // picAdultX
            // 
            this.picAdultX.BackColor = System.Drawing.Color.Transparent;
            this.picAdultX.Image = global::DojoSidekick.Properties.Resources.Delete_h;
            this.picAdultX.Location = new System.Drawing.Point(1051, 237);
            this.picAdultX.Name = "picAdultX";
            this.picAdultX.Size = new System.Drawing.Size(61, 62);
            this.picAdultX.TabIndex = 6;
            this.picAdultX.TabStop = false;
            this.picAdultX.Click += new System.EventHandler(this.picAdultX_Click);
            // 
            // picKidsCheck
            // 
            this.picKidsCheck.BackColor = System.Drawing.Color.Transparent;
            this.picKidsCheck.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picKidsCheck.Image = global::DojoSidekick.Properties.Resources.martial_arts_2;
            this.picKidsCheck.Location = new System.Drawing.Point(896, 221);
            this.picKidsCheck.Name = "picKidsCheck";
            this.picKidsCheck.Size = new System.Drawing.Size(95, 92);
            this.picKidsCheck.TabIndex = 7;
            this.picKidsCheck.TabStop = false;
            this.picKidsCheck.Click += new System.EventHandler(this.picKidsCheck_Click);
            // 
            // picKidsX
            // 
            this.picKidsX.BackColor = System.Drawing.Color.Transparent;
            this.picKidsX.Image = global::DojoSidekick.Properties.Resources.Delete_h;
            this.picKidsX.Location = new System.Drawing.Point(905, 241);
            this.picKidsX.Name = "picKidsX";
            this.picKidsX.Size = new System.Drawing.Size(61, 62);
            this.picKidsX.TabIndex = 6;
            this.picKidsX.TabStop = false;
            this.picKidsX.Click += new System.EventHandler(this.picKidsX_Click);
            // 
            // btnToday
            // 
            this.btnToday.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToday.Image = global::DojoSidekick.Properties.Resources.calendar;
            this.btnToday.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnToday.Location = new System.Drawing.Point(612, 9);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(99, 68);
            this.btnToday.TabIndex = 4;
            this.btnToday.Text = "Today";
            this.btnToday.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnToday.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnToday.UseVisualStyleBackColor = true;
            this.btnToday.Click += new System.EventHandler(this.btnToday_Click);
            // 
            // txtStudentUID
            // 
            this.txtStudentUID.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "StudentUID", true));
            this.txtStudentUID.Location = new System.Drawing.Point(908, 679);
            this.txtStudentUID.Name = "txtStudentUID";
            this.txtStudentUID.Size = new System.Drawing.Size(85, 20);
            this.txtStudentUID.TabIndex = 146;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Arial Black", 72F);
            this.lblTime.Location = new System.Drawing.Point(851, -18);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(345, 136);
            this.lblTime.TabIndex = 147;
            this.lblTime.Text = "07:50";
            // 
            // txtNextPmtDateMain
            // 
            this.txtNextPmtDateMain.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtNextPmtDateMain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNextPmtDateMain.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNextPmtDateMain.Location = new System.Drawing.Point(717, 603);
            this.txtNextPmtDateMain.Name = "txtNextPmtDateMain";
            this.txtNextPmtDateMain.Size = new System.Drawing.Size(37, 30);
            this.txtNextPmtDateMain.TabIndex = 143;
            this.txtNextPmtDateMain.Visible = false;
            // 
            // btnAttendance
            // 
            this.btnAttendance.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnAttendance.Image = global::DojoSidekick.Properties.Resources.Attendance;
            this.btnAttendance.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAttendance.Location = new System.Drawing.Point(941, 603);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(123, 76);
            this.btnAttendance.TabIndex = 140;
            this.btnAttendance.Text = "Attendance";
            this.btnAttendance.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAttendance.UseVisualStyleBackColor = true;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            // 
            // lblKidsPct
            // 
            this.lblKidsPct.AutoSize = true;
            this.lblKidsPct.BackColor = System.Drawing.Color.Transparent;
            this.lblKidsPct.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKidsPct.Location = new System.Drawing.Point(790, 241);
            this.lblKidsPct.Name = "lblKidsPct";
            this.lblKidsPct.Size = new System.Drawing.Size(100, 45);
            this.lblKidsPct.TabIndex = 212;
            this.lblKidsPct.Text = "25 %";
            // 
            // lblAdultPct
            // 
            this.lblAdultPct.AutoSize = true;
            this.lblAdultPct.BackColor = System.Drawing.Color.Transparent;
            this.lblAdultPct.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdultPct.Location = new System.Drawing.Point(1153, 237);
            this.lblAdultPct.Name = "lblAdultPct";
            this.lblAdultPct.Size = new System.Drawing.Size(100, 45);
            this.lblAdultPct.TabIndex = 213;
            this.lblAdultPct.Text = "25 %";
            // 
            // btnStudentUP
            // 
            this.btnStudentUP.Image = global::DojoSidekick.Properties.Resources.arrow_up_green;
            this.btnStudentUP.Location = new System.Drawing.Point(629, 83);
            this.btnStudentUP.Name = "btnStudentUP";
            this.btnStudentUP.Size = new System.Drawing.Size(32, 26);
            this.btnStudentUP.TabIndex = 217;
            this.btnStudentUP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnStudentUP.UseVisualStyleBackColor = true;
            this.btnStudentUP.Visible = false;
            this.btnStudentUP.Click += new System.EventHandler(this.btnStudentUP_Click);
            // 
            // btnStudentDown
            // 
            this.btnStudentDown.Image = global::DojoSidekick.Properties.Resources.arrow_down_green;
            this.btnStudentDown.Location = new System.Drawing.Point(667, 83);
            this.btnStudentDown.Name = "btnStudentDown";
            this.btnStudentDown.Size = new System.Drawing.Size(30, 26);
            this.btnStudentDown.TabIndex = 216;
            this.btnStudentDown.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnStudentDown.UseVisualStyleBackColor = true;
            this.btnStudentDown.Visible = false;
            this.btnStudentDown.Click += new System.EventHandler(this.btnStudentDown_Click);
            // 
            // tblRankTableAdapter
            // 
            this.tblRankTableAdapter.ClearBeforeFill = true;
            // 
            // tblstudentsTableAdapter
            // 
            this.tblstudentsTableAdapter.ClearBeforeFill = true;
            // 
            // btnNewVisitor
            // 
            this.btnNewVisitor.Image = global::DojoSidekick.Properties.Resources.Add_32;
            this.btnNewVisitor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnNewVisitor.Location = new System.Drawing.Point(2, 408);
            this.btnNewVisitor.Name = "btnNewVisitor";
            this.btnNewVisitor.Size = new System.Drawing.Size(47, 40);
            this.btnNewVisitor.TabIndex = 220;
            this.btnNewVisitor.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnNewVisitor.UseVisualStyleBackColor = true;
            this.btnNewVisitor.Click += new System.EventHandler(this.btnNewVisitor_Click);
            // 
            // tblStudentsWithMemberTypesTableAdapter
            // 
            this.tblStudentsWithMemberTypesTableAdapter.ClearBeforeFill = true;
            // 
            // ckbxAutoClearInactiveStudents
            // 
            this.ckbxAutoClearInactiveStudents.AutoSize = true;
            this.ckbxAutoClearInactiveStudents.Checked = true;
            this.ckbxAutoClearInactiveStudents.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckbxAutoClearInactiveStudents.Location = new System.Drawing.Point(1074, 567);
            this.ckbxAutoClearInactiveStudents.Name = "ckbxAutoClearInactiveStudents";
            this.ckbxAutoClearInactiveStudents.Size = new System.Drawing.Size(160, 17);
            this.ckbxAutoClearInactiveStudents.TabIndex = 221;
            this.ckbxAutoClearInactiveStudents.Text = "Auto clear Inactive Students";
            this.ckbxAutoClearInactiveStudents.UseVisualStyleBackColor = true;
            // 
            // lblCurrentWeekday
            // 
            this.lblCurrentWeekday.AutoSize = true;
            this.lblCurrentWeekday.Location = new System.Drawing.Point(676, 77);
            this.lblCurrentWeekday.Name = "lblCurrentWeekday";
            this.lblCurrentWeekday.Size = new System.Drawing.Size(35, 13);
            this.lblCurrentWeekday.TabIndex = 223;
            this.lblCurrentWeekday.Text = "label5";
            // 
            // pnlPrepay
            // 
            this.pnlPrepay.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.pnlPrepay.Controls.Add(label5);
            this.pnlPrepay.Controls.Add(this.btnPrePayOK);
            this.pnlPrepay.Controls.Add(this.dgPrepay);
            this.pnlPrepay.Controls.Add(this.lblTimerCheck);
            this.pnlPrepay.Controls.Add(this.lblStatus);
            this.pnlPrepay.Location = new System.Drawing.Point(226, 110);
            this.pnlPrepay.Name = "pnlPrepay";
            this.pnlPrepay.Size = new System.Drawing.Size(838, 582);
            this.pnlPrepay.TabIndex = 226;
            this.pnlPrepay.Visible = false;
            this.pnlPrepay.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnPrePayOK
            // 
            this.btnPrePayOK.Image = global::DojoSidekick.Properties.Resources.Check_h;
            this.btnPrePayOK.Location = new System.Drawing.Point(396, 491);
            this.btnPrePayOK.Name = "btnPrePayOK";
            this.btnPrePayOK.Size = new System.Drawing.Size(93, 71);
            this.btnPrePayOK.TabIndex = 229;
            this.btnPrePayOK.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrePayOK.UseVisualStyleBackColor = true;
            this.btnPrePayOK.Click += new System.EventHandler(this.btnPrePayOK_Click_1);
            // 
            // dgPrepay
            // 
            this.dgPrepay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgPrepay.Location = new System.Drawing.Point(108, 57);
            this.dgPrepay.Name = "dgPrepay";
            this.dgPrepay.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgPrepay.RowTemplate.Height = 30;
            this.dgPrepay.Size = new System.Drawing.Size(647, 399);
            this.dgPrepay.TabIndex = 228;
            // 
            // pnlTimer
            // 
            this.pnlTimer.BackColor = System.Drawing.Color.Moccasin;
            this.pnlTimer.Controls.Add(this.cbxTest);
            this.pnlTimer.Controls.Add(this.txtRoundCounter);
            this.pnlTimer.Controls.Add(this.lblStatusIndicator);
            this.pnlTimer.Controls.Add(this.lblRoundMode);
            this.pnlTimer.Controls.Add(this.btnSpotify);
            this.pnlTimer.Controls.Add(this.btnClose);
            this.pnlTimer.Controls.Add(this.btn2Bells);
            this.pnlTimer.Controls.Add(this.btnPlayChime);
            this.pnlTimer.Controls.Add(this.lblCountdown);
            this.pnlTimer.Controls.Add(this.label11);
            this.pnlTimer.Controls.Add(this.btnReset);
            this.pnlTimer.Controls.Add(this.btnResume);
            this.pnlTimer.Controls.Add(this.btnPause);
            this.pnlTimer.Controls.Add(this.btnGo);
            this.pnlTimer.Controls.Add(this.ddlRoundCounter);
            this.pnlTimer.Controls.Add(this.label10);
            this.pnlTimer.Controls.Add(this.label9);
            this.pnlTimer.Controls.Add(this.lblTime1);
            this.pnlTimer.Controls.Add(this.lstRest);
            this.pnlTimer.Controls.Add(this.lstTime);
            this.pnlTimer.Location = new System.Drawing.Point(0, 120);
            this.pnlTimer.Margin = new System.Windows.Forms.Padding(2);
            this.pnlTimer.Name = "pnlTimer";
            this.pnlTimer.Size = new System.Drawing.Size(1314, 597);
            this.pnlTimer.TabIndex = 232;
            this.pnlTimer.Visible = false;
            // 
            // cbxTest
            // 
            this.cbxTest.AutoSize = true;
            this.cbxTest.Location = new System.Drawing.Point(1820, 1025);
            this.cbxTest.Name = "cbxTest";
            this.cbxTest.Size = new System.Drawing.Size(77, 17);
            this.cbxTest.TabIndex = 24;
            this.cbxTest.Text = "Test Mode";
            this.cbxTest.UseVisualStyleBackColor = true;
            // 
            // txtRoundCounter
            // 
            this.txtRoundCounter.BackColor = System.Drawing.Color.Blue;
            this.txtRoundCounter.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRoundCounter.Font = new System.Drawing.Font("Arial Black", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoundCounter.ForeColor = System.Drawing.Color.White;
            this.txtRoundCounter.Location = new System.Drawing.Point(329, 483);
            this.txtRoundCounter.Name = "txtRoundCounter";
            this.txtRoundCounter.Size = new System.Drawing.Size(455, 57);
            this.txtRoundCounter.TabIndex = 23;
            this.txtRoundCounter.Text = "Round 1 of 10";
            this.txtRoundCounter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblStatusIndicator
            // 
            this.lblStatusIndicator.AutoSize = true;
            this.lblStatusIndicator.BackColor = System.Drawing.Color.Blue;
            this.lblStatusIndicator.Font = new System.Drawing.Font("Arial Black", 40F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatusIndicator.ForeColor = System.Drawing.Color.White;
            this.lblStatusIndicator.Location = new System.Drawing.Point(11, 166);
            this.lblStatusIndicator.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatusIndicator.Name = "lblStatusIndicator";
            this.lblStatusIndicator.Size = new System.Drawing.Size(214, 76);
            this.lblStatusIndicator.TabIndex = 4;
            this.lblStatusIndicator.Text = "Ready";
            this.lblStatusIndicator.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblRoundMode
            // 
            this.lblRoundMode.AutoSize = true;
            this.lblRoundMode.Location = new System.Drawing.Point(3, 123);
            this.lblRoundMode.Name = "lblRoundMode";
            this.lblRoundMode.Size = new System.Drawing.Size(41, 13);
            this.lblRoundMode.TabIndex = 22;
            this.lblRoundMode.Text = "label12";
            // 
            // btnSpotify
            // 
            this.btnSpotify.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSpotify.Location = new System.Drawing.Point(26, 772);
            this.btnSpotify.Name = "btnSpotify";
            this.btnSpotify.Size = new System.Drawing.Size(130, 66);
            this.btnSpotify.TabIndex = 21;
            this.btnSpotify.Text = "Audio Player";
            this.btnSpotify.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnClose.Location = new System.Drawing.Point(1219, 8);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 72);
            this.btnClose.TabIndex = 20;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btn2Bells
            // 
            this.btn2Bells.Location = new System.Drawing.Point(1731, 790);
            this.btn2Bells.Margin = new System.Windows.Forms.Padding(2);
            this.btn2Bells.Name = "btn2Bells";
            this.btn2Bells.Size = new System.Drawing.Size(75, 50);
            this.btn2Bells.TabIndex = 8;
            this.btn2Bells.Text = "Play 2 Bells";
            this.btn2Bells.UseVisualStyleBackColor = true;
            // 
            // btnPlayChime
            // 
            this.btnPlayChime.Location = new System.Drawing.Point(1647, 790);
            this.btnPlayChime.Name = "btnPlayChime";
            this.btnPlayChime.Size = new System.Drawing.Size(75, 50);
            this.btnPlayChime.TabIndex = 7;
            this.btnPlayChime.Text = "Play 3 Bells";
            this.btnPlayChime.UseVisualStyleBackColor = true;
            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.BackColor = System.Drawing.Color.Blue;
            this.lblCountdown.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblCountdown.Font = new System.Drawing.Font("Arial Black", 200F, System.Drawing.FontStyle.Bold);
            this.lblCountdown.ForeColor = System.Drawing.Color.White;
            this.lblCountdown.Location = new System.Drawing.Point(10, 163);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(783, 379);
            this.lblCountdown.TabIndex = 5;
            this.lblCountdown.Text = "1:30";
            this.lblCountdown.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial Black", 50F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(2, 7);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(504, 95);
            this.label11.TabIndex = 4;
            this.label11.Text = "Round Timer";
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Blue;
            this.btnReset.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(1120, 461);
            this.btnReset.Margin = new System.Windows.Forms.Padding(2);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(150, 100);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            // 
            // btnResume
            // 
            this.btnResume.BackColor = System.Drawing.Color.Brown;
            this.btnResume.Font = new System.Drawing.Font("Arial", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResume.ForeColor = System.Drawing.Color.White;
            this.btnResume.Location = new System.Drawing.Point(1118, 305);
            this.btnResume.Margin = new System.Windows.Forms.Padding(2);
            this.btnResume.Name = "btnResume";
            this.btnResume.Size = new System.Drawing.Size(150, 100);
            this.btnResume.TabIndex = 3;
            this.btnResume.Text = "Resume";
            this.btnResume.UseVisualStyleBackColor = false;
            this.btnResume.Visible = false;
            // 
            // btnPause
            // 
            this.btnPause.BackColor = System.Drawing.Color.Crimson;
            this.btnPause.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPause.ForeColor = System.Drawing.Color.White;
            this.btnPause.Location = new System.Drawing.Point(1118, 305);
            this.btnPause.Margin = new System.Windows.Forms.Padding(2);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(150, 100);
            this.btnPause.TabIndex = 3;
            this.btnPause.Text = "Pause";
            this.btnPause.UseVisualStyleBackColor = false;
            // 
            // btnGo
            // 
            this.btnGo.BackColor = System.Drawing.Color.LawnGreen;
            this.btnGo.Font = new System.Drawing.Font("Arial", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGo.Location = new System.Drawing.Point(1118, 157);
            this.btnGo.Margin = new System.Windows.Forms.Padding(2);
            this.btnGo.Name = "btnGo";
            this.btnGo.Size = new System.Drawing.Size(150, 100);
            this.btnGo.TabIndex = 3;
            this.btnGo.Text = "GO";
            this.btnGo.UseVisualStyleBackColor = false;
            // 
            // ddlRoundCounter
            // 
            this.ddlRoundCounter.Font = new System.Drawing.Font("Arial Narrow", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlRoundCounter.FormattingEnabled = true;
            this.ddlRoundCounter.Items.AddRange(new object[] {
            "Continuous",
            "1",
            "2",
            "3",
            "4",
            "5",
            "10",
            "15",
            "20",
            "25"});
            this.ddlRoundCounter.Location = new System.Drawing.Point(557, 94);
            this.ddlRoundCounter.Margin = new System.Windows.Forms.Padding(2);
            this.ddlRoundCounter.Name = "ddlRoundCounter";
            this.ddlRoundCounter.Size = new System.Drawing.Size(227, 54);
            this.ddlRoundCounter.TabIndex = 2;
            this.ddlRoundCounter.Text = "Continuous";
            this.ddlRoundCounter.SelectedIndexChanged += new System.EventHandler(this.ddlRoundCounter_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(589, 49);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(165, 46);
            this.label10.TabIndex = 1;
            this.label10.Text = "Rounds";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(973, 49);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(106, 46);
            this.label9.TabIndex = 1;
            this.label9.Text = "Rest";
            // 
            // lblTime1
            // 
            this.lblTime1.AutoSize = true;
            this.lblTime1.Font = new System.Drawing.Font("Arial", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime1.Location = new System.Drawing.Point(806, 49);
            this.lblTime1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTime1.Name = "lblTime1";
            this.lblTime1.Size = new System.Drawing.Size(112, 46);
            this.lblTime1.TabIndex = 1;
            this.lblTime1.Text = "Time";
            // 
            // lstRest
            // 
            this.lstRest.Font = new System.Drawing.Font("Arial", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstRest.FormattingEnabled = true;
            this.lstRest.ItemHeight = 56;
            this.lstRest.Items.AddRange(new object[] {
            "30s",
            "1:00",
            "1:30",
            "2:00",
            "2:30",
            "3:00",
            "3:30",
            "4:00",
            "4:30",
            "5:00"});
            this.lstRest.Location = new System.Drawing.Point(974, 97);
            this.lstRest.Margin = new System.Windows.Forms.Padding(2);
            this.lstRest.Name = "lstRest";
            this.lstRest.Size = new System.Drawing.Size(105, 564);
            this.lstRest.TabIndex = 0;
            // 
            // lstTime
            // 
            this.lstTime.Font = new System.Drawing.Font("Arial", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstTime.FormattingEnabled = true;
            this.lstTime.ItemHeight = 56;
            this.lstTime.Items.AddRange(new object[] {
            "30s",
            "1:00",
            "1:30",
            "2:00",
            "2:30",
            "3:00",
            "3:30",
            "4:00",
            "4:30",
            "5:00"});
            this.lstTime.Location = new System.Drawing.Point(811, 97);
            this.lstTime.Margin = new System.Windows.Forms.Padding(2);
            this.lstTime.Name = "lstTime";
            this.lstTime.Size = new System.Drawing.Size(107, 564);
            this.lstTime.TabIndex = 0;
            // 
            // cbxOpenSpotify
            // 
            this.cbxOpenSpotify.AutoSize = true;
            this.cbxOpenSpotify.Checked = true;
            this.cbxOpenSpotify.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbxOpenSpotify.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxOpenSpotify.Location = new System.Drawing.Point(730, 90);
            this.cbxOpenSpotify.Name = "cbxOpenSpotify";
            this.cbxOpenSpotify.Size = new System.Drawing.Size(120, 24);
            this.cbxOpenSpotify.TabIndex = 236;
            this.cbxOpenSpotify.Text = "Open Spotify";
            this.cbxOpenSpotify.UseVisualStyleBackColor = true;
            // 
            // btnTimer
            // 
            this.btnTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimer.Location = new System.Drawing.Point(717, 54);
            this.btnTimer.Name = "btnTimer";
            this.btnTimer.Size = new System.Drawing.Size(110, 44);
            this.btnTimer.TabIndex = 235;
            this.btnTimer.Text = "Timer";
            this.btnTimer.UseVisualStyleBackColor = true;
            this.btnTimer.Click += new System.EventHandler(this.btnTimer_Click);
            // 
            // btnSlideshow
            // 
            this.btnSlideshow.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSlideshow.Location = new System.Drawing.Point(717, 1);
            this.btnSlideshow.Name = "btnSlideshow";
            this.btnSlideshow.Size = new System.Drawing.Size(110, 53);
            this.btnSlideshow.TabIndex = 234;
            this.btnSlideshow.Text = "Slideshow";
            this.btnSlideshow.UseVisualStyleBackColor = true;
            this.btnSlideshow.Click += new System.EventHandler(this.btnSlideshow_Click_1);
            // 
            // frmSignIn2_small
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1346, 711);
            this.Controls.Add(this.pnlTimer);
            this.Controls.Add(this.cbxOpenSpotify);
            this.Controls.Add(this.btnTimer);
            this.Controls.Add(this.btnSlideshow);
            this.Controls.Add(this.dgClassesToday);
            this.Controls.Add(this.pnlPrepay);
            this.Controls.Add(this.lblCurrentWeekday);
            this.Controls.Add(this.ckbxAutoClearInactiveStudents);
            this.Controls.Add(this.btnNewVisitor);
            this.Controls.Add(this.btnStudentUP);
            this.Controls.Add(this.btnStudentDown);
            this.Controls.Add(this.lblAdultPct);
            this.Controls.Add(this.lblKidsPct);
            this.Controls.Add(this.txtNextPmtDateMain);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.cbxAutoUpdate);
            this.Controls.Add(this.btnVisitor);
            this.Controls.Add(this.btnAttendance);
            this.Controls.Add(this.btnEditStudent);
            this.Controls.Add(this.btnClearClass);
            this.Controls.Add(this.kidsClassCountTextBox);
            this.Controls.Add(this.studentIDTextBox);
            this.Controls.Add(this.adultsClassCountTextBox);
            this.Controls.Add(this.pnlStudent);
            this.Controls.Add(this.txtAdultHrs);
            this.Controls.Add(this.txtKidsHrs);
            this.Controls.Add(this.txtStudentName);
            this.Controls.Add(this.dgStudents);
            this.Controls.Add(this.dgInstructors);
            this.Controls.Add(this.lblClass);
            this.Controls.Add(this.dtpCurrentDate);
            this.Controls.Add(this.picAdultCheck);
            this.Controls.Add(this.picAdultX);
            this.Controls.Add(this.picKidsCheck);
            this.Controls.Add(this.picKidsX);
            this.Controls.Add(this.btnToday);
            this.Controls.Add(this.dgVisitors);
            this.Controls.Add(kidsClassCountLabel);
            this.Controls.Add(adultsClassCountLabel);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.txtStudentUID);
            this.Name = "frmSignIn2_small";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sign-in Form";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmSignin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgInstructors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgStudents)).EndInit();
            this.pnlStudent.ResumeLayout(false);
            this.pnlStudent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgClassesToday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsWithMemberTypesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgVisitors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAdultCheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAdultX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKidsCheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKidsX)).EndInit();
            this.pnlPrepay.ResumeLayout(false);
            this.pnlPrepay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPrepay)).EndInit();
            this.pnlTimer.ResumeLayout(false);
            this.pnlTimer.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.DateTimePicker dtpCurrentDate;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.PictureBox picKidsX;
        private System.Windows.Forms.PictureBox picKidsCheck;
        private System.Windows.Forms.TextBox studentIDTextBox;
        private System.Windows.Forms.PictureBox picAdultX;
        private System.Windows.Forms.PictureBox picAdultCheck;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.DataGridView dgInstructors;
        private System.Windows.Forms.DataGridView dgStudents;
        private System.Windows.Forms.TextBox txtStudentName;
        private System.Windows.Forms.TextBox txtAdultHrs;
        private System.Windows.Forms.TextBox txtKidsHrs;
        //private dbLebanonDojoDataSetTableAdapters.tblStudentsTableAdapter tblStudentsTableAdapter;
        private DojoSidekickDataTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox currentRankTextBox;
        private System.Windows.Forms.TextBox currentRank_TextTextBox;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Panel pnlStudent;
        //private dbLebanonDojoDataSetTableAdapters.AdultsClassCountTableAdapter adultsClassCountTableAdapter;
        private System.Windows.Forms.TextBox adultsClassCountTextBox;
        private System.Windows.Forms.TextBox kidsClassCountTextBox;
        private System.Windows.Forms.Button btnClearClass;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.Button btnEditStudent;
        //private dbLebanonDojoDataSetTableAdapters.tblRankTableAdapter tblRankTableAdapter;
        //private System.Windows.Forms.DataGridView tblRankDataGridView;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        //private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.Button btnVisitor;
        private System.Windows.Forms.DataGridView dgVisitors;
        private System.Windows.Forms.Timer tmrDateCheck;
        private System.Windows.Forms.Label lblTimerCheck;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.CheckBox cbxAutoUpdate;
        private System.Windows.Forms.TextBox txtStudentUID;
        private System.Windows.Forms.TextBox txtParents;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.TextBox txtNextPmtPanel;
        private System.Windows.Forms.TextBox txtPaymentType;
        private System.Windows.Forms.TextBox txtNextPmtDateMain;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Label lblKidsPct;
        private System.Windows.Forms.Label lblAdultPct;
        private System.Windows.Forms.Button btnStudentUP;
        private System.Windows.Forms.Button btnStudentDown;
        private DojoSidekickData DojoSidekickData;
        private System.Windows.Forms.BindingSource tblStudentsBindingSource;
        //private DojoSidekickDataTableAdapters.TableAdapterManager tableAdapterManager;
        private DojoSidekickDataTableAdapters.tblRankTableAdapter tblRankTableAdapter;
        private DojoSidekickDataTableAdapters.tblstudentsTableAdapter tblstudentsTableAdapter;
        private System.Windows.Forms.Button btnNewVisitor;
        private System.Windows.Forms.BindingSource tblStudentsWithMemberTypesBindingSource;
        private DojoSidekickDataTableAdapters.tblStudentsWithMemberTypesTableAdapter tblStudentsWithMemberTypesTableAdapter;
        private System.Windows.Forms.TextBox kidsAttendanceLast6moTextBox;
        private System.Windows.Forms.TextBox adultAttendanceLast6moTextBox;
        private System.Windows.Forms.TextBox kidsAttendanceSincePromotionTextBox;
        private System.Windows.Forms.TextBox adultAttendanceSincePromotionTextBox;
        private System.Windows.Forms.CheckBox ckbxAutoClearInactiveStudents;
        private System.Windows.Forms.DataGridView dgClassesToday;
        private System.Windows.Forms.Label lblCurrentWeekday;
        private System.Windows.Forms.Panel pnlPrepay;
        private System.Windows.Forms.DataGridView dgPrepay;
        private System.Windows.Forms.Button btnPrePayOK;
        private System.Windows.Forms.DataGridViewTextBoxColumn InstructorStudentIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn InstructorFullnameColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn InstructorKidsColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn InstructorAdultColumn;
        private System.Windows.Forms.DataGridViewImageColumn instructorKidsIcon;
        private System.Windows.Forms.DataGridViewImageColumn instructorAdultIcon;
        private System.Windows.Forms.DataGridViewTextBoxColumn MemberType;
        private System.Windows.Forms.DataGridViewTextBoxColumn StudentStudentIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StudentFullNameColumn;
        private System.Windows.Forms.DataGridViewImageColumn studentKidsIcon;
        private System.Windows.Forms.DataGridViewImageColumn studentAdultIcon;
        private System.Windows.Forms.DataGridViewCheckBoxColumn StudentKidsColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn StudentAdultColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VisitorStudentIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VisitorFullNameColumn;
        private System.Windows.Forms.DataGridViewImageColumn visitorKidsIcon;
        private System.Windows.Forms.DataGridViewImageColumn visitorAdultIcon;
        private System.Windows.Forms.DataGridViewCheckBoxColumn VisitorKidsColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn VisitorAdultColumn;
        private System.Windows.Forms.Panel pnlTimer;
        private System.Windows.Forms.CheckBox cbxTest;
        private System.Windows.Forms.TextBox txtRoundCounter;
        private System.Windows.Forms.Label lblStatusIndicator;
        private System.Windows.Forms.Label lblRoundMode;
        private System.Windows.Forms.Button btnSpotify;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btn2Bells;
        private System.Windows.Forms.Button btnPlayChime;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnResume;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnGo;
        private System.Windows.Forms.ComboBox ddlRoundCounter;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblTime1;
        private System.Windows.Forms.ListBox lstRest;
        private System.Windows.Forms.ListBox lstTime;
        private System.Windows.Forms.CheckBox cbxOpenSpotify;
        private System.Windows.Forms.Button btnTimer;
        private System.Windows.Forms.Button btnSlideshow;
    }
}