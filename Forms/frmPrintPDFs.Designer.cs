namespace DojoSidekick
{
    partial class frmPrintPDFs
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
            this.btnClose = new System.Windows.Forms.Button();
            this.lbFiles = new System.Windows.Forms.ListBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.txtFileLocation = new System.Windows.Forms.TextBox();
            this.btnSelectFolder = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.lblDefaultPrinter = new System.Windows.Forms.Label();
            this.gbReaderProgram = new System.Windows.Forms.GroupBox();
            this.rbAdobeReader = new System.Windows.Forms.RadioButton();
            this.rbFoxitReader = new System.Windows.Forms.RadioButton();
            this.btnViewPDF = new System.Windows.Forms.Button();
            this.gbReaderProgram.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.SystemColors.Control;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DojoSidekick.Properties.Resources.Close___48x48;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.Location = new System.Drawing.Point(959, 26);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(87, 76);
            this.btnClose.TabIndex = 202;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lbFiles
            // 
            this.lbFiles.Font = new System.Drawing.Font("Arial", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFiles.FormattingEnabled = true;
            this.lbFiles.ItemHeight = 38;
            this.lbFiles.Location = new System.Drawing.Point(12, 70);
            this.lbFiles.Name = "lbFiles";
            this.lbFiles.Size = new System.Drawing.Size(899, 688);
            this.lbFiles.TabIndex = 203;
            this.lbFiles.SelectedValueChanged += new System.EventHandler(this.lbFiles_SelectedValueChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog";
            // 
            // txtFileLocation
            // 
            this.txtFileLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFileLocation.Location = new System.Drawing.Point(12, 26);
            this.txtFileLocation.Name = "txtFileLocation";
            this.txtFileLocation.Size = new System.Drawing.Size(845, 38);
            this.txtFileLocation.TabIndex = 204;
            // 
            // btnSelectFolder
            // 
            this.btnSelectFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSelectFolder.Location = new System.Drawing.Point(863, 26);
            this.btnSelectFolder.Name = "btnSelectFolder";
            this.btnSelectFolder.Size = new System.Drawing.Size(48, 38);
            this.btnSelectFolder.TabIndex = 205;
            this.btnSelectFolder.Text = "...";
            this.btnSelectFolder.UseVisualStyleBackColor = true;
            this.btnSelectFolder.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.Image = global::DojoSidekick.Properties.Resources.printer;
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPrint.Location = new System.Drawing.Point(959, 169);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(87, 81);
            this.btnPrint.TabIndex = 206;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPrint.UseVisualStyleBackColor = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // lblDefaultPrinter
            // 
            this.lblDefaultPrinter.AutoSize = true;
            this.lblDefaultPrinter.Location = new System.Drawing.Point(65, 761);
            this.lblDefaultPrinter.Name = "lblDefaultPrinter";
            this.lblDefaultPrinter.Size = new System.Drawing.Size(81, 13);
            this.lblDefaultPrinter.TabIndex = 207;
            this.lblDefaultPrinter.Text = "lblDefaultPrinter";
            // 
            // gbReaderProgram
            // 
            this.gbReaderProgram.Controls.Add(this.rbFoxitReader);
            this.gbReaderProgram.Controls.Add(this.rbAdobeReader);
            this.gbReaderProgram.Location = new System.Drawing.Point(917, 444);
            this.gbReaderProgram.Name = "gbReaderProgram";
            this.gbReaderProgram.Size = new System.Drawing.Size(167, 100);
            this.gbReaderProgram.TabIndex = 208;
            this.gbReaderProgram.TabStop = false;
            this.gbReaderProgram.Text = "Reader Program:";
            // 
            // rbAdobeReader
            // 
            this.rbAdobeReader.AutoSize = true;
            this.rbAdobeReader.Checked = true;
            this.rbAdobeReader.Location = new System.Drawing.Point(7, 20);
            this.rbAdobeReader.Name = "rbAdobeReader";
            this.rbAdobeReader.Size = new System.Drawing.Size(94, 17);
            this.rbAdobeReader.TabIndex = 0;
            this.rbAdobeReader.TabStop = true;
            this.rbAdobeReader.Text = "Adobe Reader";
            this.rbAdobeReader.UseVisualStyleBackColor = true;
            // 
            // rbFoxitReader
            // 
            this.rbFoxitReader.AutoSize = true;
            this.rbFoxitReader.Location = new System.Drawing.Point(7, 44);
            this.rbFoxitReader.Name = "rbFoxitReader";
            this.rbFoxitReader.Size = new System.Drawing.Size(85, 17);
            this.rbFoxitReader.TabIndex = 1;
            this.rbFoxitReader.Text = "Foxit Reader";
            this.rbFoxitReader.UseVisualStyleBackColor = true;
            // 
            // btnViewPDF
            // 
            this.btnViewPDF.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewPDF.Image = global::DojoSidekick.Properties.Resources.reports;
            this.btnViewPDF.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnViewPDF.Location = new System.Drawing.Point(959, 280);
            this.btnViewPDF.Name = "btnViewPDF";
            this.btnViewPDF.Size = new System.Drawing.Size(87, 81);
            this.btnViewPDF.TabIndex = 206;
            this.btnViewPDF.Text = "View";
            this.btnViewPDF.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnViewPDF.UseVisualStyleBackColor = true;
            this.btnViewPDF.Click += new System.EventHandler(this.btnViewPDF_Click);
            // 
            // frmPrintPDFs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1085, 780);
            this.Controls.Add(this.gbReaderProgram);
            this.Controls.Add(this.lblDefaultPrinter);
            this.Controls.Add(this.btnViewPDF);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnSelectFolder);
            this.Controls.Add(this.txtFileLocation);
            this.Controls.Add(this.lbFiles);
            this.Controls.Add(this.btnClose);
            this.Name = "frmPrintPDFs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Print PDF Documents";
            this.Load += new System.EventHandler(this.frmPrintPDFs_Load);
            this.gbReaderProgram.ResumeLayout(false);
            this.gbReaderProgram.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ListBox lbFiles;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.TextBox txtFileLocation;
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Label lblDefaultPrinter;
        private System.Windows.Forms.GroupBox gbReaderProgram;
        private System.Windows.Forms.RadioButton rbFoxitReader;
        private System.Windows.Forms.RadioButton rbAdobeReader;
        private System.Windows.Forms.Button btnViewPDF;
    }
}