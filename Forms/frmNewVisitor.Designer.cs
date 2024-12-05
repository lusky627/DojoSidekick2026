namespace DojoSidekick
{
    partial class frmNewVisitor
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
            System.Windows.Forms.Label lastnameLabel;
            System.Windows.Forms.Label firstnameLabel;
            System.Windows.Forms.Label emailLabel;
            System.Windows.Forms.Label homePhoneLabel;
            System.Windows.Forms.Label label1;
            this.cbxDojo = new System.Windows.Forms.ComboBox();
            this.tblDojosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DojoSidekickData = new DojoSidekick.DojoSidekickData();
            this.lastnameTextBox = new System.Windows.Forms.TextBox();
            this.firstnameTextBox = new System.Windows.Forms.TextBox();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.homePhoneTextBox = new System.Windows.Forms.TextBox();
            this.btnAddVisitor = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnNewDojo = new System.Windows.Forms.Button();
            this.tblDojosTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblDojosTableAdapter();
            this.tableAdapterManager = new DojoSidekick.DojoSidekickDataTableAdapters.TableAdapterManager();
            lastnameLabel = new System.Windows.Forms.Label();
            firstnameLabel = new System.Windows.Forms.Label();
            emailLabel = new System.Windows.Forms.Label();
            homePhoneLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tblDojosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).BeginInit();
            this.SuspendLayout();
            // 
            // lastnameLabel
            // 
            lastnameLabel.AutoSize = true;
            lastnameLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            lastnameLabel.ForeColor = System.Drawing.Color.Black;
            lastnameLabel.Location = new System.Drawing.Point(564, 56);
            lastnameLabel.Name = "lastnameLabel";
            lastnameLabel.Size = new System.Drawing.Size(117, 30);
            lastnameLabel.TabIndex = 33;
            lastnameLabel.Text = "Lastname:";
            // 
            // firstnameLabel
            // 
            firstnameLabel.AutoSize = true;
            firstnameLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            firstnameLabel.ForeColor = System.Drawing.Color.Black;
            firstnameLabel.Location = new System.Drawing.Point(293, 56);
            firstnameLabel.Name = "firstnameLabel";
            firstnameLabel.Size = new System.Drawing.Size(122, 30);
            firstnameLabel.TabIndex = 35;
            firstnameLabel.Text = "Firstname:";
            // 
            // emailLabel
            // 
            emailLabel.AutoSize = true;
            emailLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            emailLabel.ForeColor = System.Drawing.Color.Black;
            emailLabel.Location = new System.Drawing.Point(136, 295);
            emailLabel.Name = "emailLabel";
            emailLabel.Size = new System.Drawing.Size(75, 30);
            emailLabel.TabIndex = 66;
            emailLabel.Text = "Email:";
            emailLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // homePhoneLabel
            // 
            homePhoneLabel.AutoSize = true;
            homePhoneLabel.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            homePhoneLabel.ForeColor = System.Drawing.Color.Black;
            homePhoneLabel.Location = new System.Drawing.Point(136, 217);
            homePhoneLabel.Name = "homePhoneLabel";
            homePhoneLabel.Size = new System.Drawing.Size(79, 30);
            homePhoneLabel.TabIndex = 67;
            homePhoneLabel.Text = "Phone:";
            homePhoneLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            label1.ForeColor = System.Drawing.Color.Black;
            label1.Location = new System.Drawing.Point(144, 153);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(67, 30);
            label1.TabIndex = 69;
            label1.Text = "Dojo:";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cbxDojo
            // 
            this.cbxDojo.DataSource = this.tblDojosBindingSource;
            this.cbxDojo.DisplayMember = "dojoName";
            this.cbxDojo.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxDojo.FormattingEnabled = true;
            this.cbxDojo.Location = new System.Drawing.Point(228, 150);
            this.cbxDojo.Name = "cbxDojo";
            this.cbxDojo.Size = new System.Drawing.Size(376, 38);
            this.cbxDojo.TabIndex = 29;
            this.cbxDojo.ValueMember = "dojoID";
            // 
            // tblDojosBindingSource
            // 
            this.tblDojosBindingSource.DataMember = "tblDojos";
            this.tblDojosBindingSource.DataSource = this.DojoSidekickData;
            // 
            // DojoSidekickData
            // 
            this.DojoSidekickData.DataSetName = "DojoSideKickData";
            this.DojoSidekickData.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // lastnameTextBox
            // 
            this.lastnameTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lastnameTextBox.Location = new System.Drawing.Point(491, 89);
            this.lastnameTextBox.Name = "lastnameTextBox";
            this.lastnameTextBox.Size = new System.Drawing.Size(299, 37);
            this.lastnameTextBox.TabIndex = 28;
            // 
            // firstnameTextBox
            // 
            this.firstnameTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.firstnameTextBox.Location = new System.Drawing.Point(228, 89);
            this.firstnameTextBox.Name = "firstnameTextBox";
            this.firstnameTextBox.Size = new System.Drawing.Size(252, 37);
            this.firstnameTextBox.TabIndex = 27;
            // 
            // emailTextBox
            // 
            this.emailTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailTextBox.Location = new System.Drawing.Point(228, 292);
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(608, 37);
            this.emailTextBox.TabIndex = 34;
            // 
            // homePhoneTextBox
            // 
            this.homePhoneTextBox.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homePhoneTextBox.ForeColor = System.Drawing.Color.Black;
            this.homePhoneTextBox.Location = new System.Drawing.Point(228, 214);
            this.homePhoneTextBox.Name = "homePhoneTextBox";
            this.homePhoneTextBox.Size = new System.Drawing.Size(206, 37);
            this.homePhoneTextBox.TabIndex = 31;
            // 
            // btnAddVisitor
            // 
            this.btnAddVisitor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddVisitor.Image = global::DojoSidekick.Properties.Resources.Add_h;
            this.btnAddVisitor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnAddVisitor.Location = new System.Drawing.Point(359, 358);
            this.btnAddVisitor.Name = "btnAddVisitor";
            this.btnAddVisitor.Size = new System.Drawing.Size(86, 88);
            this.btnAddVisitor.TabIndex = 70;
            this.btnAddVisitor.Text = "Add Visitor";
            this.btnAddVisitor.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAddVisitor.UseVisualStyleBackColor = true;
            this.btnAddVisitor.Click += new System.EventHandler(this.btnAddVisitor_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.Image = global::DojoSidekick.Properties.Resources.Delete_h;
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnCancel.Location = new System.Drawing.Point(582, 358);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(86, 88);
            this.btnCancel.TabIndex = 71;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnNewDojo
            // 
            this.btnNewDojo.Image = global::DojoSidekick.Properties.Resources.add_16x16;
            this.btnNewDojo.Location = new System.Drawing.Point(610, 150);
            this.btnNewDojo.Name = "btnNewDojo";
            this.btnNewDojo.Size = new System.Drawing.Size(46, 38);
            this.btnNewDojo.TabIndex = 212;
            this.btnNewDojo.UseVisualStyleBackColor = true;
            this.btnNewDojo.Click += new System.EventHandler(this.btnNewDojo_Click);
            // 
            // tblDojosTableAdapter
            // 
            this.tblDojosTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.tblClassSetupTableAdapter = null;
            this.tableAdapterManager.tblDojosTableAdapter = this.tblDojosTableAdapter;
            this.tableAdapterManager.tblEventCodesTableAdapter = null;
            this.tableAdapterManager.tblEventsTableAdapter = null;
            this.tableAdapterManager.tblMemberTypesTableAdapter = null;
            this.tableAdapterManager.tblPaymentTypesTableAdapter = null;
            this.tableAdapterManager.tblRankTableAdapter = null;
            this.tableAdapterManager.tblStudentsByRankTableAdapter = null;
            this.tableAdapterManager.tblstudentsTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = DojoSidekick.DojoSidekickDataTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // frmNewVisitor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(975, 466);
            this.Controls.Add(this.btnNewDojo);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnAddVisitor);
            this.Controls.Add(label1);
            this.Controls.Add(homePhoneLabel);
            this.Controls.Add(emailLabel);
            this.Controls.Add(this.cbxDojo);
            this.Controls.Add(this.lastnameTextBox);
            this.Controls.Add(lastnameLabel);
            this.Controls.Add(this.firstnameTextBox);
            this.Controls.Add(this.emailTextBox);
            this.Controls.Add(this.homePhoneTextBox);
            this.Controls.Add(firstnameLabel);
            this.Name = "frmNewVisitor";
            this.Text = "Enter New Visitor";
            this.Load += new System.EventHandler(this.frmNewVisitor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tblDojosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DojoSidekickData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbxDojo;
        private System.Windows.Forms.TextBox lastnameTextBox;
        private System.Windows.Forms.TextBox firstnameTextBox;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.TextBox homePhoneTextBox;

        private System.Windows.Forms.Button btnAddVisitor;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnNewDojo;
        private DojoSidekickData DojoSidekickData;
        private System.Windows.Forms.BindingSource tblDojosBindingSource;
        private DojoSidekickDataTableAdapters.tblDojosTableAdapter tblDojosTableAdapter;
        private DojoSidekickDataTableAdapters.TableAdapterManager tableAdapterManager;
        //private dbLebanonDojoDataSetTableAdapters.tbldojosTableAdapter tbldojosTableAdapter;
    }
}