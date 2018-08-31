namespace RB_EA_LPSGen
{
    partial class CheckDatabaseLayout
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
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.bStart = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.rbReportNotUsedElements = new System.Windows.Forms.CheckBox();
            this.rbReportConnectors = new System.Windows.Forms.CheckBox();
            this.rbRemoveConnectors = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.rbPath = new System.Windows.Forms.TextBox();
            this.rbReportDiagrams = new System.Windows.Forms.CheckBox();
            this.rbDeleteNotUsedElements = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // bStart
            // 
            this.bStart.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bStart.Location = new System.Drawing.Point(104, 209);
            this.bStart.Name = "bStart";
            this.bStart.Size = new System.Drawing.Size(75, 23);
            this.bStart.TabIndex = 10;
            this.bStart.Text = "Start";
            this.bStart.UseVisualStyleBackColor = true;
            // 
            // bCancel
            // 
            this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bCancel.Location = new System.Drawing.Point(217, 209);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 11;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            // 
            // rbReportNotUsedElements
            // 
            this.rbReportNotUsedElements.AutoSize = true;
            this.rbReportNotUsedElements.Checked = true;
            this.rbReportNotUsedElements.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rbReportNotUsedElements.Location = new System.Drawing.Point(20, 99);
            this.rbReportNotUsedElements.Name = "rbReportNotUsedElements";
            this.rbReportNotUsedElements.Size = new System.Drawing.Size(151, 17);
            this.rbReportNotUsedElements.TabIndex = 23;
            this.rbReportNotUsedElements.Text = "Report not used  Elements";
            this.rbReportNotUsedElements.UseVisualStyleBackColor = true;
            // 
            // rbReportConnectors
            // 
            this.rbReportConnectors.AutoSize = true;
            this.rbReportConnectors.Checked = true;
            this.rbReportConnectors.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rbReportConnectors.Location = new System.Drawing.Point(20, 151);
            this.rbReportConnectors.Name = "rbReportConnectors";
            this.rbReportConnectors.Size = new System.Drawing.Size(159, 17);
            this.rbReportConnectors.TabIndex = 24;
            this.rbReportConnectors.Text = "Report not used Connectors";
            this.rbReportConnectors.UseVisualStyleBackColor = true;
            // 
            // rbRemoveConnectors
            // 
            this.rbRemoveConnectors.AutoSize = true;
            this.rbRemoveConnectors.Checked = true;
            this.rbRemoveConnectors.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rbRemoveConnectors.Location = new System.Drawing.Point(52, 174);
            this.rbRemoveConnectors.Name = "rbRemoveConnectors";
            this.rbRemoveConnectors.Size = new System.Drawing.Size(158, 17);
            this.rbRemoveConnectors.TabIndex = 25;
            this.rbRemoveConnectors.Text = "Delete not used Connectors";
            this.rbRemoveConnectors.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(159, 13);
            this.label1.TabIndex = 27;
            this.label1.Text = "Check Database from Package:";
            // 
            // rbPath
            // 
            this.rbPath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rbPath.Enabled = false;
            this.rbPath.Location = new System.Drawing.Point(20, 38);
            this.rbPath.Name = "rbPath";
            this.rbPath.ReadOnly = true;
            this.rbPath.Size = new System.Drawing.Size(346, 13);
            this.rbPath.TabIndex = 26;
            // 
            // rbReportDiagrams
            // 
            this.rbReportDiagrams.AutoSize = true;
            this.rbReportDiagrams.Checked = true;
            this.rbReportDiagrams.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rbReportDiagrams.Location = new System.Drawing.Point(20, 67);
            this.rbReportDiagrams.Name = "rbReportDiagrams";
            this.rbReportDiagrams.Size = new System.Drawing.Size(151, 17);
            this.rbReportDiagrams.TabIndex = 28;
            this.rbReportDiagrams.Text = "Report Checked Diagrams";
            this.rbReportDiagrams.UseVisualStyleBackColor = true;
            // 
            // rbDeleteNotUsedElements
            // 
            this.rbDeleteNotUsedElements.AutoSize = true;
            this.rbDeleteNotUsedElements.Checked = true;
            this.rbDeleteNotUsedElements.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rbDeleteNotUsedElements.Location = new System.Drawing.Point(52, 122);
            this.rbDeleteNotUsedElements.Name = "rbDeleteNotUsedElements";
            this.rbDeleteNotUsedElements.Size = new System.Drawing.Size(329, 17);
            this.rbDeleteNotUsedElements.TabIndex = 29;
            this.rbDeleteNotUsedElements.Text = "Delete not used Elements (without Componentes and Interfaces)";
            this.rbDeleteNotUsedElements.UseVisualStyleBackColor = true;
            // 
            // CheckDatabaseLayout
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(414, 261);
            this.Controls.Add(this.rbDeleteNotUsedElements);
            this.Controls.Add(this.rbReportDiagrams);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rbPath);
            this.Controls.Add(this.rbReportNotUsedElements);
            this.Controls.Add(this.rbReportConnectors);
            this.Controls.Add(this.rbRemoveConnectors);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bStart);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CheckDatabaseLayout";
            this.Text = "Check EA Database";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button bStart;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.CheckBox rbReportNotUsedElements;
        private System.Windows.Forms.CheckBox rbReportConnectors;
        private System.Windows.Forms.CheckBox rbRemoveConnectors;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox rbPath;
        private System.Windows.Forms.CheckBox rbReportDiagrams;
        private System.Windows.Forms.CheckBox rbDeleteNotUsedElements;
    }
}