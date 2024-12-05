namespace DojoSidekick.Forms
{
    partial class frmRankAnalysis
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lastnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currentRankDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currentRankTextDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastPromotionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rankIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tblStudentsByRankBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dojoSidekickData = new DojoSidekick.DojoSidekickData();
            this.tblStudentsByRankTableAdapter = new DojoSidekick.DojoSidekickDataTableAdapters.tblStudentsByRankTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsByRankBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickData)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.lastnameDataGridViewTextBoxColumn,
            this.firstnameDataGridViewTextBoxColumn,
            this.currentRankDataGridViewTextBoxColumn,
            this.currentRankTextDataGridViewTextBoxColumn,
            this.lastPromotionDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn,
            this.rankIDDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tblStudentsByRankBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(776, 666);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellEndEdit);
            // 
            // lastnameDataGridViewTextBoxColumn
            // 
            this.lastnameDataGridViewTextBoxColumn.DataPropertyName = "Lastname";
            this.lastnameDataGridViewTextBoxColumn.HeaderText = "Lastname";
            this.lastnameDataGridViewTextBoxColumn.Name = "lastnameDataGridViewTextBoxColumn";
            // 
            // firstnameDataGridViewTextBoxColumn
            // 
            this.firstnameDataGridViewTextBoxColumn.DataPropertyName = "Firstname";
            this.firstnameDataGridViewTextBoxColumn.HeaderText = "Firstname";
            this.firstnameDataGridViewTextBoxColumn.Name = "firstnameDataGridViewTextBoxColumn";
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
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "Status";
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            // 
            // rankIDDataGridViewTextBoxColumn
            // 
            this.rankIDDataGridViewTextBoxColumn.DataPropertyName = "RankID";
            this.rankIDDataGridViewTextBoxColumn.HeaderText = "RankID";
            this.rankIDDataGridViewTextBoxColumn.Name = "rankIDDataGridViewTextBoxColumn";
            // 
            // tblStudentsByRankBindingSource
            // 
            this.tblStudentsByRankBindingSource.DataMember = "tblStudentsByRank";
            this.tblStudentsByRankBindingSource.DataSource = this.dojoSidekickData;
            // 
            // dojoSidekickData
            // 
            this.dojoSidekickData.DataSetName = "DojoSidekickData";
            this.dojoSidekickData.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tblStudentsByRankTableAdapter
            // 
            this.tblStudentsByRankTableAdapter.ClearBeforeFill = true;
            // 
            // frmRankAnalysis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 690);
            this.Controls.Add(this.dataGridView1);
            this.Name = "frmRankAnalysis";
            this.Text = "Rank Analysis";
            this.Load += new System.EventHandler(this.frmRankAnalysis_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblStudentsByRankBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dojoSidekickData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private DojoSidekickData dojoSidekickData;
        private System.Windows.Forms.BindingSource tblStudentsByRankBindingSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn firstnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn currentRankDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn currentRankTextDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastPromotionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn rankIDDataGridViewTextBoxColumn;
        private DojoSidekickDataTableAdapters.tblStudentsByRankTableAdapter tblStudentsByRankTableAdapter;
    }
}