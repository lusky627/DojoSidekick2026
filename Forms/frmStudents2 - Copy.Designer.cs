namespace DojoSidekick.Forms
{
    partial class frmStudents2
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
            System.Windows.Forms.Label label7;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label statusLabel;
            System.Windows.Forms.Label lastnameLabel;
            System.Windows.Forms.Label firstnameLabel;
            System.Windows.Forms.Label familyLinkLabel;
            System.Windows.Forms.Label studentIDLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label lblDue;
            System.Windows.Forms.Label parentsLabel;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label homePhoneLabel;
            System.Windows.Forms.Label emailLabel;
            System.Windows.Forms.Label label8;
            System.Windows.Forms.Label emergency1Label;
            System.Windows.Forms.Label birthdateLabel;
            System.Windows.Forms.Label cityLabel;
            System.Windows.Forms.Label address1Label;
            System.Windows.Forms.Label typeLabel;
            System.Windows.Forms.Label address2Label;
            System.Windows.Forms.Label dateStartLabel;
            System.Windows.Forms.Label lblAmount;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.Label lblSince;
            System.Windows.Forms.Label currentRankLabel;
            System.Windows.Forms.Label lastPromotionLabel;
            System.Windows.Forms.Label _8danLabel1;
            System.Windows.Forms.Label _7kyuLabel1;
            System.Windows.Forms.Label _6kyuLabel1;
            System.Windows.Forms.Label _5kyuLabel1;
            System.Windows.Forms.Label _4kyuLabel1;
            System.Windows.Forms.Label _2danLabel1;
            System.Windows.Forms.Label _7danLabel1;
            System.Windows.Forms.Label _1kyuLabel1;
            System.Windows.Forms.Label _2kyuLabel1;
            System.Windows.Forms.Label _3danLabel1;
            System.Windows.Forms.Label _3kyuLabel1;
            System.Windows.Forms.Label _6danLabel1;
            System.Windows.Forms.Label _1danLabel1;
            System.Windows.Forms.Label _4danLabel1;
            System.Windows.Forms.Label _8kyuLabel;
            System.Windows.Forms.Label _5danLabel1;
            this.tblStudentsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dojoSideKickData = new DojoSidekick.DojoSideKickData();
            this.tblstudentsTableAdapter = new DojoSidekick.DojoSideKickDataTableAdapters.tblstudentsTableAdapter();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnClearDue = new System.Windows.Forms.Button();
            this.txtNextDue = new System.Windows.Forms.TextBox();
            this.cbxPaymentType = new System.Windows.Forms.ComboBox();
            this.txtIDTest = new System.Windows.Forms.TextBox();
            this.cbxDojo = new System.Windows.Forms.ComboBox();
            this.emergency1PhoneTextBox = new System.Windows.Forms.TextBox();
            this.emergency1TextBox = new System.Windows.Forms.TextBox();
            this.parentsTextBox = new System.Windows.Forms.TextBox();
            this.cbxStatus = new System.Windows.Forms.ComboBox();
            this.cbxStudentType = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.monthlyDuesTextBox = new System.Windows.Forms.TextBox();
            this.studentIDTextBox = new System.Windows.Forms.TextBox();
            this.lastnameTextBox = new System.Windows.Forms.TextBox();
            this.cellphoneTextBox = new System.Windows.Forms.TextBox();
            this.firstnameTextBox = new System.Windows.Forms.TextBox();
            this.workphoneTextBox = new System.Windows.Forms.TextBox();
            this.dateStartTextBox = new System.Windows.Forms.TextBox();
            this.emergency2TextBox = new System.Windows.Forms.TextBox();
            this.emergency2PhoneTextBox = new System.Windows.Forms.TextBox();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.homePhoneTextBox = new System.Windows.Forms.TextBox();
            this.birthdateTextBox = new System.Windows.Forms.TextBox();
            this.cityTextBox = new System.Windows.Forms.TextBox();
            this.stateTextBox = new System.Windows.Forms.TextBox();
            this.zipTextBox = new System.Windows.Forms.TextBox();
            this.address1TextBox = new System.Windows.Forms.TextBox();
            this.familyLinkTextBox = new System.Windows.Forms.TextBox();
            this.address2TextBox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtLastUpdated = new System.Windows.Forms.TextBox();
            this.dgStudentSelector = new System.Windows.Forms.DataGridView();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.rbFilterInactive = new System.Windows.Forms.RadioButton();
            this.rbFilterActive = new System.Windows.Forms.RadioButton();
            this.gbxActiveFilter = new System.Windows.Forms.GroupBox();
            this.studentSelectorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dtLastPromotion = new System.Windows.Forms.DateTimePicker();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtTimeSince = new System.Windows.Forms.TextBox();
            this.ddlCurrentRank = new System.Windows.Forms.ComboBox();
            this.txtCurrentRank_Text = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this._8thKyu = new System.Windows.Forms.TextBox();
            this.btnClearRankBox = new System.Windows.Forms.Button();
            this.btnRefreshRank = new System.Windows.Forms.Button();
            this._7thKyu = new System.Windows.Forms.TextBox();
            this._6thKyu = new System.Windows.Forms.TextBox();
            this._5thKyu = new System.Windows.Forms.TextBox();
            this._4thKyu = new System.Windows.Forms.TextBox();
            this._2ndDan = new System.Windows.Forms.TextBox();
            this._3rdDan = new System.Windows.Forms.TextBox();
            this._8thDan = new System.Windows.Forms.TextBox();
            this._4thDan = new System.Windows.Forms.TextBox();
            this._1stDan = new System.Windows.Forms.TextBox();
            this._7thDan = new System.Windows.Forms.TextBox();
            this._5thDan = new System.Windows.Forms.TextBox();
            this._6thDan = new System.Windows.Forms.TextBox();
            this._3rdKyu = new System.Windows.Forms.TextBox();
            this._2ndKyu = new System.Windows.Forms.TextBox();
            this._1stKyu = new System.Windows.Forms.TextBox();
            this.txtSelectedRank = new System.Windows.Forms.TextBox();
            this.fullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.studentID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            label7 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            statusLabel = new System.Windows.Forms.Label();
            lastnameLabel = new System.Windows.Forms.Label();
            firstnameLabel = new System.Windows.Forms.Label();
            familyLinkLabel = new System.Windows.Forms.Label();
            studentIDLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            lblDue = new System.Windows.Forms.Label();
            parentsLabel = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            homePhoneLabel = new System.Windows.Forms.Label();
            emailLabel = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            emergency1Label = new System.Windows.Forms.Label();
            birthdateLabel = new System.Windows.Forms.Label();
            cityLabel = new System.Windows.Forms.Label();
            address1Label = new System.Windows.Forms.Label();
            typeLabel = new System.Windows.Forms.Label();
            address2Label = new System.Windows.Forms.Label();
            dateStartLabel = new System.Windows.Forms.Label();
            lblAmount = new System.Windows.Forms.Label();
            lblSince = new System.Windows.Forms.Label();
            currentRankLabel = new System.Windows.Forms.Label();
            lastPromotionLabel = new System.Windows.Forms.Label();
            _8danLabel1 = new System.Windows.Forms.Label();
            _7kyuLabel1 = new System.Windows.Forms.Label();
            _6kyuLabel1 = new System.Windows.Forms.Label();
            _5kyuLabel1 = new System.Windows.Forms.Label();
            _4kyuLabel1 = new System.Windows.Forms.Label();
            _2danLabel1 = new System.Windows.Forms.Label();
            _7danLabel1 = new System.Windows.Forms.Label();
            _1kyuLabel1 = new System.Windows.Forms.Label();
            _2kyuLabel1 = new System.Windows.Forms.Label();
            _3danLabel1 = new System.Windows.Forms.Label();
            _3kyuLabel1 = new System.Windows.Forms.Label();
            _6danLabel1 = new System.Windows.Forms.Label();
            _1danLabel1 = new System.Windows.Forms.Label();
            _4danLabel1 = new System.Windows.Forms.Label();
            _8kyuLabel = new System.Windows.Forms.Label();
            _5danLabel1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSideKickData)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgStudentSelector)).BeginInit();
            this.gbxActiveFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentSelectorBindingSource)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label7.ForeColor = System.Drawing.Color.Black;
            label7.Location = new System.Drawing.Point(653, 110);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(156, 30);
            label7.TabIndex = 205;
            label7.Text = "Payment Type";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label3.ForeColor = System.Drawing.Color.Black;
            label3.Location = new System.Drawing.Point(656, 369);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(70, 30);
            label3.TabIndex = 79;
            label3.Text = "Phone";
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            statusLabel.ForeColor = System.Drawing.Color.Black;
            statusLabel.Location = new System.Drawing.Point(699, -2);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new System.Drawing.Size(90, 30);
            statusLabel.TabIndex = 70;
            statusLabel.Text = "Status:";
            // 
            // lastnameLabel
            // 
            lastnameLabel.AutoSize = true;
            lastnameLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lastnameLabel.ForeColor = System.Drawing.Color.Black;
            lastnameLabel.Location = new System.Drawing.Point(439, -2);
            lastnameLabel.Name = "lastnameLabel";
            lastnameLabel.Size = new System.Drawing.Size(117, 30);
            lastnameLabel.TabIndex = 20;
            lastnameLabel.Text = "Lastname:";
            // 
            // firstnameLabel
            // 
            firstnameLabel.AutoSize = true;
            firstnameLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            firstnameLabel.ForeColor = System.Drawing.Color.Black;
            firstnameLabel.Location = new System.Drawing.Point(165, -2);
            firstnameLabel.Name = "firstnameLabel";
            firstnameLabel.Size = new System.Drawing.Size(122, 30);
            firstnameLabel.TabIndex = 26;
            firstnameLabel.Text = "Firstname:";
            // 
            // familyLinkLabel
            // 
            familyLinkLabel.AutoSize = true;
            familyLinkLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            familyLinkLabel.ForeColor = System.Drawing.Color.Black;
            familyLinkLabel.Location = new System.Drawing.Point(644, 334);
            familyLinkLabel.Name = "familyLinkLabel";
            familyLinkLabel.Size = new System.Drawing.Size(122, 30);
            familyLinkLabel.TabIndex = 14;
            familyLinkLabel.Text = "Family ID:";
            // 
            // studentIDLabel
            // 
            studentIDLabel.AutoSize = true;
            studentIDLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            studentIDLabel.ForeColor = System.Drawing.Color.Black;
            studentIDLabel.Location = new System.Drawing.Point(25, -2);
            studentIDLabel.Name = "studentIDLabel";
            studentIDLabel.Size = new System.Drawing.Size(48, 30);
            studentIDLabel.TabIndex = 10;
            studentIDLabel.Text = "ID:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.ForeColor = System.Drawing.Color.Black;
            label1.Location = new System.Drawing.Point(343, 369);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(70, 30);
            label1.TabIndex = 78;
            label1.Text = "Name";
            // 
            // lblDue
            // 
            lblDue.AutoSize = true;
            lblDue.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lblDue.ForeColor = System.Drawing.Color.Black;
            lblDue.Location = new System.Drawing.Point(636, 186);
            lblDue.Name = "lblDue";
            lblDue.Size = new System.Drawing.Size(60, 30);
            lblDue.TabIndex = 72;
            lblDue.Text = "Due:";
            // 
            // parentsLabel
            // 
            parentsLabel.AutoSize = true;
            parentsLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            parentsLabel.ForeColor = System.Drawing.Color.Black;
            parentsLabel.Location = new System.Drawing.Point(57, 75);
            parentsLabel.Name = "parentsLabel";
            parentsLabel.Size = new System.Drawing.Size(98, 30);
            parentsLabel.TabIndex = 79;
            parentsLabel.Text = "Parents:";
            parentsLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label2.ForeColor = System.Drawing.Color.Black;
            label2.Location = new System.Drawing.Point(34, 522);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(121, 30);
            label2.TabIndex = 77;
            label2.Text = "Comments:";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // homePhoneLabel
            // 
            homePhoneLabel.AutoSize = true;
            homePhoneLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            homePhoneLabel.ForeColor = System.Drawing.Color.Black;
            homePhoneLabel.Location = new System.Drawing.Point(76, 291);
            homePhoneLabel.Name = "homePhoneLabel";
            homePhoneLabel.Size = new System.Drawing.Size(79, 30);
            homePhoneLabel.TabIndex = 42;
            homePhoneLabel.Text = "Phone:";
            homePhoneLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            emailLabel.ForeColor = System.Drawing.Color.Black;
            emailLabel.Location = new System.Drawing.Point(80, 484);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new System.Drawing.Size(75, 30);
            emailLabel.TabIndex = 64;
            emailLabel.Text = "Email:";
            emailLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label8.ForeColor = System.Drawing.Color.Black;
            label8.Location = new System.Drawing.Point(45, 438);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(110, 30);
            label8.TabIndex = 54;
            label8.Text = "Contacts:";
            label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // emergency1Label
            // 
            emergency1Label.AutoSize = true;
            emergency1Label.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            emergency1Label.ForeColor = System.Drawing.Color.Black;
            emergency1Label.Location = new System.Drawing.Point(34, 398);
            emergency1Label.Name = "emergency1Label";
            emergency1Label.Size = new System.Drawing.Size(121, 30);
            emergency1Label.TabIndex = 54;
            emergency1Label.Text = "Emergency";
            emergency1Label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // birthdateLabel
            // 
            birthdateLabel.AutoSize = true;
            birthdateLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            birthdateLabel.ForeColor = System.Drawing.Color.Black;
            birthdateLabel.Location = new System.Drawing.Point(36, 334);
            birthdateLabel.Name = "birthdateLabel";
            birthdateLabel.Size = new System.Drawing.Size(119, 30);
            birthdateLabel.TabIndex = 40;
            birthdateLabel.Text = "Birthdate:";
            birthdateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cityLabel
            // 
            cityLabel.AutoSize = true;
            cityLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            cityLabel.ForeColor = System.Drawing.Color.Black;
            cityLabel.Location = new System.Drawing.Point(-1, 244);
            cityLabel.Name = "cityLabel";
            cityLabel.Size = new System.Drawing.Size(156, 30);
            cityLabel.TabIndex = 32;
            cityLabel.Text = "City, St, Zip:";
            cityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // address1Label
            // 
            address1Label.AutoSize = true;
            address1Label.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            address1Label.ForeColor = System.Drawing.Color.Black;
            address1Label.Location = new System.Drawing.Point(39, 159);
            address1Label.Name = "address1Label";
            address1Label.Size = new System.Drawing.Size(116, 30);
            address1Label.TabIndex = 28;
            address1Label.Text = "Address1:";
            address1Label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // typeLabel
            // 
            typeLabel.AutoSize = true;
            typeLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            typeLabel.ForeColor = System.Drawing.Color.Black;
            typeLabel.Location = new System.Drawing.Point(83, 118);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new System.Drawing.Size(72, 30);
            typeLabel.TabIndex = 12;
            typeLabel.Text = "Type:";
            typeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // address2Label
            // 
            address2Label.AutoSize = true;
            address2Label.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            address2Label.ForeColor = System.Drawing.Color.Black;
            address2Label.Location = new System.Drawing.Point(39, 198);
            address2Label.Name = "address2Label";
            address2Label.Size = new System.Drawing.Size(116, 30);
            address2Label.TabIndex = 30;
            address2Label.Text = "Address2:";
            address2Label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dateStartLabel
            // 
            dateStartLabel.AutoSize = true;
            dateStartLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dateStartLabel.ForeColor = System.Drawing.Color.Black;
            dateStartLabel.Location = new System.Drawing.Point(343, 333);
            dateStartLabel.Name = "dateStartLabel";
            dateStartLabel.Size = new System.Drawing.Size(137, 30);
            dateStartLabel.TabIndex = 62;
            dateStartLabel.Text = "Date Start:";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lblAmount.ForeColor = System.Drawing.Color.Black;
            lblAmount.Location = new System.Drawing.Point(600, 224);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new System.Drawing.Size(96, 30);
            lblAmount.TabIndex = 208;
            lblAmount.Text = "Amount:";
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
            // tblstudentsTableAdapter
            // 
            this.tblstudentsTableAdapter.ClearBeforeFill = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.btnClearDue);
            this.panel1.Controls.Add(this.txtNextDue);
            this.panel1.Controls.Add(this.cbxPaymentType);
            this.panel1.Controls.Add(label7);
            this.panel1.Controls.Add(this.txtIDTest);
            this.panel1.Controls.Add(this.cbxDojo);
            this.panel1.Controls.Add(this.emergency1PhoneTextBox);
            this.panel1.Controls.Add(this.emergency1TextBox);
            this.panel1.Controls.Add(this.parentsTextBox);
            this.panel1.Controls.Add(this.cbxStatus);
            this.panel1.Controls.Add(this.cbxStudentType);
            this.panel1.Controls.Add(label3);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(statusLabel);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.monthlyDuesTextBox);
            this.panel1.Controls.Add(this.studentIDTextBox);
            this.panel1.Controls.Add(this.lastnameTextBox);
            this.panel1.Controls.Add(lastnameLabel);
            this.panel1.Controls.Add(this.cellphoneTextBox);
            this.panel1.Controls.Add(this.firstnameTextBox);
            this.panel1.Controls.Add(this.workphoneTextBox);
            this.panel1.Controls.Add(this.dateStartTextBox);
            this.panel1.Controls.Add(this.emergency2TextBox);
            this.panel1.Controls.Add(this.emergency2PhoneTextBox);
            this.panel1.Controls.Add(this.emailTextBox);
            this.panel1.Controls.Add(this.homePhoneTextBox);
            this.panel1.Controls.Add(firstnameLabel);
            this.panel1.Controls.Add(this.birthdateTextBox);
            this.panel1.Controls.Add(this.cityTextBox);
            this.panel1.Controls.Add(this.stateTextBox);
            this.panel1.Controls.Add(this.zipTextBox);
            this.panel1.Controls.Add(familyLinkLabel);
            this.panel1.Controls.Add(this.address1TextBox);
            this.panel1.Controls.Add(this.familyLinkTextBox);
            this.panel1.Controls.Add(this.address2TextBox);
            this.panel1.Controls.Add(studentIDLabel);
            this.panel1.Controls.Add(label1);
            this.panel1.Controls.Add(lblDue);
            this.panel1.Controls.Add(parentsLabel);
            this.panel1.Controls.Add(label2);
            this.panel1.Controls.Add(homePhoneLabel);
            this.panel1.Controls.Add(emailLabel);
            this.panel1.Controls.Add(label8);
            this.panel1.Controls.Add(emergency1Label);
            this.panel1.Controls.Add(birthdateLabel);
            this.panel1.Controls.Add(cityLabel);
            this.panel1.Controls.Add(address1Label);
            this.panel1.Controls.Add(typeLabel);
            this.panel1.Controls.Add(address2Label);
            this.panel1.Controls.Add(dateStartLabel);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txtLastUpdated);
            this.panel1.Controls.Add(lblAmount);
            this.panel1.ForeColor = System.Drawing.Color.Transparent;
            this.panel1.Location = new System.Drawing.Point(12, 9);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(852, 579);
            this.panel1.TabIndex = 1;
            // 
            // btnClearDue
            // 
            this.btnClearDue.ForeColor = System.Drawing.Color.DarkRed;
            this.btnClearDue.Location = new System.Drawing.Point(826, 180);
            this.btnClearDue.Name = "btnClearDue";
            this.btnClearDue.Size = new System.Drawing.Size(21, 37);
            this.btnClearDue.TabIndex = 209;
            this.btnClearDue.Text = "X";
            this.btnClearDue.UseVisualStyleBackColor = true;
            // 
            // txtNextDue
            // 
            this.txtNextDue.CausesValidation = false;
            this.txtNextDue.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNextDue.ForeColor = System.Drawing.Color.Black;
            this.txtNextDue.Location = new System.Drawing.Point(694, 180);
            this.txtNextDue.Name = "txtNextDue";
            this.txtNextDue.Size = new System.Drawing.Size(131, 37);
            this.txtNextDue.TabIndex = 207;
            // 
            // cbxPaymentType
            // 
            this.cbxPaymentType.CausesValidation = false;
            this.cbxPaymentType.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.tblStudentsBindingSource, "PaymentType", true));
            this.cbxPaymentType.DataSource = this.tblStudentsBindingSource;
            this.cbxPaymentType.DisplayMember = "PaymentTypeID";
            this.cbxPaymentType.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxPaymentType.FormattingEnabled = true;
            this.cbxPaymentType.Location = new System.Drawing.Point(620, 140);
            this.cbxPaymentType.Name = "cbxPaymentType";
            this.cbxPaymentType.Size = new System.Drawing.Size(205, 38);
            this.cbxPaymentType.TabIndex = 206;
            this.cbxPaymentType.ValueMember = "PaymentTypeID";
            // 
            // txtIDTest
            // 
            this.txtIDTest.Location = new System.Drawing.Point(-11, 106);
            this.txtIDTest.Name = "txtIDTest";
            this.txtIDTest.Size = new System.Drawing.Size(79, 20);
            this.txtIDTest.TabIndex = 82;
            // 
            // cbxDojo
            // 
            this.cbxDojo.DisplayMember = "dojoID";
            this.cbxDojo.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxDojo.FormattingEnabled = true;
            this.cbxDojo.Location = new System.Drawing.Point(620, 72);
            this.cbxDojo.Name = "cbxDojo";
            this.cbxDojo.Size = new System.Drawing.Size(205, 38);
            this.cbxDojo.TabIndex = 81;
            this.cbxDojo.ValueMember = "dojoID";
            // 
            // emergency1PhoneTextBox
            // 
            this.emergency1PhoneTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Emergency1Phone", true));
            this.emergency1PhoneTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emergency1PhoneTextBox.ForeColor = System.Drawing.Color.Black;
            this.emergency1PhoneTextBox.Location = new System.Drawing.Point(526, 395);
            this.emergency1PhoneTextBox.Name = "emergency1PhoneTextBox";
            this.emergency1PhoneTextBox.Size = new System.Drawing.Size(308, 37);
            this.emergency1PhoneTextBox.TabIndex = 19;
            // 
            // emergency1TextBox
            // 
            this.emergency1TextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Emergency1", true));
            this.emergency1TextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emergency1TextBox.ForeColor = System.Drawing.Color.Black;
            this.emergency1TextBox.Location = new System.Drawing.Point(161, 395);
            this.emergency1TextBox.Name = "emergency1TextBox";
            this.emergency1TextBox.Size = new System.Drawing.Size(358, 37);
            this.emergency1TextBox.TabIndex = 18;
            // 
            // parentsTextBox
            // 
            this.parentsTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Parents", true));
            this.parentsTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.parentsTextBox.ForeColor = System.Drawing.Color.Black;
            this.parentsTextBox.Location = new System.Drawing.Point(161, 72);
            this.parentsTextBox.Name = "parentsTextBox";
            this.parentsTextBox.Size = new System.Drawing.Size(442, 37);
            this.parentsTextBox.TabIndex = 3;
            // 
            // cbxStatus
            // 
            this.cbxStatus.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Status", true));
            this.cbxStatus.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxStatus.FormattingEnabled = true;
            this.cbxStatus.Items.AddRange(new object[] {
            "Active",
            "Inactive"});
            this.cbxStatus.Location = new System.Drawing.Point(669, 23);
            this.cbxStatus.Name = "cbxStatus";
            this.cbxStatus.Size = new System.Drawing.Size(156, 38);
            this.cbxStatus.TabIndex = 2;
            // 
            // cbxStudentType
            // 
            this.cbxStudentType.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.tblStudentsBindingSource, "Type", true));
            this.cbxStudentType.DisplayMember = "typeDesc";
            this.cbxStudentType.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxStudentType.FormattingEnabled = true;
            this.cbxStudentType.Location = new System.Drawing.Point(161, 115);
            this.cbxStudentType.Name = "cbxStudentType";
            this.cbxStudentType.Size = new System.Drawing.Size(442, 38);
            this.cbxStudentType.TabIndex = 4;
            this.cbxStudentType.ValueMember = "TypeID";
            // 
            // textBox1
            // 
            this.textBox1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Comments", true));
            this.textBox1.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(161, 522);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(674, 37);
            this.textBox1.TabIndex = 23;
            // 
            // comboBox1
            // 
            this.comboBox1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Gender", true));
            this.comboBox1.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.ForeColor = System.Drawing.Color.Black;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "M",
            "F"});
            this.comboBox1.Location = new System.Drawing.Point(552, 244);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(50, 38);
            this.comboBox1.TabIndex = 11;
            // 
            // monthlyDuesTextBox
            // 
            this.monthlyDuesTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.monthlyDuesTextBox.Location = new System.Drawing.Point(694, 218);
            this.monthlyDuesTextBox.Name = "monthlyDuesTextBox";
            this.monthlyDuesTextBox.Size = new System.Drawing.Size(131, 37);
            this.monthlyDuesTextBox.TabIndex = 5;
            // 
            // studentIDTextBox
            // 
            this.studentIDTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "StudentID", true));
            this.studentIDTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentIDTextBox.Location = new System.Drawing.Point(9, 24);
            this.studentIDTextBox.Name = "studentIDTextBox";
            this.studentIDTextBox.ReadOnly = true;
            this.studentIDTextBox.Size = new System.Drawing.Size(79, 37);
            this.studentIDTextBox.TabIndex = 18;
            // 
            // lastnameTextBox
            // 
            this.lastnameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Lastname", true));
            this.lastnameTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lastnameTextBox.Location = new System.Drawing.Point(364, 24);
            this.lastnameTextBox.Name = "lastnameTextBox";
            this.lastnameTextBox.Size = new System.Drawing.Size(299, 37);
            this.lastnameTextBox.TabIndex = 1;
            // 
            // cellphoneTextBox
            // 
            this.cellphoneTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Cellphone", true));
            this.cellphoneTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cellphoneTextBox.ForeColor = System.Drawing.Color.Black;
            this.cellphoneTextBox.Location = new System.Drawing.Point(634, 288);
            this.cellphoneTextBox.Name = "cellphoneTextBox";
            this.cellphoneTextBox.Size = new System.Drawing.Size(200, 37);
            this.cellphoneTextBox.TabIndex = 14;
            // 
            // firstnameTextBox
            // 
            this.firstnameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Firstname", true));
            this.firstnameTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.firstnameTextBox.Location = new System.Drawing.Point(101, 24);
            this.firstnameTextBox.Name = "firstnameTextBox";
            this.firstnameTextBox.Size = new System.Drawing.Size(252, 37);
            this.firstnameTextBox.TabIndex = 0;
            // 
            // workphoneTextBox
            // 
            this.workphoneTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Workphone", true));
            this.workphoneTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.workphoneTextBox.ForeColor = System.Drawing.Color.Black;
            this.workphoneTextBox.Location = new System.Drawing.Point(391, 288);
            this.workphoneTextBox.Name = "workphoneTextBox";
            this.workphoneTextBox.Size = new System.Drawing.Size(237, 37);
            this.workphoneTextBox.TabIndex = 13;
            // 
            // dateStartTextBox
            // 
            this.dateStartTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "DateStart", true));
            this.dateStartTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateStartTextBox.ForeColor = System.Drawing.Color.Black;
            this.dateStartTextBox.Location = new System.Drawing.Point(477, 333);
            this.dateStartTextBox.Name = "dateStartTextBox";
            this.dateStartTextBox.Size = new System.Drawing.Size(151, 37);
            this.dateStartTextBox.TabIndex = 16;
            // 
            // emergency2TextBox
            // 
            this.emergency2TextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Emergency2", true));
            this.emergency2TextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emergency2TextBox.ForeColor = System.Drawing.Color.Black;
            this.emergency2TextBox.Location = new System.Drawing.Point(160, 438);
            this.emergency2TextBox.Name = "emergency2TextBox";
            this.emergency2TextBox.Size = new System.Drawing.Size(358, 37);
            this.emergency2TextBox.TabIndex = 20;
            // 
            // emergency2PhoneTextBox
            // 
            this.emergency2PhoneTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Emergency2Phone", true));
            this.emergency2PhoneTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emergency2PhoneTextBox.ForeColor = System.Drawing.Color.Black;
            this.emergency2PhoneTextBox.Location = new System.Drawing.Point(527, 438);
            this.emergency2PhoneTextBox.Name = "emergency2PhoneTextBox";
            this.emergency2PhoneTextBox.Size = new System.Drawing.Size(307, 37);
            this.emergency2PhoneTextBox.TabIndex = 21;
            // 
            // emailTextBox
            // 
            this.emailTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "email", true));
            this.emailTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailTextBox.Location = new System.Drawing.Point(161, 481);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(674, 37);
            this.emailTextBox.TabIndex = 22;
            // 
            // homePhoneTextBox
            // 
            this.homePhoneTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "HomePhone", true));
            this.homePhoneTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homePhoneTextBox.ForeColor = System.Drawing.Color.Black;
            this.homePhoneTextBox.Location = new System.Drawing.Point(160, 288);
            this.homePhoneTextBox.Name = "homePhoneTextBox";
            this.homePhoneTextBox.Size = new System.Drawing.Size(223, 37);
            this.homePhoneTextBox.TabIndex = 12;
            // 
            // birthdateTextBox
            // 
            this.birthdateTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Birthdate", true));
            this.birthdateTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.birthdateTextBox.ForeColor = System.Drawing.Color.Black;
            this.birthdateTextBox.Location = new System.Drawing.Point(161, 331);
            this.birthdateTextBox.Name = "birthdateTextBox";
            this.birthdateTextBox.Size = new System.Drawing.Size(176, 37);
            this.birthdateTextBox.TabIndex = 15;
            // 
            // cityTextBox
            // 
            this.cityTextBox.AutoCompleteCustomSource.AddRange(new string[] {
            "Gallatin",
            "Lebanon",
            "Mt. Juliet",
            "Murfreesboro",
            "Hendersonville",
            "Portland",
            "Cottontown"});
            this.cityTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cityTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.cityTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "City", true));
            this.cityTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cityTextBox.ForeColor = System.Drawing.Color.Black;
            this.cityTextBox.Location = new System.Drawing.Point(160, 245);
            this.cityTextBox.Name = "cityTextBox";
            this.cityTextBox.Size = new System.Drawing.Size(209, 37);
            this.cityTextBox.TabIndex = 8;
            // 
            // stateTextBox
            // 
            this.stateTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.stateTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.HistoryList;
            this.stateTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "State", true));
            this.stateTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stateTextBox.ForeColor = System.Drawing.Color.Black;
            this.stateTextBox.Location = new System.Drawing.Point(373, 245);
            this.stateTextBox.Name = "stateTextBox";
            this.stateTextBox.Size = new System.Drawing.Size(57, 37);
            this.stateTextBox.TabIndex = 9;
            // 
            // zipTextBox
            // 
            this.zipTextBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.zipTextBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.HistoryList;
            this.zipTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Zip", true));
            this.zipTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zipTextBox.ForeColor = System.Drawing.Color.Black;
            this.zipTextBox.Location = new System.Drawing.Point(438, 245);
            this.zipTextBox.Name = "zipTextBox";
            this.zipTextBox.Size = new System.Drawing.Size(108, 37);
            this.zipTextBox.TabIndex = 10;
            // 
            // address1TextBox
            // 
            this.address1TextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Address1", true));
            this.address1TextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address1TextBox.ForeColor = System.Drawing.Color.Black;
            this.address1TextBox.Location = new System.Drawing.Point(161, 159);
            this.address1TextBox.Name = "address1TextBox";
            this.address1TextBox.Size = new System.Drawing.Size(442, 37);
            this.address1TextBox.TabIndex = 6;
            // 
            // familyLinkTextBox
            // 
            this.familyLinkTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "FamilyLink", true));
            this.familyLinkTextBox.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.familyLinkTextBox.Location = new System.Drawing.Point(772, 333);
            this.familyLinkTextBox.Name = "familyLinkTextBox";
            this.familyLinkTextBox.Size = new System.Drawing.Size(62, 34);
            this.familyLinkTextBox.TabIndex = 17;
            // 
            // address2TextBox
            // 
            this.address2TextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "Address2", true));
            this.address2TextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.address2TextBox.ForeColor = System.Drawing.Color.Black;
            this.address2TextBox.Location = new System.Drawing.Point(161, 202);
            this.address2TextBox.Name = "address2TextBox";
            this.address2TextBox.Size = new System.Drawing.Size(442, 37);
            this.address2TextBox.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(533, 559);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 16);
            this.label6.TabIndex = 204;
            this.label6.Text = "Last Updated:";
            // 
            // txtLastUpdated
            // 
            this.txtLastUpdated.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.txtLastUpdated.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLastUpdated.Font = new System.Drawing.Font("Comic Sans MS", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastUpdated.Location = new System.Drawing.Point(622, 559);
            this.txtLastUpdated.Name = "txtLastUpdated";
            this.txtLastUpdated.Size = new System.Drawing.Size(212, 15);
            this.txtLastUpdated.TabIndex = 203;
            // 
            // dgStudentSelector
            // 
            this.dgStudentSelector.AllowUserToAddRows = false;
            this.dgStudentSelector.AllowUserToDeleteRows = false;
            this.dgStudentSelector.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Comic Sans MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgStudentSelector.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle13;
            this.dgStudentSelector.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgStudentSelector.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.fullName,
            this.studentID});
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgStudentSelector.DefaultCellStyle = dataGridViewCellStyle14;
            this.dgStudentSelector.EnableHeadersVisualStyles = false;
            this.dgStudentSelector.Location = new System.Drawing.Point(1332, 126);
            this.dgStudentSelector.Name = "dgStudentSelector";
            this.dgStudentSelector.ReadOnly = true;
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle15.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle15.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle15.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle15.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle15.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgStudentSelector.RowHeadersDefaultCellStyle = dataGridViewCellStyle15;
            this.dgStudentSelector.RowHeadersVisible = false;
            this.dgStudentSelector.RowHeadersWidth = 10;
            this.dgStudentSelector.RowTemplate.Height = 25;
            this.dgStudentSelector.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgStudentSelector.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgStudentSelector.Size = new System.Drawing.Size(186, 478);
            this.dgStudentSelector.TabIndex = 122;
            this.dgStudentSelector.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgStudentSelector_RowEnter);
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Comic Sans MS", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnPrint.Image = global::DojoSidekick.Properties.Resources.printer_32;
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrint.Location = new System.Drawing.Point(779, 594);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(82, 66);
            this.btnPrint.TabIndex = 214;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnDelete.Image = global::DojoSidekick.Properties.Resources.Delete_h_32;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnDelete.Location = new System.Drawing.Point(521, 594);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(75, 65);
            this.btnDelete.TabIndex = 212;
            this.btnDelete.Text = "Del";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Image = global::DojoSidekick.Properties.Resources.Save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSave.Location = new System.Drawing.Point(690, 594);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(82, 66);
            this.btnSave.TabIndex = 211;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnAddNew
            // 
            this.btnAddNew.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnAddNew.FlatAppearance.BorderSize = 2;
            this.btnAddNew.Image = global::DojoSidekick.Properties.Resources.Add_32;
            this.btnAddNew.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddNew.Location = new System.Drawing.Point(603, 594);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(80, 66);
            this.btnAddNew.TabIndex = 209;
            this.btnAddNew.Text = "New";
            this.btnAddNew.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddNew.UseVisualStyleBackColor = true;
            // 
            // btnPrev
            // 
            this.btnPrev.Image = global::DojoSidekick.Properties.Resources.Back_32;
            this.btnPrev.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrev.Location = new System.Drawing.Point(334, 594);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(82, 66);
            this.btnPrev.TabIndex = 210;
            this.btnPrev.Text = "Prev";
            this.btnPrev.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrev.UseVisualStyleBackColor = true;
            // 
            // btnNext
            // 
            this.btnNext.Image = global::DojoSidekick.Properties.Resources.Forward_32;
            this.btnNext.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnNext.Location = new System.Drawing.Point(421, 594);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(82, 66);
            this.btnNext.TabIndex = 208;
            this.btnNext.Text = "Next";
            this.btnNext.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnNext.UseVisualStyleBackColor = true;
            // 
            // rbFilterInactive
            // 
            this.rbFilterInactive.AutoSize = true;
            this.rbFilterInactive.Location = new System.Drawing.Point(75, 11);
            this.rbFilterInactive.Name = "rbFilterInactive";
            this.rbFilterInactive.Size = new System.Drawing.Size(76, 22);
            this.rbFilterInactive.TabIndex = 1;
            this.rbFilterInactive.TabStop = true;
            this.rbFilterInactive.Text = "Inactive";
            this.rbFilterInactive.UseVisualStyleBackColor = true;
            this.rbFilterInactive.CheckedChanged += new System.EventHandler(this.rbFilterInactive_CheckedChanged);
            // 
            // rbFilterActive
            // 
            this.rbFilterActive.AutoSize = true;
            this.rbFilterActive.Location = new System.Drawing.Point(6, 11);
            this.rbFilterActive.Name = "rbFilterActive";
            this.rbFilterActive.Size = new System.Drawing.Size(64, 22);
            this.rbFilterActive.TabIndex = 1;
            this.rbFilterActive.TabStop = true;
            this.rbFilterActive.Text = "Active";
            this.rbFilterActive.UseVisualStyleBackColor = true;
            this.rbFilterActive.CheckedChanged += new System.EventHandler(this.rbFilterActive_CheckedChanged);
            // 
            // gbxActiveFilter
            // 
            this.gbxActiveFilter.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.gbxActiveFilter.Controls.Add(this.rbFilterInactive);
            this.gbxActiveFilter.Controls.Add(this.rbFilterActive);
            this.gbxActiveFilter.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxActiveFilter.Location = new System.Drawing.Point(1332, 94);
            this.gbxActiveFilter.Name = "gbxActiveFilter";
            this.gbxActiveFilter.Size = new System.Drawing.Size(177, 42);
            this.gbxActiveFilter.TabIndex = 213;
            this.gbxActiveFilter.TabStop = false;
            // 
            // studentSelectorBindingSource
            // 
            this.studentSelectorBindingSource.DataMember = "tblstudents";
            this.studentSelectorBindingSource.DataSource = this.dojoSideKickData;
            // 
            // dtLastPromotion
            // 
            this.dtLastPromotion.CalendarFont = new System.Drawing.Font("Comic Sans MS", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtLastPromotion.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right;
            this.dtLastPromotion.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold);
            this.dtLastPromotion.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtLastPromotion.Location = new System.Drawing.Point(1005, 52);
            this.dtLastPromotion.Name = "dtLastPromotion";
            this.dtLastPromotion.Size = new System.Drawing.Size(126, 30);
            this.dtLastPromotion.TabIndex = 223;
            // 
            // btnToday
            // 
            this.btnToday.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToday.Location = new System.Drawing.Point(1138, 51);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(113, 30);
            this.btnToday.TabIndex = 222;
            this.btnToday.Text = "<Today";
            this.btnToday.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.Control;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.Location = new System.Drawing.Point(1422, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(87, 76);
            this.btnClose.TabIndex = 221;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // txtTimeSince
            // 
            this.txtTimeSince.BackColor = System.Drawing.SystemColors.Control;
            this.txtTimeSince.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimeSince.Location = new System.Drawing.Point(1005, 83);
            this.txtTimeSince.Name = "txtTimeSince";
            this.txtTimeSince.Size = new System.Drawing.Size(246, 30);
            this.txtTimeSince.TabIndex = 219;
            // 
            // ddlCurrentRank
            // 
            this.ddlCurrentRank.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.tblStudentsBindingSource, "CurrentRank", true));
            this.ddlCurrentRank.DisplayMember = "kyuRank";
            this.ddlCurrentRank.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlCurrentRank.FormattingEnabled = true;
            this.ddlCurrentRank.Location = new System.Drawing.Point(1005, 20);
            this.ddlCurrentRank.Name = "ddlCurrentRank";
            this.ddlCurrentRank.Size = new System.Drawing.Size(126, 31);
            this.ddlCurrentRank.TabIndex = 215;
            this.ddlCurrentRank.ValueMember = "kyuRank";
            // 
            // txtCurrentRank_Text
            // 
            this.txtCurrentRank_Text.BackColor = System.Drawing.Color.White;
            this.txtCurrentRank_Text.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "CurrentRank_Text", true));
            this.txtCurrentRank_Text.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCurrentRank_Text.Location = new System.Drawing.Point(1137, 20);
            this.txtCurrentRank_Text.Name = "txtCurrentRank_Text";
            this.txtCurrentRank_Text.Size = new System.Drawing.Size(114, 30);
            this.txtCurrentRank_Text.TabIndex = 216;
            // 
            // lblSince
            // 
            lblSince.AutoSize = true;
            lblSince.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lblSince.Location = new System.Drawing.Point(871, 86);
            lblSince.Name = "lblSince";
            lblSince.Size = new System.Drawing.Size(137, 23);
            lblSince.TabIndex = 220;
            lblSince.Text = "Instruction Hrs:";
            // 
            // currentRankLabel
            // 
            currentRankLabel.AutoSize = true;
            currentRankLabel.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            currentRankLabel.Location = new System.Drawing.Point(889, 23);
            currentRankLabel.Name = "currentRankLabel";
            currentRankLabel.Size = new System.Drawing.Size(119, 23);
            currentRankLabel.TabIndex = 217;
            currentRankLabel.Text = "Current Rank:";
            // 
            // lastPromotionLabel
            // 
            lastPromotionLabel.AutoSize = true;
            lastPromotionLabel.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lastPromotionLabel.Location = new System.Drawing.Point(877, 54);
            lastPromotionLabel.Name = "lastPromotionLabel";
            lastPromotionLabel.Size = new System.Drawing.Size(131, 23);
            lastPromotionLabel.TabIndex = 218;
            lastPromotionLabel.Text = "Last Promotion:";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.panel3.Controls.Add(this._8thKyu);
            this.panel3.Controls.Add(this.btnClearRankBox);
            this.panel3.Controls.Add(this.btnRefreshRank);
            this.panel3.Controls.Add(_8danLabel1);
            this.panel3.Controls.Add(this._7thKyu);
            this.panel3.Controls.Add(this._6thKyu);
            this.panel3.Controls.Add(this._5thKyu);
            this.panel3.Controls.Add(_7kyuLabel1);
            this.panel3.Controls.Add(_6kyuLabel1);
            this.panel3.Controls.Add(_5kyuLabel1);
            this.panel3.Controls.Add(this._4thKyu);
            this.panel3.Controls.Add(_4kyuLabel1);
            this.panel3.Controls.Add(this._2ndDan);
            this.panel3.Controls.Add(_2danLabel1);
            this.panel3.Controls.Add(this._3rdDan);
            this.panel3.Controls.Add(_7danLabel1);
            this.panel3.Controls.Add(_1kyuLabel1);
            this.panel3.Controls.Add(this._8thDan);
            this.panel3.Controls.Add(_2kyuLabel1);
            this.panel3.Controls.Add(_3danLabel1);
            this.panel3.Controls.Add(_3kyuLabel1);
            this.panel3.Controls.Add(_6danLabel1);
            this.panel3.Controls.Add(this._4thDan);
            this.panel3.Controls.Add(_1danLabel1);
            this.panel3.Controls.Add(_4danLabel1);
            this.panel3.Controls.Add(this._1stDan);
            this.panel3.Controls.Add(this._7thDan);
            this.panel3.Controls.Add(this._5thDan);
            this.panel3.Controls.Add(_8kyuLabel);
            this.panel3.Controls.Add(_5danLabel1);
            this.panel3.Controls.Add(this._6thDan);
            this.panel3.Controls.Add(this._3rdKyu);
            this.panel3.Controls.Add(this._2ndKyu);
            this.panel3.Controls.Add(this._1stKyu);
            this.panel3.Controls.Add(this.txtSelectedRank);
            this.panel3.Location = new System.Drawing.Point(875, 126);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(451, 268);
            this.panel3.TabIndex = 224;
            // 
            // _8thKyu
            // 
            this._8thKyu.CausesValidation = false;
            this._8thKyu.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "kyu8", true));
            this._8thKyu.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._8thKyu.Location = new System.Drawing.Point(131, 4);
            this._8thKyu.Name = "_8thKyu";
            this._8thKyu.Size = new System.Drawing.Size(95, 26);
            this._8thKyu.TabIndex = 211;
            this._8thKyu.Text = "2016-12-12";
            this._8thKyu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnClearRankBox
            // 
            this.btnClearRankBox.Font = new System.Drawing.Font("Arial Narrow", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearRankBox.ForeColor = System.Drawing.Color.DarkRed;
            this.btnClearRankBox.Location = new System.Drawing.Point(327, 225);
            this.btnClearRankBox.Name = "btnClearRankBox";
            this.btnClearRankBox.Size = new System.Drawing.Size(95, 29);
            this.btnClearRankBox.TabIndex = 209;
            this.btnClearRankBox.Text = "Clear Shodan";
            this.btnClearRankBox.UseVisualStyleBackColor = true;
            // 
            // btnRefreshRank
            // 
            this.btnRefreshRank.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshRank.Location = new System.Drawing.Point(124, 225);
            this.btnRefreshRank.Name = "btnRefreshRank";
            this.btnRefreshRank.Size = new System.Drawing.Size(102, 30);
            this.btnRefreshRank.TabIndex = 210;
            this.btnRefreshRank.Text = "Refresh Rank";
            this.btnRefreshRank.UseVisualStyleBackColor = true;
            // 
            // _8danLabel1
            // 
            _8danLabel1.AutoSize = true;
            _8danLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _8danLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _8danLabel1.Location = new System.Drawing.Point(231, 196);
            _8danLabel1.Name = "_8danLabel1";
            _8danLabel1.Size = new System.Drawing.Size(92, 19);
            _8danLabel1.TabIndex = 188;
            _8danLabel1.Text = "HachiDan (8)";
            // 
            // _7thKyu
            // 
            this._7thKyu.CausesValidation = false;
            this._7thKyu.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "kyu7", true));
            this._7thKyu.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._7thKyu.Location = new System.Drawing.Point(131, 31);
            this._7thKyu.Name = "_7thKyu";
            this._7thKyu.Size = new System.Drawing.Size(95, 26);
            this._7thKyu.TabIndex = 4;
            this._7thKyu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _6thKyu
            // 
            this._6thKyu.CausesValidation = false;
            this._6thKyu.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._6thKyu.Location = new System.Drawing.Point(131, 58);
            this._6thKyu.Name = "_6thKyu";
            this._6thKyu.Size = new System.Drawing.Size(95, 26);
            this._6thKyu.TabIndex = 5;
            this._6thKyu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _5thKyu
            // 
            this._5thKyu.CausesValidation = false;
            this._5thKyu.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "kyu5", true));
            this._5thKyu.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._5thKyu.Location = new System.Drawing.Point(131, 85);
            this._5thKyu.Name = "_5thKyu";
            this._5thKyu.Size = new System.Drawing.Size(95, 26);
            this._5thKyu.TabIndex = 6;
            this._5thKyu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _7kyuLabel1
            // 
            _7kyuLabel1.AutoSize = true;
            _7kyuLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _7kyuLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _7kyuLabel1.Location = new System.Drawing.Point(36, 34);
            _7kyuLabel1.Name = "_7kyuLabel1";
            _7kyuLabel1.Size = new System.Drawing.Size(93, 19);
            _7kyuLabel1.TabIndex = 174;
            _7kyuLabel1.Text = "Yellow (7kyu)";
            // 
            // _6kyuLabel1
            // 
            _6kyuLabel1.AutoSize = true;
            _6kyuLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _6kyuLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _6kyuLabel1.Location = new System.Drawing.Point(31, 61);
            _6kyuLabel1.Name = "_6kyuLabel1";
            _6kyuLabel1.Size = new System.Drawing.Size(98, 19);
            _6kyuLabel1.TabIndex = 175;
            _6kyuLabel1.Text = "Orange (6kyu)";
            // 
            // _5kyuLabel1
            // 
            _5kyuLabel1.AutoSize = true;
            _5kyuLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _5kyuLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _5kyuLabel1.Location = new System.Drawing.Point(39, 88);
            _5kyuLabel1.Name = "_5kyuLabel1";
            _5kyuLabel1.Size = new System.Drawing.Size(90, 19);
            _5kyuLabel1.TabIndex = 176;
            _5kyuLabel1.Text = "Green (5kyu)";
            // 
            // _4thKyu
            // 
            this._4thKyu.CausesValidation = false;
            this._4thKyu.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "kyu4", true));
            this._4thKyu.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._4thKyu.Location = new System.Drawing.Point(131, 112);
            this._4thKyu.Name = "_4thKyu";
            this._4thKyu.Size = new System.Drawing.Size(95, 26);
            this._4thKyu.TabIndex = 7;
            this._4thKyu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _4kyuLabel1
            // 
            _4kyuLabel1.AutoSize = true;
            _4kyuLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _4kyuLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _4kyuLabel1.Location = new System.Drawing.Point(49, 115);
            _4kyuLabel1.Name = "_4kyuLabel1";
            _4kyuLabel1.Size = new System.Drawing.Size(80, 19);
            _4kyuLabel1.TabIndex = 177;
            _4kyuLabel1.Text = "Blue (4kyu)";
            // 
            // _2ndDan
            // 
            this._2ndDan.CausesValidation = false;
            this._2ndDan.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._2ndDan.Location = new System.Drawing.Point(327, 31);
            this._2ndDan.Name = "_2ndDan";
            this._2ndDan.Size = new System.Drawing.Size(95, 26);
            this._2ndDan.TabIndex = 12;
            this._2ndDan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _2danLabel1
            // 
            _2danLabel1.AutoSize = true;
            _2danLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _2danLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _2danLabel1.Location = new System.Drawing.Point(252, 34);
            _2danLabel1.Name = "_2danLabel1";
            _2danLabel1.Size = new System.Drawing.Size(71, 19);
            _2danLabel1.TabIndex = 182;
            _2danLabel1.Text = "NiDan (2)";
            // 
            // _3rdDan
            // 
            this._3rdDan.CausesValidation = false;
            this._3rdDan.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._3rdDan.Location = new System.Drawing.Point(327, 58);
            this._3rdDan.Name = "_3rdDan";
            this._3rdDan.Size = new System.Drawing.Size(95, 26);
            this._3rdDan.TabIndex = 13;
            this._3rdDan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _7danLabel1
            // 
            _7danLabel1.AutoSize = true;
            _7danLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _7danLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _7danLabel1.Location = new System.Drawing.Point(227, 169);
            _7danLabel1.Name = "_7danLabel1";
            _7danLabel1.Size = new System.Drawing.Size(96, 19);
            _7danLabel1.TabIndex = 187;
            _7danLabel1.Text = "ShichiDan (7)";
            // 
            // _1kyuLabel1
            // 
            _1kyuLabel1.AutoSize = true;
            _1kyuLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _1kyuLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _1kyuLabel1.Location = new System.Drawing.Point(38, 196);
            _1kyuLabel1.Name = "_1kyuLabel1";
            _1kyuLabel1.Size = new System.Drawing.Size(91, 19);
            _1kyuLabel1.TabIndex = 180;
            _1kyuLabel1.Text = "Brown (1kyu)";
            // 
            // _8thDan
            // 
            this._8thDan.CausesValidation = false;
            this._8thDan.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._8thDan.Location = new System.Drawing.Point(327, 193);
            this._8thDan.Name = "_8thDan";
            this._8thDan.Size = new System.Drawing.Size(95, 26);
            this._8thDan.TabIndex = 18;
            this._8thDan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _2kyuLabel1
            // 
            _2kyuLabel1.AutoSize = true;
            _2kyuLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _2kyuLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _2kyuLabel1.Location = new System.Drawing.Point(38, 169);
            _2kyuLabel1.Name = "_2kyuLabel1";
            _2kyuLabel1.Size = new System.Drawing.Size(91, 19);
            _2kyuLabel1.TabIndex = 179;
            _2kyuLabel1.Text = "Brown (2kyu)";
            // 
            // _3danLabel1
            // 
            _3danLabel1.AutoSize = true;
            _3danLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _3danLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _3danLabel1.Location = new System.Drawing.Point(244, 61);
            _3danLabel1.Name = "_3danLabel1";
            _3danLabel1.Size = new System.Drawing.Size(79, 19);
            _3danLabel1.TabIndex = 183;
            _3danLabel1.Text = "SanDan (3)";
            // 
            // _3kyuLabel1
            // 
            _3kyuLabel1.AutoSize = true;
            _3kyuLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _3kyuLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _3kyuLabel1.Location = new System.Drawing.Point(38, 142);
            _3kyuLabel1.Name = "_3kyuLabel1";
            _3kyuLabel1.Size = new System.Drawing.Size(91, 19);
            _3kyuLabel1.TabIndex = 178;
            _3kyuLabel1.Text = "Brown (3kyu)";
            // 
            // _6danLabel1
            // 
            _6danLabel1.AutoSize = true;
            _6danLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _6danLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _6danLabel1.Location = new System.Drawing.Point(238, 142);
            _6danLabel1.Name = "_6danLabel1";
            _6danLabel1.Size = new System.Drawing.Size(85, 19);
            _6danLabel1.TabIndex = 186;
            _6danLabel1.Text = "RokuDan (6)";
            // 
            // _4thDan
            // 
            this._4thDan.CausesValidation = false;
            this._4thDan.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._4thDan.Location = new System.Drawing.Point(327, 85);
            this._4thDan.Name = "_4thDan";
            this._4thDan.Size = new System.Drawing.Size(95, 26);
            this._4thDan.TabIndex = 14;
            this._4thDan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _1danLabel1
            // 
            _1danLabel1.AutoSize = true;
            _1danLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _1danLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _1danLabel1.Location = new System.Drawing.Point(243, 6);
            _1danLabel1.Name = "_1danLabel1";
            _1danLabel1.Size = new System.Drawing.Size(80, 19);
            _1danLabel1.TabIndex = 181;
            _1danLabel1.Text = "ShoDan (1)";
            // 
            // _4danLabel1
            // 
            _4danLabel1.AutoSize = true;
            _4danLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _4danLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _4danLabel1.Location = new System.Drawing.Point(252, 88);
            _4danLabel1.Name = "_4danLabel1";
            _4danLabel1.Size = new System.Drawing.Size(71, 19);
            _4danLabel1.TabIndex = 184;
            _4danLabel1.Text = "YoDan (4)";
            // 
            // _1stDan
            // 
            this._1stDan.CausesValidation = false;
            this._1stDan.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._1stDan.Location = new System.Drawing.Point(327, 4);
            this._1stDan.Name = "_1stDan";
            this._1stDan.Size = new System.Drawing.Size(95, 26);
            this._1stDan.TabIndex = 11;
            this._1stDan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _7thDan
            // 
            this._7thDan.CausesValidation = false;
            this._7thDan.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._7thDan.Location = new System.Drawing.Point(327, 166);
            this._7thDan.Name = "_7thDan";
            this._7thDan.Size = new System.Drawing.Size(95, 26);
            this._7thDan.TabIndex = 17;
            this._7thDan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _5thDan
            // 
            this._5thDan.CausesValidation = false;
            this._5thDan.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._5thDan.Location = new System.Drawing.Point(327, 112);
            this._5thDan.Name = "_5thDan";
            this._5thDan.Size = new System.Drawing.Size(95, 26);
            this._5thDan.TabIndex = 15;
            this._5thDan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _8kyuLabel
            // 
            _8kyuLabel.AutoSize = true;
            _8kyuLabel.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _8kyuLabel.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _8kyuLabel.Location = new System.Drawing.Point(36, 6);
            _8kyuLabel.Name = "_8kyuLabel";
            _8kyuLabel.Size = new System.Drawing.Size(93, 19);
            _8kyuLabel.TabIndex = 173;
            _8kyuLabel.Text = "White (8kyu)";
            // 
            // _5danLabel1
            // 
            _5danLabel1.AutoSize = true;
            _5danLabel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            _5danLabel1.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            _5danLabel1.Location = new System.Drawing.Point(251, 115);
            _5danLabel1.Name = "_5danLabel1";
            _5danLabel1.Size = new System.Drawing.Size(72, 19);
            _5danLabel1.TabIndex = 185;
            _5danLabel1.Text = "GoDan (5)";
            // 
            // _6thDan
            // 
            this._6thDan.CausesValidation = false;
            this._6thDan.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._6thDan.Location = new System.Drawing.Point(327, 139);
            this._6thDan.Name = "_6thDan";
            this._6thDan.Size = new System.Drawing.Size(95, 26);
            this._6thDan.TabIndex = 16;
            this._6thDan.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _3rdKyu
            // 
            this._3rdKyu.CausesValidation = false;
            this._3rdKyu.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "kyu3", true));
            this._3rdKyu.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._3rdKyu.Location = new System.Drawing.Point(131, 139);
            this._3rdKyu.Name = "_3rdKyu";
            this._3rdKyu.Size = new System.Drawing.Size(95, 26);
            this._3rdKyu.TabIndex = 8;
            this._3rdKyu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _2ndKyu
            // 
            this._2ndKyu.CausesValidation = false;
            this._2ndKyu.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "kyu2", true));
            this._2ndKyu.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._2ndKyu.Location = new System.Drawing.Point(131, 166);
            this._2ndKyu.Name = "_2ndKyu";
            this._2ndKyu.Size = new System.Drawing.Size(95, 26);
            this._2ndKyu.TabIndex = 9;
            this._2ndKyu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // _1stKyu
            // 
            this._1stKyu.CausesValidation = false;
            this._1stKyu.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.tblStudentsBindingSource, "kyu1", true));
            this._1stKyu.Font = new System.Drawing.Font("Comic Sans MS", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._1stKyu.Location = new System.Drawing.Point(131, 193);
            this._1stKyu.Name = "_1stKyu";
            this._1stKyu.Size = new System.Drawing.Size(95, 26);
            this._1stKyu.TabIndex = 10;
            this._1stKyu.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtSelectedRank
            // 
            this.txtSelectedRank.Location = new System.Drawing.Point(4, 222);
            this.txtSelectedRank.Name = "txtSelectedRank";
            this.txtSelectedRank.Size = new System.Drawing.Size(95, 20);
            this.txtSelectedRank.TabIndex = 210;
            this.txtSelectedRank.Visible = false;
            // 
            // fullName
            // 
            this.fullName.DataPropertyName = "FullName";
            this.fullName.HeaderText = "FullName";
            this.fullName.Name = "fullName";
            this.fullName.ReadOnly = true;
            this.fullName.Width = 200;
            // 
            // studentID
            // 
            this.studentID.DataPropertyName = "studentID";
            this.studentID.HeaderText = "studentID";
            this.studentID.Name = "studentID";
            this.studentID.ReadOnly = true;
            this.studentID.Visible = false;
            // 
            // frmStudents2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1521, 686);
            this.Controls.Add(this.dgStudentSelector);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.dtLastPromotion);
            this.Controls.Add(this.btnToday);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtTimeSince);
            this.Controls.Add(this.ddlCurrentRank);
            this.Controls.Add(this.txtCurrentRank_Text);
            this.Controls.Add(lblSince);
            this.Controls.Add(currentRankLabel);
            this.Controls.Add(lastPromotionLabel);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnAddNew);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.gbxActiveFilter);
            this.Controls.Add(this.panel1);
            this.Name = "frmStudents2";
            this.Text = "Modify Students";
            this.Load += new System.EventHandler(this.frmStudents2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSideKickData)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgStudentSelector)).EndInit();
            this.gbxActiveFilter.ResumeLayout(false);
            this.gbxActiveFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentSelectorBindingSource)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource tblStudentsBindingSource;
        private DojoSideKickData dojoSideKickData;
        private DojoSideKickDataTableAdapters.tblstudentsTableAdapter tblstudentsTableAdapter;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnClearDue;
        private System.Windows.Forms.TextBox txtNextDue;
        private System.Windows.Forms.ComboBox cbxPaymentType;
        private System.Windows.Forms.TextBox txtIDTest;
        private System.Windows.Forms.ComboBox cbxDojo;
        private System.Windows.Forms.TextBox emergency1PhoneTextBox;
        private System.Windows.Forms.TextBox emergency1TextBox;
        private System.Windows.Forms.TextBox parentsTextBox;
        private System.Windows.Forms.ComboBox cbxStatus;
        private System.Windows.Forms.ComboBox cbxStudentType;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.TextBox monthlyDuesTextBox;
        private System.Windows.Forms.TextBox studentIDTextBox;
        private System.Windows.Forms.TextBox lastnameTextBox;
        private System.Windows.Forms.TextBox cellphoneTextBox;
        private System.Windows.Forms.TextBox firstnameTextBox;
        private System.Windows.Forms.TextBox workphoneTextBox;
        private System.Windows.Forms.TextBox dateStartTextBox;
        private System.Windows.Forms.TextBox emergency2TextBox;
        private System.Windows.Forms.TextBox emergency2PhoneTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox homePhoneTextBox;
        private System.Windows.Forms.TextBox birthdateTextBox;
        private System.Windows.Forms.TextBox cityTextBox;
        private System.Windows.Forms.TextBox stateTextBox;
        private System.Windows.Forms.TextBox zipTextBox;
        private System.Windows.Forms.TextBox address1TextBox;
        private System.Windows.Forms.TextBox familyLinkTextBox;
        private System.Windows.Forms.TextBox address2TextBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtLastUpdated;
        private System.Windows.Forms.DataGridView dgStudentSelector;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnAddNew;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.RadioButton rbFilterInactive;
        private System.Windows.Forms.RadioButton rbFilterActive;
        private System.Windows.Forms.GroupBox gbxActiveFilter;
        private System.Windows.Forms.BindingSource studentSelectorBindingSource;
        private System.Windows.Forms.DateTimePicker dtLastPromotion;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox txtTimeSince;
        private System.Windows.Forms.ComboBox ddlCurrentRank;
        private System.Windows.Forms.TextBox txtCurrentRank_Text;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox _8thKyu;
        private System.Windows.Forms.Button btnClearRankBox;
        private System.Windows.Forms.Button btnRefreshRank;
        private System.Windows.Forms.TextBox _7thKyu;
        private System.Windows.Forms.TextBox _6thKyu;
        private System.Windows.Forms.TextBox _5thKyu;
        private System.Windows.Forms.TextBox _4thKyu;
        private System.Windows.Forms.TextBox _2ndDan;
        private System.Windows.Forms.TextBox _3rdDan;
        private System.Windows.Forms.TextBox _8thDan;
        private System.Windows.Forms.TextBox _4thDan;
        private System.Windows.Forms.TextBox _1stDan;
        private System.Windows.Forms.TextBox _7thDan;
        private System.Windows.Forms.TextBox _5thDan;
        private System.Windows.Forms.TextBox _6thDan;
        private System.Windows.Forms.TextBox _3rdKyu;
        private System.Windows.Forms.TextBox _2ndKyu;
        private System.Windows.Forms.TextBox _1stKyu;
        private System.Windows.Forms.TextBox txtSelectedRank;
        private System.Windows.Forms.DataGridViewTextBoxColumn fullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentID;
    }
}