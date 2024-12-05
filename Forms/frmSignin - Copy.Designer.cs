namespace DojoSidekick
{
    partial class frmSignIn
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
            System.Windows.Forms.Label lblNextPmtPanel;
            System.Windows.Forms.Label label5;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtpCurrentDate = new System.Windows.Forms.DateTimePicker();
            this.studentIDTextBox = new System.Windows.Forms.TextBox();
            this.tblStudentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dojoSideKickData = new DojoSidekick.DojoSideKickData();
            this.lblClass = new System.Windows.Forms.Label();
            this.dgInstructors = new System.Windows.Forms.DataGridView();
            this.InstructorStudentIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InstructorFullnameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InstructorKidsColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.InstructorAdultColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dgStudents = new System.Windows.Forms.DataGridView();
            this.StudentStudentIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StudentFullNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StudentKidsColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.StudentAdultColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.txtStudentName = new System.Windows.Forms.TextBox();
            this.lblAdultHrs = new System.Windows.Forms.Label();
            this.txtAdultHrs = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtKidsHrs = new System.Windows.Forms.TextBox();
            this.currentRankTextBox = new System.Windows.Forms.TextBox();
            this.currentRank_TextTextBox = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.pnlStudent = new System.Windows.Forms.Panel();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.txtPaymentType = new System.Windows.Forms.TextBox();
            this.txtNextPmtPanel = new System.Windows.Forms.TextBox();
            this.txtParents = new System.Windows.Forms.TextBox();
            this.txtPmtTypeDesc = new System.Windows.Forms.TextBox();
            this.adultsClassCountTextBox = new System.Windows.Forms.TextBox();
            this.kidsClassCountTextBox = new System.Windows.Forms.TextBox();
            this.dgVisitors = new System.Windows.Forms.DataGridView();
            this.VisitorStudentIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VisitorFullNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VisitorKidsColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.VisitorAdultColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tmrDateCheck = new System.Windows.Forms.Timer(this.components);
            this.lblTimerCheck = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbxAutoUpdate = new System.Windows.Forms.CheckBox();
            this.btnRefreshClassDate = new System.Windows.Forms.Button();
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
            this.appStylistRuntime1 = new Infragistics.Win.AppStyling.Runtime.AppStylistRuntime(this.components);
            this.lblKidsPct = new System.Windows.Forms.Label();
            this.lblAdultPct = new System.Windows.Forms.Label();
            this.btnInstructorScrollDown = new System.Windows.Forms.Button();
            this.btnInstructorUp = new System.Windows.Forms.Button();
            this.btnStudentUP = new System.Windows.Forms.Button();
            this.btnStudentDown = new System.Windows.Forms.Button();
            this.btnVisitorUP = new System.Windows.Forms.Button();
            this.btnVisitorDN = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.studentIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.familyLinkDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.familyHeadDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currentRankDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currentRankTextDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastPromotionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.address1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.address2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.zipDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.genderDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.birthdateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.homePhoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.workphoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cellphoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previousDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previousStyleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.previousYearsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emergency1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emergency1PhoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emergency2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emergency2PhoneDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateStartDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.releaseFormDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.beltSizeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.monthlyDuesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.commentsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kyu8DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kyu7DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kyu6DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kyu5DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kyu4DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kyu3DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kyu2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kyu1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dan1DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dan2DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dan3DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dan4DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dan5DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dan6DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dan7DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dan8DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dan9DataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.parentsDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.photoIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kidsClassPresentDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.adultClassPresentDataGridViewCheckBoxColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dojoAffiliateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentUIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastUpdatedDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nextPaymentDueDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rankIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tableAdapterManager = new DojoSidekick.DojoSideKickDataTableAdapters.TableAdapterManager();
            this.tblRankTableAdapter = new DojoSidekick.DojoSideKickDataTableAdapters.tblRankTableAdapter();
            this.tblstudentsTableAdapter = new DojoSidekick.DojoSideKickDataTableAdapters.tblstudentsTableAdapter();
            lastPromotionLabel1 = new System.Windows.Forms.Label();
            adultsClassCountLabel = new System.Windows.Forms.Label();
            kidsClassCountLabel = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            lblNextPmtPanel = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSideKickData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgInstructors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgStudents)).BeginInit();
            this.pnlStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgVisitors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAdultCheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAdultX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKidsCheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKidsX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lastPromotionLabel1
            // 
            lastPromotionLabel1.AutoSize = true;
            lastPromotionLabel1.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lastPromotionLabel1.Location = new System.Drawing.Point(0, 113);
            lastPromotionLabel1.Name = "lastPromotionLabel1";
            lastPromotionLabel1.Size = new System.Drawing.Size(165, 29);
            lastPromotionLabel1.TabIndex = 133;
            lastPromotionLabel1.Text = "Last Promotion:";
            // 
            // adultsClassCountLabel
            // 
            adultsClassCountLabel.AutoSize = true;
            adultsClassCountLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F);
            adultsClassCountLabel.Location = new System.Drawing.Point(528, 64);
            adultsClassCountLabel.Name = "adultsClassCountLabel";
            adultsClassCountLabel.Size = new System.Drawing.Size(257, 29);
            adultsClassCountLabel.TabIndex = 136;
            adultsClassCountLabel.Text = "Adults Class Checked In:";
            // 
            // kidsClassCountLabel
            // 
            kidsClassCountLabel.AutoSize = true;
            kidsClassCountLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F);
            kidsClassCountLabel.Location = new System.Drawing.Point(552, 24);
            kidsClassCountLabel.Name = "kidsClassCountLabel";
            kidsClassCountLabel.Size = new System.Drawing.Size(233, 29);
            kidsClassCountLabel.TabIndex = 137;
            kidsClassCountLabel.Text = "Kids Class Checked In:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label3.Location = new System.Drawing.Point(66, 4);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(99, 29);
            label3.TabIndex = 136;
            label3.Text = "Started:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label2.Location = new System.Drawing.Point(17, 39);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(148, 29);
            label2.TabIndex = 137;
            label2.Text = "Current Rank:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label4.Location = new System.Drawing.Point(72, 149);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(93, 29);
            label4.TabIndex = 138;
            label4.Text = "Parents:";
            // 
            // lblNextPmtPanel
            // 
            lblNextPmtPanel.AutoSize = true;
            lblNextPmtPanel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lblNextPmtPanel.Location = new System.Drawing.Point(-2, 179);
            lblNextPmtPanel.Name = "lblNextPmtPanel";
            lblNextPmtPanel.Size = new System.Drawing.Size(167, 29);
            lblNextPmtPanel.TabIndex = 140;
            lblNextPmtPanel.Text = "Payment Terms:";
            lblNextPmtPanel.Visible = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label5.Location = new System.Drawing.Point(30, 234);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(132, 29);
            label5.TabIndex = 221;
            label5.Text = "Student ID:";
            // 
            // dtpCurrentDate
            // 
            this.dtpCurrentDate.CalendarFont = new System.Drawing.Font("Arial Black", 35F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCurrentDate.CustomFormat = "MMM - dd - yyyy";
            this.dtpCurrentDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dtpCurrentDate.Font = new System.Drawing.Font("Arial Black", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCurrentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCurrentDate.Location = new System.Drawing.Point(2, 21);
            this.dtpCurrentDate.Margin = new System.Windows.Forms.Padding(0);
            this.dtpCurrentDate.Name = "dtpCurrentDate";
            this.dtpCurrentDate.Size = new System.Drawing.Size(407, 68);
            this.dtpCurrentDate.TabIndex = 3;
            this.dtpCurrentDate.ValueChanged += new System.EventHandler(this.dtpCurrentDate_ValueChanged);
            // 
            // studentIDTextBox
            // 
            this.studentIDTextBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.studentIDTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.studentIDTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "StudentID", true));
            this.studentIDTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentIDTextBox.Location = new System.Drawing.Point(183, 220);
            this.studentIDTextBox.Name = "studentIDTextBox";
            this.studentIDTextBox.Size = new System.Drawing.Size(211, 55);
            this.studentIDTextBox.TabIndex = 8;
            // 
            // tblStudentsBindingSource
            // 
            this.tblStudentsBindingSource.DataMember = "tblstudents";
            this.tblStudentsBindingSource.DataSource = this.dojoSideKickData;
            // 
            // dojoSideKickData
            // 
            this.dojoSideKickData.DataSetName = "DojoSideKickData";
            this.dojoSideKickData.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClass.Location = new System.Drawing.Point(964, 162);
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
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Comic Sans MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgInstructors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dgInstructors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgInstructors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.InstructorStudentIDColumn,
            this.InstructorFullnameColumn,
            this.InstructorKidsColumn,
            this.InstructorAdultColumn});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgInstructors.DefaultCellStyle = dataGridViewCellStyle11;
            this.dgInstructors.EnableHeadersVisualStyles = false;
            this.dgInstructors.Location = new System.Drawing.Point(2, 110);
            this.dgInstructors.Name = "dgInstructors";
            this.dgInstructors.ReadOnly = true;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgInstructors.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgInstructors.RowHeadersVisible = false;
            this.dgInstructors.RowHeadersWidth = 10;
            this.dgInstructors.RowTemplate.Height = 25;
            this.dgInstructors.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgInstructors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgInstructors.Size = new System.Drawing.Size(327, 382);
            this.dgInstructors.TabIndex = 121;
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
            this.InstructorFullnameColumn.Width = 225;
            // 
            // InstructorKidsColumn
            // 
            this.InstructorKidsColumn.DataPropertyName = "KidsClassPresent";
            this.InstructorKidsColumn.HeaderText = "K";
            this.InstructorKidsColumn.Name = "InstructorKidsColumn";
            this.InstructorKidsColumn.ReadOnly = true;
            this.InstructorKidsColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.InstructorKidsColumn.Width = 50;
            // 
            // InstructorAdultColumn
            // 
            this.InstructorAdultColumn.DataPropertyName = "AdultClassPresent";
            this.InstructorAdultColumn.HeaderText = "A";
            this.InstructorAdultColumn.Name = "InstructorAdultColumn";
            this.InstructorAdultColumn.ReadOnly = true;
            this.InstructorAdultColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.InstructorAdultColumn.Width = 50;
            // 
            // dgStudents
            // 
            this.dgStudents.AllowUserToAddRows = false;
            this.dgStudents.AllowUserToDeleteRows = false;
            this.dgStudents.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Comic Sans MS", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgStudents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgStudents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgStudents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.StudentStudentIDColumn,
            this.StudentFullNameColumn,
            this.StudentKidsColumn,
            this.StudentAdultColumn});
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgStudents.DefaultCellStyle = dataGridViewCellStyle14;
            this.dgStudents.Location = new System.Drawing.Point(415, 110);
            this.dgStudents.Name = "dgStudents";
            this.dgStudents.ReadOnly = true;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgStudents.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.dgStudents.RowHeadersVisible = false;
            this.dgStudents.RowHeadersWidth = 10;
            this.dgStudents.RowTemplate.Height = 25;
            this.dgStudents.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgStudents.Size = new System.Drawing.Size(346, 584);
            this.dgStudents.TabIndex = 122;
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
            this.StudentFullNameColumn.HeaderText = "Students";
            this.StudentFullNameColumn.Name = "StudentFullNameColumn";
            this.StudentFullNameColumn.ReadOnly = true;
            this.StudentFullNameColumn.Width = 225;
            // 
            // StudentKidsColumn
            // 
            this.StudentKidsColumn.DataPropertyName = "KidsClassPresent";
            this.StudentKidsColumn.HeaderText = "K";
            this.StudentKidsColumn.Name = "StudentKidsColumn";
            this.StudentKidsColumn.ReadOnly = true;
            this.StudentKidsColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.StudentKidsColumn.Width = 50;
            // 
            // StudentAdultColumn
            // 
            this.StudentAdultColumn.DataPropertyName = "AdultClassPresent";
            this.StudentAdultColumn.HeaderText = "A";
            this.StudentAdultColumn.Name = "StudentAdultColumn";
            this.StudentAdultColumn.ReadOnly = true;
            this.StudentAdultColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.StudentAdultColumn.Width = 50;
            // 
            // txtStudentName
            // 
            this.txtStudentName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(153)))));
            this.txtStudentName.Font = new System.Drawing.Font("Comic Sans MS", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStudentName.ForeColor = System.Drawing.SystemColors.Window;
            this.txtStudentName.Location = new System.Drawing.Point(841, 110);
            this.txtStudentName.Name = "txtStudentName";
            this.txtStudentName.Size = new System.Drawing.Size(507, 59);
            this.txtStudentName.TabIndex = 123;
            this.txtStudentName.Text = "Jeff Lusk";
            this.txtStudentName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblAdultHrs
            // 
            this.lblAdultHrs.AutoSize = true;
            this.lblAdultHrs.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdultHrs.Location = new System.Drawing.Point(556, 722);
            this.lblAdultHrs.Name = "lblAdultHrs";
            this.lblAdultHrs.Size = new System.Drawing.Size(229, 23);
            this.lblAdultHrs.TabIndex = 127;
            this.lblAdultHrs.Text = "Adult Class InstructionHours:";
            this.lblAdultHrs.Visible = false;
            // 
            // txtAdultHrs
            // 
            this.txtAdultHrs.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAdultHrs.Location = new System.Drawing.Point(791, 718);
            this.txtAdultHrs.Name = "txtAdultHrs";
            this.txtAdultHrs.Size = new System.Drawing.Size(44, 30);
            this.txtAdultHrs.TabIndex = 126;
            this.txtAdultHrs.Text = "1.5";
            this.txtAdultHrs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAdultHrs.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(260, 728);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(219, 23);
            this.label1.TabIndex = 125;
            this.label1.Text = "Kids Class InstructionHours:";
            this.label1.Visible = false;
            // 
            // txtKidsHrs
            // 
            this.txtKidsHrs.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKidsHrs.Location = new System.Drawing.Point(485, 725);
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
            this.currentRankTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentRankTextBox.Location = new System.Drawing.Point(171, 39);
            this.currentRankTextBox.Name = "currentRankTextBox";
            this.currentRankTextBox.Size = new System.Drawing.Size(203, 30);
            this.currentRankTextBox.TabIndex = 131;
            // 
            // currentRank_TextTextBox
            // 
            this.currentRank_TextTextBox.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.currentRank_TextTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.currentRank_TextTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "CurrentRank_Text", true));
            this.currentRank_TextTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentRank_TextTextBox.Location = new System.Drawing.Point(171, 75);
            this.currentRank_TextTextBox.Name = "currentRank_TextTextBox";
            this.currentRank_TextTextBox.Size = new System.Drawing.Size(302, 30);
            this.currentRank_TextTextBox.TabIndex = 132;
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox2.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "DateStart", true));
            this.textBox2.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(171, 3);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(135, 30);
            this.textBox2.TabIndex = 135;
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox3.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "LastPromotion", true));
            this.textBox3.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox3.Location = new System.Drawing.Point(171, 113);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(135, 30);
            this.textBox3.TabIndex = 135;
            // 
            // pnlStudent
            // 
            this.pnlStudent.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.pnlStudent.Controls.Add(label5);
            this.pnlStudent.Controls.Add(this.listBox1);
            this.pnlStudent.Controls.Add(this.txtPaymentType);
            this.pnlStudent.Controls.Add(this.txtNextPmtPanel);
            this.pnlStudent.Controls.Add(lblNextPmtPanel);
            this.pnlStudent.Controls.Add(this.txtParents);
            this.pnlStudent.Controls.Add(label4);
            this.pnlStudent.Controls.Add(label2);
            this.pnlStudent.Controls.Add(label3);
            this.pnlStudent.Controls.Add(this.textBox2);
            this.pnlStudent.Controls.Add(this.currentRankTextBox);
            this.pnlStudent.Controls.Add(this.textBox3);
            this.pnlStudent.Controls.Add(this.currentRank_TextTextBox);
            this.pnlStudent.Controls.Add(lastPromotionLabel1);
            this.pnlStudent.Controls.Add(this.txtPmtTypeDesc);
            this.pnlStudent.Controls.Add(this.studentIDTextBox);
            this.pnlStudent.Location = new System.Drawing.Point(841, 293);
            this.pnlStudent.Name = "pnlStudent";
            this.pnlStudent.Size = new System.Drawing.Size(476, 321);
            this.pnlStudent.TabIndex = 136;
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.listBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listBox1.DisplayMember = "PaymentTypeID";
            this.listBox1.Font = new System.Drawing.Font("Comic Sans MS", 15.75F);
            this.listBox1.ItemHeight = 29;
            this.listBox1.Location = new System.Drawing.Point(410, 289);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(52, 29);
            this.listBox1.TabIndex = 209;
            this.listBox1.ValueMember = "PaymentTypeID";
            this.listBox1.Visible = false;
            this.listBox1.SelectedValueChanged += new System.EventHandler(this.listBox1_SelectedValueChanged);
            // 
            // txtPaymentType
            // 
            this.txtPaymentType.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtPaymentType.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPaymentType.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaymentType.Location = new System.Drawing.Point(450, 270);
            this.txtPaymentType.Name = "txtPaymentType";
            this.txtPaymentType.Size = new System.Drawing.Size(42, 30);
            this.txtPaymentType.TabIndex = 142;
            this.txtPaymentType.Visible = false;
            this.txtPaymentType.TextChanged += new System.EventHandler(this.txtPaymentType_TextChanged);
            // 
            // txtNextPmtPanel
            // 
            this.txtNextPmtPanel.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtNextPmtPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNextPmtPanel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNextPmtPanel.Location = new System.Drawing.Point(342, 281);
            this.txtNextPmtPanel.Name = "txtNextPmtPanel";
            this.txtNextPmtPanel.Size = new System.Drawing.Size(131, 30);
            this.txtNextPmtPanel.TabIndex = 141;
            this.txtNextPmtPanel.Visible = false;
            // 
            // txtParents
            // 
            this.txtParents.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtParents.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtParents.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Parents", true));
            this.txtParents.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtParents.Location = new System.Drawing.Point(171, 149);
            this.txtParents.Name = "txtParents";
            this.txtParents.Size = new System.Drawing.Size(305, 30);
            this.txtParents.TabIndex = 139;
            // 
            // txtPmtTypeDesc
            // 
            this.txtPmtTypeDesc.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Append;
            this.txtPmtTypeDesc.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtPmtTypeDesc.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtPmtTypeDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPmtTypeDesc.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "PaymentType", true));
            this.txtPmtTypeDesc.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPmtTypeDesc.Location = new System.Drawing.Point(171, 179);
            this.txtPmtTypeDesc.Name = "txtPmtTypeDesc";
            this.txtPmtTypeDesc.Size = new System.Drawing.Size(199, 30);
            this.txtPmtTypeDesc.TabIndex = 208;
            this.txtPmtTypeDesc.Visible = false;
            // 
            // adultsClassCountTextBox
            // 
            this.adultsClassCountTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.adultsClassCountTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F);
            this.adultsClassCountTextBox.Location = new System.Drawing.Point(785, 60);
            this.adultsClassCountTextBox.Name = "adultsClassCountTextBox";
            this.adultsClassCountTextBox.Size = new System.Drawing.Size(50, 37);
            this.adultsClassCountTextBox.TabIndex = 137;
            this.adultsClassCountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // kidsClassCountTextBox
            // 
            this.kidsClassCountTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.kidsClassCountTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F);
            this.kidsClassCountTextBox.Location = new System.Drawing.Point(785, 21);
            this.kidsClassCountTextBox.Name = "kidsClassCountTextBox";
            this.kidsClassCountTextBox.Size = new System.Drawing.Size(50, 37);
            this.kidsClassCountTextBox.TabIndex = 138;
            this.kidsClassCountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dgVisitors
            // 
            this.dgVisitors.AllowUserToAddRows = false;
            this.dgVisitors.AllowUserToDeleteRows = false;
            this.dgVisitors.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle16.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle16.Font = new System.Drawing.Font("Comic Sans MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle16.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            this.dgVisitors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgVisitors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.VisitorStudentIDColumn,
            this.VisitorFullNameColumn,
            this.VisitorKidsColumn,
            this.VisitorAdultColumn});
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgVisitors.DefaultCellStyle = dataGridViewCellStyle17;
            this.dgVisitors.Location = new System.Drawing.Point(2, 498);
            this.dgVisitors.Name = "dgVisitors";
            this.dgVisitors.ReadOnly = true;
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitors.RowHeadersDefaultCellStyle = dataGridViewCellStyle18;
            this.dgVisitors.RowHeadersVisible = false;
            this.dgVisitors.RowHeadersWidth = 10;
            this.dgVisitors.RowTemplate.Height = 25;
            this.dgVisitors.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgVisitors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgVisitors.Size = new System.Drawing.Size(327, 196);
            this.dgVisitors.TabIndex = 141;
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
            this.VisitorFullNameColumn.HeaderText = "Visitors";
            this.VisitorFullNameColumn.Name = "VisitorFullNameColumn";
            this.VisitorFullNameColumn.ReadOnly = true;
            this.VisitorFullNameColumn.Width = 225;
            // 
            // VisitorKidsColumn
            // 
            this.VisitorKidsColumn.DataPropertyName = "KidsClassPresent";
            this.VisitorKidsColumn.HeaderText = "K";
            this.VisitorKidsColumn.Name = "VisitorKidsColumn";
            this.VisitorKidsColumn.ReadOnly = true;
            this.VisitorKidsColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.VisitorKidsColumn.Width = 50;
            // 
            // VisitorAdultColumn
            // 
            this.VisitorAdultColumn.DataPropertyName = "AdultClassPresent";
            this.VisitorAdultColumn.HeaderText = "A";
            this.VisitorAdultColumn.Name = "VisitorAdultColumn";
            this.VisitorAdultColumn.ReadOnly = true;
            this.VisitorAdultColumn.Resizable = System.Windows.Forms.DataGridViewTriState.True;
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
            this.lblTimerCheck.Location = new System.Drawing.Point(427, 697);
            this.lblTimerCheck.Name = "lblTimerCheck";
            this.lblTimerCheck.Size = new System.Drawing.Size(35, 13);
            this.lblTimerCheck.TabIndex = 142;
            this.lblTimerCheck.Text = "label4";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(-2, 697);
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
            this.cbxAutoUpdate.Location = new System.Drawing.Point(2, 92);
            this.cbxAutoUpdate.Name = "cbxAutoUpdate";
            this.cbxAutoUpdate.Size = new System.Drawing.Size(255, 17);
            this.cbxAutoUpdate.TabIndex = 144;
            this.cbxAutoUpdate.Text = "Automatically Update Form When Date Changes";
            this.cbxAutoUpdate.UseVisualStyleBackColor = true;
            // 
            // btnRefreshClassDate
            // 
            this.btnRefreshClassDate.Location = new System.Drawing.Point(1081, 722);
            this.btnRefreshClassDate.Name = "btnRefreshClassDate";
            this.btnRefreshClassDate.Size = new System.Drawing.Size(75, 74);
            this.btnRefreshClassDate.TabIndex = 145;
            this.btnRefreshClassDate.Text = "Update Students for This Date";
            this.btnRefreshClassDate.UseVisualStyleBackColor = true;
            this.btnRefreshClassDate.Visible = false;
            this.btnRefreshClassDate.Click += new System.EventHandler(this.btnRefreshClassDate_Click);
            // 
            // btnVisitor
            // 
            this.btnVisitor.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVisitor.Image = global::DojoSidekick.Properties.Resources._4_4;
            this.btnVisitor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnVisitor.Location = new System.Drawing.Point(958, 720);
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
            this.btnEditStudent.Location = new System.Drawing.Point(1220, 618);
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
            this.btnClearClass.Location = new System.Drawing.Point(848, 618);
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
            this.btnExit.Location = new System.Drawing.Point(1251, 13);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(97, 76);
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
            this.picAdultCheck.Location = new System.Drawing.Point(1119, 205);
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
            this.picAdultX.Location = new System.Drawing.Point(1135, 232);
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
            this.picKidsCheck.Location = new System.Drawing.Point(960, 205);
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
            this.picKidsX.Location = new System.Drawing.Point(977, 232);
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
            this.btnToday.Location = new System.Drawing.Point(430, 21);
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
            this.txtStudentUID.Location = new System.Drawing.Point(848, 725);
            this.txtStudentUID.Name = "txtStudentUID";
            this.txtStudentUID.Size = new System.Drawing.Size(445, 20);
            this.txtStudentUID.TabIndex = 146;
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Arial Black", 85F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.Location = new System.Drawing.Point(868, -37);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(409, 160);
            this.lblTime.TabIndex = 147;
            this.lblTime.Text = "07:50";
            // 
            // txtNextPmtDateMain
            // 
            this.txtNextPmtDateMain.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtNextPmtDateMain.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNextPmtDateMain.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNextPmtDateMain.Location = new System.Drawing.Point(848, 697);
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
            this.btnAttendance.Location = new System.Drawing.Point(1024, 618);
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
            this.lblKidsPct.Location = new System.Drawing.Point(854, 221);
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
            this.lblAdultPct.Location = new System.Drawing.Point(1233, 221);
            this.lblAdultPct.Name = "lblAdultPct";
            this.lblAdultPct.Size = new System.Drawing.Size(100, 45);
            this.lblAdultPct.TabIndex = 213;
            this.lblAdultPct.Text = "25 %";
            // 
            // btnInstructorScrollDown
            // 
            this.btnInstructorScrollDown.Image = global::DojoSidekick.Properties.Resources.arrow_down_green;
            this.btnInstructorScrollDown.Location = new System.Drawing.Point(335, 305);
            this.btnInstructorScrollDown.Name = "btnInstructorScrollDown";
            this.btnInstructorScrollDown.Size = new System.Drawing.Size(67, 187);
            this.btnInstructorScrollDown.TabIndex = 214;
            this.btnInstructorScrollDown.UseVisualStyleBackColor = true;
            this.btnInstructorScrollDown.Click += new System.EventHandler(this.btnInstructorScrollDown_Click);
            // 
            // btnInstructorUp
            // 
            this.btnInstructorUp.Image = global::DojoSidekick.Properties.Resources.arrow_up_green;
            this.btnInstructorUp.Location = new System.Drawing.Point(335, 107);
            this.btnInstructorUp.Name = "btnInstructorUp";
            this.btnInstructorUp.Size = new System.Drawing.Size(67, 187);
            this.btnInstructorUp.TabIndex = 215;
            this.btnInstructorUp.UseVisualStyleBackColor = true;
            this.btnInstructorUp.Click += new System.EventHandler(this.btnInstructorUp_Click);
            // 
            // btnStudentUP
            // 
            this.btnStudentUP.Image = global::DojoSidekick.Properties.Resources.arrow_up_green;
            this.btnStudentUP.Location = new System.Drawing.Point(766, 110);
            this.btnStudentUP.Name = "btnStudentUP";
            this.btnStudentUP.Size = new System.Drawing.Size(67, 290);
            this.btnStudentUP.TabIndex = 217;
            this.btnStudentUP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnStudentUP.UseVisualStyleBackColor = true;
            this.btnStudentUP.Click += new System.EventHandler(this.btnStudentUP_Click);
            // 
            // btnStudentDown
            // 
            this.btnStudentDown.Image = global::DojoSidekick.Properties.Resources.arrow_down_green;
            this.btnStudentDown.Location = new System.Drawing.Point(766, 406);
            this.btnStudentDown.Name = "btnStudentDown";
            this.btnStudentDown.Size = new System.Drawing.Size(67, 290);
            this.btnStudentDown.TabIndex = 216;
            this.btnStudentDown.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnStudentDown.UseVisualStyleBackColor = true;
            this.btnStudentDown.Click += new System.EventHandler(this.btnStudentDown_Click);
            // 
            // btnVisitorUP
            // 
            this.btnVisitorUP.Image = global::DojoSidekick.Properties.Resources.arrow_up_green;
            this.btnVisitorUP.Location = new System.Drawing.Point(335, 498);
            this.btnVisitorUP.Name = "btnVisitorUP";
            this.btnVisitorUP.Size = new System.Drawing.Size(67, 95);
            this.btnVisitorUP.TabIndex = 219;
            this.btnVisitorUP.UseVisualStyleBackColor = true;
            this.btnVisitorUP.Click += new System.EventHandler(this.btnVisitorUP_Click);
            // 
            // btnVisitorDN
            // 
            this.btnVisitorDN.Image = global::DojoSidekick.Properties.Resources.arrow_down_green;
            this.btnVisitorDN.Location = new System.Drawing.Point(335, 601);
            this.btnVisitorDN.Name = "btnVisitorDN";
            this.btnVisitorDN.Size = new System.Drawing.Size(67, 95);
            this.btnVisitorDN.TabIndex = 218;
            this.btnVisitorDN.UseVisualStyleBackColor = true;
            this.btnVisitorDN.Click += new System.EventHandler(this.btnVisitorDN_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.studentIDDataGridViewTextBoxColumn,
            this.typeDataGridViewTextBoxColumn,
            this.familyLinkDataGridViewTextBoxColumn,
            this.familyHeadDataGridViewTextBoxColumn,
            this.firstnameDataGridViewTextBoxColumn,
            this.lastnameDataGridViewTextBoxColumn,
            this.currentRankDataGridViewTextBoxColumn,
            this.currentRankTextDataGridViewTextBoxColumn,
            this.lastPromotionDataGridViewTextBoxColumn,
            this.address1DataGridViewTextBoxColumn,
            this.address2DataGridViewTextBoxColumn,
            this.cityDataGridViewTextBoxColumn,
            this.stateDataGridViewTextBoxColumn,
            this.zipDataGridViewTextBoxColumn,
            this.genderDataGridViewTextBoxColumn,
            this.birthdateDataGridViewTextBoxColumn,
            this.homePhoneDataGridViewTextBoxColumn,
            this.workphoneDataGridViewTextBoxColumn,
            this.cellphoneDataGridViewTextBoxColumn,
            this.previousDataGridViewTextBoxColumn,
            this.previousStyleDataGridViewTextBoxColumn,
            this.previousYearsDataGridViewTextBoxColumn,
            this.emergency1DataGridViewTextBoxColumn,
            this.emergency1PhoneDataGridViewTextBoxColumn,
            this.emergency2DataGridViewTextBoxColumn,
            this.emergency2PhoneDataGridViewTextBoxColumn,
            this.dateStartDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.releaseFormDataGridViewTextBoxColumn,
            this.beltSizeDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
            this.monthlyDuesDataGridViewTextBoxColumn,
            this.commentsDataGridViewTextBoxColumn,
            this.kyu8DataGridViewTextBoxColumn,
            this.kyu7DataGridViewTextBoxColumn,
            this.kyu6DataGridViewTextBoxColumn,
            this.kyu5DataGridViewTextBoxColumn,
            this.kyu4DataGridViewTextBoxColumn,
            this.kyu3DataGridViewTextBoxColumn,
            this.kyu2DataGridViewTextBoxColumn,
            this.kyu1DataGridViewTextBoxColumn,
            this.dan1DataGridViewTextBoxColumn,
            this.dan2DataGridViewTextBoxColumn,
            this.dan3DataGridViewTextBoxColumn,
            this.dan4DataGridViewTextBoxColumn,
            this.dan5DataGridViewTextBoxColumn,
            this.dan6DataGridViewTextBoxColumn,
            this.dan7DataGridViewTextBoxColumn,
            this.dan8DataGridViewTextBoxColumn,
            this.dan9DataGridViewTextBoxColumn,
            this.parentsDataGridViewTextBoxColumn,
            this.photoIDDataGridViewTextBoxColumn,
            this.kidsClassPresentDataGridViewCheckBoxColumn,
            this.adultClassPresentDataGridViewCheckBoxColumn,
            this.dojoAffiliateDataGridViewTextBoxColumn,
            this.studentUIDDataGridViewTextBoxColumn,
            this.lastUpdatedDataGridViewTextBoxColumn,
            this.nextPaymentDueDataGridViewTextBoxColumn,
            this.paymentTypeDataGridViewTextBoxColumn,
            this.rankIDDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblStudentsBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(79, 624);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(148, 70);
            this.dataGridView1.TabIndex = 220;
            // 
            // studentIDDataGridViewTextBoxColumn
            // 
            this.studentIDDataGridViewTextBoxColumn.DataPropertyName = "StudentID";
            this.studentIDDataGridViewTextBoxColumn.HeaderText = "StudentID";
            this.studentIDDataGridViewTextBoxColumn.Name = "studentIDDataGridViewTextBoxColumn";
            // 
            // typeDataGridViewTextBoxColumn
            // 
            this.typeDataGridViewTextBoxColumn.DataPropertyName = "Type";
            this.typeDataGridViewTextBoxColumn.HeaderText = "Type";
            this.typeDataGridViewTextBoxColumn.Name = "typeDataGridViewTextBoxColumn";
            // 
            // familyLinkDataGridViewTextBoxColumn
            // 
            this.familyLinkDataGridViewTextBoxColumn.DataPropertyName = "FamilyLink";
            this.familyLinkDataGridViewTextBoxColumn.HeaderText = "FamilyLink";
            this.familyLinkDataGridViewTextBoxColumn.Name = "familyLinkDataGridViewTextBoxColumn";
            // 
            // familyHeadDataGridViewTextBoxColumn
            // 
            this.familyHeadDataGridViewTextBoxColumn.DataPropertyName = "FamilyHead";
            this.familyHeadDataGridViewTextBoxColumn.HeaderText = "FamilyHead";
            this.familyHeadDataGridViewTextBoxColumn.Name = "familyHeadDataGridViewTextBoxColumn";
            // 
            // firstnameDataGridViewTextBoxColumn
            // 
            this.firstnameDataGridViewTextBoxColumn.DataPropertyName = "Firstname";
            this.firstnameDataGridViewTextBoxColumn.HeaderText = "Firstname";
            this.firstnameDataGridViewTextBoxColumn.Name = "firstnameDataGridViewTextBoxColumn";
            // 
            // lastnameDataGridViewTextBoxColumn
            // 
            this.lastnameDataGridViewTextBoxColumn.DataPropertyName = "Lastname";
            this.lastnameDataGridViewTextBoxColumn.HeaderText = "Lastname";
            this.lastnameDataGridViewTextBoxColumn.Name = "lastnameDataGridViewTextBoxColumn";
            // 
            // currentRankDataGridViewTextBoxColumn
            // 
            this.currentRankDataGridViewTextBoxColumn.DataPropertyName = "CurrentRank";
            this.currentRankDataGridViewTextBoxColumn.HeaderText = "CurrentRank";
            this.currentRankDataGridViewTextBoxColumn.Name = "currentRankDataGridViewTextBoxColumn";
            // 
            // currentRankTextDataGridViewTextBoxColumn
            // 
            this.currentRankTextDataGridViewTextBoxColumn.DataPropertyName = "CurrentRank_Text";
            this.currentRankTextDataGridViewTextBoxColumn.HeaderText = "CurrentRank_Text";
            this.currentRankTextDataGridViewTextBoxColumn.Name = "currentRankTextDataGridViewTextBoxColumn";
            // 
            // lastPromotionDataGridViewTextBoxColumn
            // 
            this.lastPromotionDataGridViewTextBoxColumn.DataPropertyName = "LastPromotion";
            this.lastPromotionDataGridViewTextBoxColumn.HeaderText = "LastPromotion";
            this.lastPromotionDataGridViewTextBoxColumn.Name = "lastPromotionDataGridViewTextBoxColumn";
            // 
            // address1DataGridViewTextBoxColumn
            // 
            this.address1DataGridViewTextBoxColumn.DataPropertyName = "Address1";
            this.address1DataGridViewTextBoxColumn.HeaderText = "Address1";
            this.address1DataGridViewTextBoxColumn.Name = "address1DataGridViewTextBoxColumn";
            // 
            // address2DataGridViewTextBoxColumn
            // 
            this.address2DataGridViewTextBoxColumn.DataPropertyName = "Address2";
            this.address2DataGridViewTextBoxColumn.HeaderText = "Address2";
            this.address2DataGridViewTextBoxColumn.Name = "address2DataGridViewTextBoxColumn";
            // 
            // cityDataGridViewTextBoxColumn
            // 
            this.cityDataGridViewTextBoxColumn.DataPropertyName = "City";
            this.cityDataGridViewTextBoxColumn.HeaderText = "City";
            this.cityDataGridViewTextBoxColumn.Name = "cityDataGridViewTextBoxColumn";
            // 
            // stateDataGridViewTextBoxColumn
            // 
            this.stateDataGridViewTextBoxColumn.DataPropertyName = "State";
            this.stateDataGridViewTextBoxColumn.HeaderText = "State";
            this.stateDataGridViewTextBoxColumn.Name = "stateDataGridViewTextBoxColumn";
            // 
            // zipDataGridViewTextBoxColumn
            // 
            this.zipDataGridViewTextBoxColumn.DataPropertyName = "Zip";
            this.zipDataGridViewTextBoxColumn.HeaderText = "Zip";
            this.zipDataGridViewTextBoxColumn.Name = "zipDataGridViewTextBoxColumn";
            // 
            // genderDataGridViewTextBoxColumn
            // 
            this.genderDataGridViewTextBoxColumn.DataPropertyName = "Gender";
            this.genderDataGridViewTextBoxColumn.HeaderText = "Gender";
            this.genderDataGridViewTextBoxColumn.Name = "genderDataGridViewTextBoxColumn";
            // 
            // birthdateDataGridViewTextBoxColumn
            // 
            this.birthdateDataGridViewTextBoxColumn.DataPropertyName = "Birthdate";
            this.birthdateDataGridViewTextBoxColumn.HeaderText = "Birthdate";
            this.birthdateDataGridViewTextBoxColumn.Name = "birthdateDataGridViewTextBoxColumn";
            // 
            // homePhoneDataGridViewTextBoxColumn
            // 
            this.homePhoneDataGridViewTextBoxColumn.DataPropertyName = "HomePhone";
            this.homePhoneDataGridViewTextBoxColumn.HeaderText = "HomePhone";
            this.homePhoneDataGridViewTextBoxColumn.Name = "homePhoneDataGridViewTextBoxColumn";
            // 
            // workphoneDataGridViewTextBoxColumn
            // 
            this.workphoneDataGridViewTextBoxColumn.DataPropertyName = "Workphone";
            this.workphoneDataGridViewTextBoxColumn.HeaderText = "Workphone";
            this.workphoneDataGridViewTextBoxColumn.Name = "workphoneDataGridViewTextBoxColumn";
            // 
            // cellphoneDataGridViewTextBoxColumn
            // 
            this.cellphoneDataGridViewTextBoxColumn.DataPropertyName = "Cellphone";
            this.cellphoneDataGridViewTextBoxColumn.HeaderText = "Cellphone";
            this.cellphoneDataGridViewTextBoxColumn.Name = "cellphoneDataGridViewTextBoxColumn";
            // 
            // previousDataGridViewTextBoxColumn
            // 
            this.previousDataGridViewTextBoxColumn.DataPropertyName = "Previous";
            this.previousDataGridViewTextBoxColumn.HeaderText = "Previous";
            this.previousDataGridViewTextBoxColumn.Name = "previousDataGridViewTextBoxColumn";
            // 
            // previousStyleDataGridViewTextBoxColumn
            // 
            this.previousStyleDataGridViewTextBoxColumn.DataPropertyName = "PreviousStyle";
            this.previousStyleDataGridViewTextBoxColumn.HeaderText = "PreviousStyle";
            this.previousStyleDataGridViewTextBoxColumn.Name = "previousStyleDataGridViewTextBoxColumn";
            // 
            // previousYearsDataGridViewTextBoxColumn
            // 
            this.previousYearsDataGridViewTextBoxColumn.DataPropertyName = "PreviousYears";
            this.previousYearsDataGridViewTextBoxColumn.HeaderText = "PreviousYears";
            this.previousYearsDataGridViewTextBoxColumn.Name = "previousYearsDataGridViewTextBoxColumn";
            // 
            // emergency1DataGridViewTextBoxColumn
            // 
            this.emergency1DataGridViewTextBoxColumn.DataPropertyName = "Emergency1";
            this.emergency1DataGridViewTextBoxColumn.HeaderText = "Emergency1";
            this.emergency1DataGridViewTextBoxColumn.Name = "emergency1DataGridViewTextBoxColumn";
            // 
            // emergency1PhoneDataGridViewTextBoxColumn
            // 
            this.emergency1PhoneDataGridViewTextBoxColumn.DataPropertyName = "Emergency1Phone";
            this.emergency1PhoneDataGridViewTextBoxColumn.HeaderText = "Emergency1Phone";
            this.emergency1PhoneDataGridViewTextBoxColumn.Name = "emergency1PhoneDataGridViewTextBoxColumn";
            // 
            // emergency2DataGridViewTextBoxColumn
            // 
            this.emergency2DataGridViewTextBoxColumn.DataPropertyName = "Emergency2";
            this.emergency2DataGridViewTextBoxColumn.HeaderText = "Emergency2";
            this.emergency2DataGridViewTextBoxColumn.Name = "emergency2DataGridViewTextBoxColumn";
            // 
            // emergency2PhoneDataGridViewTextBoxColumn
            // 
            this.emergency2PhoneDataGridViewTextBoxColumn.DataPropertyName = "Emergency2Phone";
            this.emergency2PhoneDataGridViewTextBoxColumn.HeaderText = "Emergency2Phone";
            this.emergency2PhoneDataGridViewTextBoxColumn.Name = "emergency2PhoneDataGridViewTextBoxColumn";
            // 
            // dateStartDataGridViewTextBoxColumn
            // 
            this.dateStartDataGridViewTextBoxColumn.DataPropertyName = "DateStart";
            this.dateStartDataGridViewTextBoxColumn.HeaderText = "DateStart";
            this.dateStartDataGridViewTextBoxColumn.Name = "dateStartDataGridViewTextBoxColumn";
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "email";
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            // 
            // releaseFormDataGridViewTextBoxColumn
            // 
            this.releaseFormDataGridViewTextBoxColumn.DataPropertyName = "ReleaseForm";
            this.releaseFormDataGridViewTextBoxColumn.HeaderText = "ReleaseForm";
            this.releaseFormDataGridViewTextBoxColumn.Name = "releaseFormDataGridViewTextBoxColumn";
            // 
            // beltSizeDataGridViewTextBoxColumn
            // 
            this.beltSizeDataGridViewTextBoxColumn.DataPropertyName = "BeltSize";
            this.beltSizeDataGridViewTextBoxColumn.HeaderText = "BeltSize";
            this.beltSizeDataGridViewTextBoxColumn.Name = "beltSizeDataGridViewTextBoxColumn";
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "Status";
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            // 
            // monthlyDuesDataGridViewTextBoxColumn
            // 
            this.monthlyDuesDataGridViewTextBoxColumn.DataPropertyName = "MonthlyDues";
            this.monthlyDuesDataGridViewTextBoxColumn.HeaderText = "MonthlyDues";
            this.monthlyDuesDataGridViewTextBoxColumn.Name = "monthlyDuesDataGridViewTextBoxColumn";
            // 
            // commentsDataGridViewTextBoxColumn
            // 
            this.commentsDataGridViewTextBoxColumn.DataPropertyName = "Comments";
            this.commentsDataGridViewTextBoxColumn.HeaderText = "Comments";
            this.commentsDataGridViewTextBoxColumn.Name = "commentsDataGridViewTextBoxColumn";
            // 
            // kyu8DataGridViewTextBoxColumn
            // 
            this.kyu8DataGridViewTextBoxColumn.DataPropertyName = "kyu8";
            this.kyu8DataGridViewTextBoxColumn.HeaderText = "kyu8";
            this.kyu8DataGridViewTextBoxColumn.Name = "kyu8DataGridViewTextBoxColumn";
            // 
            // kyu7DataGridViewTextBoxColumn
            // 
            this.kyu7DataGridViewTextBoxColumn.DataPropertyName = "kyu7";
            this.kyu7DataGridViewTextBoxColumn.HeaderText = "kyu7";
            this.kyu7DataGridViewTextBoxColumn.Name = "kyu7DataGridViewTextBoxColumn";
            // 
            // kyu6DataGridViewTextBoxColumn
            // 
            this.kyu6DataGridViewTextBoxColumn.DataPropertyName = "kyu6";
            this.kyu6DataGridViewTextBoxColumn.HeaderText = "kyu6";
            this.kyu6DataGridViewTextBoxColumn.Name = "kyu6DataGridViewTextBoxColumn";
            // 
            // kyu5DataGridViewTextBoxColumn
            // 
            this.kyu5DataGridViewTextBoxColumn.DataPropertyName = "kyu5";
            this.kyu5DataGridViewTextBoxColumn.HeaderText = "kyu5";
            this.kyu5DataGridViewTextBoxColumn.Name = "kyu5DataGridViewTextBoxColumn";
            // 
            // kyu4DataGridViewTextBoxColumn
            // 
            this.kyu4DataGridViewTextBoxColumn.DataPropertyName = "kyu4";
            this.kyu4DataGridViewTextBoxColumn.HeaderText = "kyu4";
            this.kyu4DataGridViewTextBoxColumn.Name = "kyu4DataGridViewTextBoxColumn";
            // 
            // kyu3DataGridViewTextBoxColumn
            // 
            this.kyu3DataGridViewTextBoxColumn.DataPropertyName = "kyu3";
            this.kyu3DataGridViewTextBoxColumn.HeaderText = "kyu3";
            this.kyu3DataGridViewTextBoxColumn.Name = "kyu3DataGridViewTextBoxColumn";
            // 
            // kyu2DataGridViewTextBoxColumn
            // 
            this.kyu2DataGridViewTextBoxColumn.DataPropertyName = "kyu2";
            this.kyu2DataGridViewTextBoxColumn.HeaderText = "kyu2";
            this.kyu2DataGridViewTextBoxColumn.Name = "kyu2DataGridViewTextBoxColumn";
            // 
            // kyu1DataGridViewTextBoxColumn
            // 
            this.kyu1DataGridViewTextBoxColumn.DataPropertyName = "kyu1";
            this.kyu1DataGridViewTextBoxColumn.HeaderText = "kyu1";
            this.kyu1DataGridViewTextBoxColumn.Name = "kyu1DataGridViewTextBoxColumn";
            // 
            // dan1DataGridViewTextBoxColumn
            // 
            this.dan1DataGridViewTextBoxColumn.DataPropertyName = "dan1";
            this.dan1DataGridViewTextBoxColumn.HeaderText = "dan1";
            this.dan1DataGridViewTextBoxColumn.Name = "dan1DataGridViewTextBoxColumn";
            // 
            // dan2DataGridViewTextBoxColumn
            // 
            this.dan2DataGridViewTextBoxColumn.DataPropertyName = "dan2";
            this.dan2DataGridViewTextBoxColumn.HeaderText = "dan2";
            this.dan2DataGridViewTextBoxColumn.Name = "dan2DataGridViewTextBoxColumn";
            // 
            // dan3DataGridViewTextBoxColumn
            // 
            this.dan3DataGridViewTextBoxColumn.DataPropertyName = "dan3";
            this.dan3DataGridViewTextBoxColumn.HeaderText = "dan3";
            this.dan3DataGridViewTextBoxColumn.Name = "dan3DataGridViewTextBoxColumn";
            // 
            // dan4DataGridViewTextBoxColumn
            // 
            this.dan4DataGridViewTextBoxColumn.DataPropertyName = "dan4";
            this.dan4DataGridViewTextBoxColumn.HeaderText = "dan4";
            this.dan4DataGridViewTextBoxColumn.Name = "dan4DataGridViewTextBoxColumn";
            // 
            // dan5DataGridViewTextBoxColumn
            // 
            this.dan5DataGridViewTextBoxColumn.DataPropertyName = "dan5";
            this.dan5DataGridViewTextBoxColumn.HeaderText = "dan5";
            this.dan5DataGridViewTextBoxColumn.Name = "dan5DataGridViewTextBoxColumn";
            // 
            // dan6DataGridViewTextBoxColumn
            // 
            this.dan6DataGridViewTextBoxColumn.DataPropertyName = "dan6";
            this.dan6DataGridViewTextBoxColumn.HeaderText = "dan6";
            this.dan6DataGridViewTextBoxColumn.Name = "dan6DataGridViewTextBoxColumn";
            // 
            // dan7DataGridViewTextBoxColumn
            // 
            this.dan7DataGridViewTextBoxColumn.DataPropertyName = "dan7";
            this.dan7DataGridViewTextBoxColumn.HeaderText = "dan7";
            this.dan7DataGridViewTextBoxColumn.Name = "dan7DataGridViewTextBoxColumn";
            // 
            // dan8DataGridViewTextBoxColumn
            // 
            this.dan8DataGridViewTextBoxColumn.DataPropertyName = "dan8";
            this.dan8DataGridViewTextBoxColumn.HeaderText = "dan8";
            this.dan8DataGridViewTextBoxColumn.Name = "dan8DataGridViewTextBoxColumn";
            // 
            // dan9DataGridViewTextBoxColumn
            // 
            this.dan9DataGridViewTextBoxColumn.DataPropertyName = "dan9";
            this.dan9DataGridViewTextBoxColumn.HeaderText = "dan9";
            this.dan9DataGridViewTextBoxColumn.Name = "dan9DataGridViewTextBoxColumn";
            // 
            // parentsDataGridViewTextBoxColumn
            // 
            this.parentsDataGridViewTextBoxColumn.DataPropertyName = "Parents";
            this.parentsDataGridViewTextBoxColumn.HeaderText = "Parents";
            this.parentsDataGridViewTextBoxColumn.Name = "parentsDataGridViewTextBoxColumn";
            // 
            // photoIDDataGridViewTextBoxColumn
            // 
            this.photoIDDataGridViewTextBoxColumn.DataPropertyName = "PhotoID";
            this.photoIDDataGridViewTextBoxColumn.HeaderText = "PhotoID";
            this.photoIDDataGridViewTextBoxColumn.Name = "photoIDDataGridViewTextBoxColumn";
            // 
            // kidsClassPresentDataGridViewCheckBoxColumn
            // 
            this.kidsClassPresentDataGridViewCheckBoxColumn.DataPropertyName = "KidsClassPresent";
            this.kidsClassPresentDataGridViewCheckBoxColumn.HeaderText = "KidsClassPresent";
            this.kidsClassPresentDataGridViewCheckBoxColumn.Name = "kidsClassPresentDataGridViewCheckBoxColumn";
            // 
            // adultClassPresentDataGridViewCheckBoxColumn
            // 
            this.adultClassPresentDataGridViewCheckBoxColumn.DataPropertyName = "AdultClassPresent";
            this.adultClassPresentDataGridViewCheckBoxColumn.HeaderText = "AdultClassPresent";
            this.adultClassPresentDataGridViewCheckBoxColumn.Name = "adultClassPresentDataGridViewCheckBoxColumn";
            // 
            // dojoAffiliateDataGridViewTextBoxColumn
            // 
            this.dojoAffiliateDataGridViewTextBoxColumn.DataPropertyName = "DojoAffiliate";
            this.dojoAffiliateDataGridViewTextBoxColumn.HeaderText = "DojoAffiliate";
            this.dojoAffiliateDataGridViewTextBoxColumn.Name = "dojoAffiliateDataGridViewTextBoxColumn";
            // 
            // studentUIDDataGridViewTextBoxColumn
            // 
            this.studentUIDDataGridViewTextBoxColumn.DataPropertyName = "StudentUID";
            this.studentUIDDataGridViewTextBoxColumn.HeaderText = "StudentUID";
            this.studentUIDDataGridViewTextBoxColumn.Name = "studentUIDDataGridViewTextBoxColumn";
            // 
            // lastUpdatedDataGridViewTextBoxColumn
            // 
            this.lastUpdatedDataGridViewTextBoxColumn.DataPropertyName = "LastUpdated";
            this.lastUpdatedDataGridViewTextBoxColumn.HeaderText = "LastUpdated";
            this.lastUpdatedDataGridViewTextBoxColumn.Name = "lastUpdatedDataGridViewTextBoxColumn";
            // 
            // nextPaymentDueDataGridViewTextBoxColumn
            // 
            this.nextPaymentDueDataGridViewTextBoxColumn.DataPropertyName = "NextPaymentDue";
            this.nextPaymentDueDataGridViewTextBoxColumn.HeaderText = "NextPaymentDue";
            this.nextPaymentDueDataGridViewTextBoxColumn.Name = "nextPaymentDueDataGridViewTextBoxColumn";
            // 
            // paymentTypeDataGridViewTextBoxColumn
            // 
            this.paymentTypeDataGridViewTextBoxColumn.DataPropertyName = "PaymentType";
            this.paymentTypeDataGridViewTextBoxColumn.HeaderText = "PaymentType";
            this.paymentTypeDataGridViewTextBoxColumn.Name = "paymentTypeDataGridViewTextBoxColumn";
            // 
            // rankIDDataGridViewTextBoxColumn
            // 
            this.rankIDDataGridViewTextBoxColumn.DataPropertyName = "RankID";
            this.rankIDDataGridViewTextBoxColumn.HeaderText = "RankID";
            this.rankIDDataGridViewTextBoxColumn.Name = "rankIDDataGridViewTextBoxColumn";
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.tblDojosTableAdapter = null;
            this.tableAdapterManager.tblMemberTypesTableAdapter = null;
            this.tableAdapterManager.tblPaymentTypesTableAdapter = null;
            this.tableAdapterManager.tblRankTableAdapter = this.tblRankTableAdapter;
            this.tableAdapterManager.tblstudentsTableAdapter = this.tblstudentsTableAdapter;
            this.tableAdapterManager.UpdateOrder = DojoSidekick.DojoSideKickDataTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // tblRankTableAdapter
            // 
            this.tblRankTableAdapter.ClearBeforeFill = true;
            // 
            // tblstudentsTableAdapter
            // 
            this.tblstudentsTableAdapter.ClearBeforeFill = true;
            // 
            // frmSignIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1350, 729);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnVisitorUP);
            this.Controls.Add(this.btnVisitorDN);
            this.Controls.Add(this.btnStudentUP);
            this.Controls.Add(this.btnStudentDown);
            this.Controls.Add(this.btnInstructorUp);
            this.Controls.Add(this.btnInstructorScrollDown);
            this.Controls.Add(this.lblAdultPct);
            this.Controls.Add(this.lblKidsPct);
            this.Controls.Add(this.txtNextPmtDateMain);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnRefreshClassDate);
            this.Controls.Add(this.cbxAutoUpdate);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblTimerCheck);
            this.Controls.Add(this.btnVisitor);
            this.Controls.Add(this.btnAttendance);
            this.Controls.Add(this.btnEditStudent);
            this.Controls.Add(this.btnClearClass);
            this.Controls.Add(this.kidsClassCountTextBox);
            this.Controls.Add(this.adultsClassCountTextBox);
            this.Controls.Add(this.pnlStudent);
            this.Controls.Add(this.lblAdultHrs);
            this.Controls.Add(this.txtAdultHrs);
            this.Controls.Add(this.label1);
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
            this.Name = "frmSignIn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sign-in Form";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmSignin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSideKickData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgInstructors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgStudents)).EndInit();
            this.pnlStudent.ResumeLayout(false);
            this.pnlStudent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgVisitors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAdultCheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAdultX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKidsCheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picKidsX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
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
        private System.Windows.Forms.Label lblAdultHrs;
        private System.Windows.Forms.TextBox txtAdultHrs;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtKidsHrs;
        //private dbLebanonDojoDataSetTableAdapters.tblStudentsTableAdapter tblStudentsTableAdapter;
        //private dbLebanonDojoDataSetTableAdapters.TableAdapterManager tableAdapterManager;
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
        private System.Windows.Forms.Button btnRefreshClassDate;
        private System.Windows.Forms.TextBox txtStudentUID;
        private System.Windows.Forms.TextBox txtParents;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.TextBox txtNextPmtPanel;
        private System.Windows.Forms.TextBox txtPaymentType;
        private System.Windows.Forms.TextBox txtNextPmtDateMain;
        //private dbLebanonDojoDataSetTableAdapters.tblpaymenttypesTableAdapter tblpaymenttypesTableAdapter;
        private System.Windows.Forms.TextBox txtPmtTypeDesc;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button btnAttendance;
        private Infragistics.Win.AppStyling.Runtime.AppStylistRuntime appStylistRuntime1;
        private System.Windows.Forms.Label lblKidsPct;
        private System.Windows.Forms.Label lblAdultPct;
        private System.Windows.Forms.Button btnInstructorScrollDown;
        private System.Windows.Forms.Button btnInstructorUp;
        private System.Windows.Forms.Button btnStudentUP;
        private System.Windows.Forms.Button btnStudentDown;
        private System.Windows.Forms.Button btnVisitorUP;
        private System.Windows.Forms.Button btnVisitorDN;
        private System.Windows.Forms.DataGridViewTextBoxColumn InstructorStudentIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn InstructorFullnameColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn InstructorKidsColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn InstructorAdultColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StudentStudentIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn StudentFullNameColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn StudentKidsColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn StudentAdultColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VisitorStudentIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VisitorFullNameColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn VisitorKidsColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn VisitorAdultColumn;
        private DojoSideKickData dojoSideKickData;
        private System.Windows.Forms.BindingSource tblStudentsBindingSource;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn familyLinkDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn familyHeadDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn firstnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn currentRankDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn currentRankTextDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastPromotionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn address1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn address2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn zipDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn genderDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn birthdateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn homePhoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn workphoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cellphoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn previousDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn previousStyleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn previousYearsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emergency1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emergency1PhoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emergency2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emergency2PhoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateStartDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn releaseFormDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn beltSizeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn monthlyDuesDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn commentsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kyu8DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kyu7DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kyu6DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kyu5DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kyu4DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kyu3DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kyu2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kyu1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dan1DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dan2DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dan3DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dan4DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dan5DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dan6DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dan7DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dan8DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dan9DataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn parentsDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn photoIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn kidsClassPresentDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn adultClassPresentDataGridViewCheckBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dojoAffiliateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentUIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastUpdatedDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nextPaymentDueDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rankIDDataGridViewTextBoxColumn;
        private DojoSideKickDataTableAdapters.TableAdapterManager tableAdapterManager;
        private DojoSideKickDataTableAdapters.tblRankTableAdapter tblRankTableAdapter;
        private DojoSideKickDataTableAdapters.tblstudentsTableAdapter tblstudentsTableAdapter;
    }
}