namespace DojoSidekick
{
    partial class frmManageVisitors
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgVisitors = new System.Windows.Forms.DataGridView();
            this.VisitorStudentIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.VisitorFullNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.comboBox4 = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAddGroup = new System.Windows.Forms.Button();
            this.btnAddThisVisitor = new System.Windows.Forms.Button();
            this.btnNewVisitor = new System.Windows.Forms.Button();
            this.btnRemoveGroup = new System.Windows.Forms.Button();
            this.btnRemovePerson = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgVisitors)).BeginInit();
            this.SuspendLayout();
            // 
            // dgVisitors
            // 
            this.dgVisitors.AllowUserToAddRows = false;
            this.dgVisitors.AllowUserToDeleteRows = false;
            this.dgVisitors.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Comic Sans MS", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgVisitors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgVisitors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.VisitorStudentIDColumn,
            this.VisitorFullNameColumn});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgVisitors.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgVisitors.Location = new System.Drawing.Point(12, 62);
            this.dgVisitors.Name = "dgVisitors";
            this.dgVisitors.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Comic Sans MS", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgVisitors.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgVisitors.RowHeadersVisible = false;
            this.dgVisitors.RowHeadersWidth = 10;
            this.dgVisitors.RowTemplate.Height = 25;
            this.dgVisitors.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgVisitors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgVisitors.Size = new System.Drawing.Size(406, 681);
            this.dgVisitors.TabIndex = 142;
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
            this.VisitorFullNameColumn.Width = 400;
            // 
            // comboBox4
            // 
            this.comboBox4.DisplayMember = "dojoName";
            this.comboBox4.Font = new System.Drawing.Font("Comic Sans MS", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox4.FormattingEnabled = true;
            this.comboBox4.Location = new System.Drawing.Point(161, 12);
            this.comboBox4.Name = "comboBox4";
            this.comboBox4.Size = new System.Drawing.Size(257, 38);
            this.comboBox4.TabIndex = 143;
            this.comboBox4.ValueMember = "dojoID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 25);
            this.label1.TabIndex = 144;
            this.label1.Text = "Select Group:";
            // 
            // btnAddGroup
            // 
            this.btnAddGroup.Location = new System.Drawing.Point(448, 62);
            this.btnAddGroup.Name = "btnAddGroup";
            this.btnAddGroup.Size = new System.Drawing.Size(75, 74);
            this.btnAddGroup.TabIndex = 145;
            this.btnAddGroup.Text = "Add Group";
            this.btnAddGroup.UseVisualStyleBackColor = true;
            // 
            // btnAddThisVisitor
            // 
            this.btnAddThisVisitor.Location = new System.Drawing.Point(448, 172);
            this.btnAddThisVisitor.Name = "btnAddThisVisitor";
            this.btnAddThisVisitor.Size = new System.Drawing.Size(75, 74);
            this.btnAddThisVisitor.TabIndex = 145;
            this.btnAddThisVisitor.Text = "Add Person";
            this.btnAddThisVisitor.UseVisualStyleBackColor = true;
            // 
            // btnNewVisitor
            // 
            this.btnNewVisitor.Location = new System.Drawing.Point(448, 282);
            this.btnNewVisitor.Name = "btnNewVisitor";
            this.btnNewVisitor.Size = new System.Drawing.Size(75, 74);
            this.btnNewVisitor.TabIndex = 145;
            this.btnNewVisitor.Text = "New Visitor";
            this.btnNewVisitor.UseVisualStyleBackColor = true;
            // 
            // btnRemoveGroup
            // 
            this.btnRemoveGroup.Location = new System.Drawing.Point(566, 62);
            this.btnRemoveGroup.Name = "btnRemoveGroup";
            this.btnRemoveGroup.Size = new System.Drawing.Size(75, 74);
            this.btnRemoveGroup.TabIndex = 145;
            this.btnRemoveGroup.Text = "Remove Group";
            this.btnRemoveGroup.UseVisualStyleBackColor = true;
            // 
            // btnRemovePerson
            // 
            this.btnRemovePerson.Location = new System.Drawing.Point(566, 172);
            this.btnRemovePerson.Name = "btnRemovePerson";
            this.btnRemovePerson.Size = new System.Drawing.Size(75, 74);
            this.btnRemovePerson.TabIndex = 145;
            this.btnRemovePerson.Text = "Remove Person";
            this.btnRemovePerson.UseVisualStyleBackColor = true;
            // 
            // frmManageVisitors
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(773, 755);
            this.Controls.Add(this.btnNewVisitor);
            this.Controls.Add(this.btnRemovePerson);
            this.Controls.Add(this.btnAddThisVisitor);
            this.Controls.Add(this.btnRemoveGroup);
            this.Controls.Add(this.btnAddGroup);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox4);
            this.Controls.Add(this.dgVisitors);
            this.Name = "frmManageVisitors";
            this.Text = "Manage Visitors";
            this.Load += new System.EventHandler(this.frmActivateVisitor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgVisitors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgVisitors;
        private System.Windows.Forms.DataGridViewTextBoxColumn VisitorStudentIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn VisitorFullNameColumn;
        private System.Windows.Forms.ComboBox comboBox4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddGroup;
        private System.Windows.Forms.Button btnAddThisVisitor;
        private System.Windows.Forms.Button btnNewVisitor;
        private System.Windows.Forms.Button btnRemoveGroup;
        private System.Windows.Forms.Button btnRemovePerson;
    }
}