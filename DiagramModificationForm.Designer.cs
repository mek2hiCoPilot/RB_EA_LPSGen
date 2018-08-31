namespace RB_EA_LPSGen
{
    partial class DiagramModificationForm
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
            this.tbDiagram = new System.Windows.Forms.TextBox();
            this.lDiagram = new System.Windows.Forms.Label();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.lBCol = new System.Windows.Forms.Label();
            this.lFCol = new System.Windows.Forms.Label();
            this.lLCol = new System.Windows.Forms.Label();
            this.lLWidth = new System.Windows.Forms.Label();
            this.bBCol = new System.Windows.Forms.Button();
            this.bFCol = new System.Windows.Forms.Button();
            this.bLCol = new System.Windows.Forms.Button();
            this.nLWidth = new System.Windows.Forms.NumericUpDown();
            this.bStart = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbTagEqualTo = new System.Windows.Forms.RadioButton();
            this.tbHasTag_Tag = new System.Windows.Forms.TextBox();
            this.rbHasTag = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.tbTagEqualTo_Value = new System.Windows.Forms.TextBox();
            this.tbTagEqualTo_Tag = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nLWidth)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbDiagram
            // 
            this.tbDiagram.Location = new System.Drawing.Point(104, 55);
            this.tbDiagram.Name = "tbDiagram";
            this.tbDiagram.ReadOnly = true;
            this.tbDiagram.Size = new System.Drawing.Size(168, 20);
            this.tbDiagram.TabIndex = 0;
            // 
            // lDiagram
            // 
            this.lDiagram.AutoSize = true;
            this.lDiagram.Location = new System.Drawing.Point(23, 58);
            this.lDiagram.Name = "lDiagram";
            this.lDiagram.Size = new System.Drawing.Size(49, 13);
            this.lDiagram.TabIndex = 1;
            this.lDiagram.Text = "Diagram:";
            // 
            // lBCol
            // 
            this.lBCol.AutoSize = true;
            this.lBCol.Location = new System.Drawing.Point(26, 113);
            this.lBCol.Name = "lBCol";
            this.lBCol.Size = new System.Drawing.Size(49, 13);
            this.lBCol.TabIndex = 2;
            this.lBCol.Text = "BG Color";
            // 
            // lFCol
            // 
            this.lFCol.AutoSize = true;
            this.lFCol.Location = new System.Drawing.Point(23, 142);
            this.lFCol.Name = "lFCol";
            this.lFCol.Size = new System.Drawing.Size(55, 13);
            this.lFCol.TabIndex = 3;
            this.lFCol.Text = "Font Color";
            // 
            // lLCol
            // 
            this.lLCol.AutoSize = true;
            this.lLCol.Location = new System.Drawing.Point(23, 169);
            this.lLCol.Name = "lLCol";
            this.lLCol.Size = new System.Drawing.Size(54, 13);
            this.lLCol.TabIndex = 4;
            this.lLCol.Text = "Line Color";
            // 
            // lLWidth
            // 
            this.lLWidth.AutoSize = true;
            this.lLWidth.Location = new System.Drawing.Point(23, 195);
            this.lLWidth.Name = "lLWidth";
            this.lLWidth.Size = new System.Drawing.Size(58, 13);
            this.lLWidth.TabIndex = 5;
            this.lLWidth.Text = "Line Width";
            // 
            // bBCol
            // 
            this.bBCol.Location = new System.Drawing.Point(223, 108);
            this.bBCol.Name = "bBCol";
            this.bBCol.Size = new System.Drawing.Size(37, 23);
            this.bBCol.TabIndex = 6;
            this.bBCol.UseVisualStyleBackColor = true;
            this.bBCol.Click += new System.EventHandler(this.bBCol_Click);
            // 
            // bFCol
            // 
            this.bFCol.Location = new System.Drawing.Point(223, 137);
            this.bFCol.Name = "bFCol";
            this.bFCol.Size = new System.Drawing.Size(37, 23);
            this.bFCol.TabIndex = 7;
            this.bFCol.UseVisualStyleBackColor = true;
            this.bFCol.Click += new System.EventHandler(this.bFCol_Click);
            // 
            // bLCol
            // 
            this.bLCol.Location = new System.Drawing.Point(223, 164);
            this.bLCol.Name = "bLCol";
            this.bLCol.Size = new System.Drawing.Size(37, 23);
            this.bLCol.TabIndex = 8;
            this.bLCol.UseVisualStyleBackColor = true;
            this.bLCol.Click += new System.EventHandler(this.bLCol_Click);
            // 
            // nLWidth
            // 
            this.nLWidth.Location = new System.Drawing.Point(223, 193);
            this.nLWidth.Name = "nLWidth";
            this.nLWidth.Size = new System.Drawing.Size(37, 20);
            this.nLWidth.TabIndex = 9;
            // 
            // bStart
            // 
            this.bStart.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bStart.Location = new System.Drawing.Point(40, 426);
            this.bStart.Name = "bStart";
            this.bStart.Size = new System.Drawing.Size(75, 23);
            this.bStart.TabIndex = 10;
            this.bStart.Text = "Start";
            this.bStart.UseVisualStyleBackColor = true;
            // 
            // bCancel
            // 
            this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bCancel.Location = new System.Drawing.Point(153, 425);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 11;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(12, 81);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(260, 147);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Style";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbTagEqualTo);
            this.groupBox2.Controls.Add(this.tbHasTag_Tag);
            this.groupBox2.Controls.Add(this.rbHasTag);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.tbTagEqualTo_Value);
            this.groupBox2.Controls.Add(this.tbTagEqualTo_Tag);
            this.groupBox2.Location = new System.Drawing.Point(12, 234);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(260, 185);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Rule";
            // 
            // rbTagEqualTo
            // 
            this.rbTagEqualTo.AutoSize = true;
            this.rbTagEqualTo.Location = new System.Drawing.Point(17, 55);
            this.rbTagEqualTo.Name = "rbTagEqualTo";
            this.rbTagEqualTo.Size = new System.Drawing.Size(53, 17);
            this.rbTagEqualTo.TabIndex = 7;
            this.rbTagEqualTo.Text = "If Tag";
            this.rbTagEqualTo.UseVisualStyleBackColor = true;
            this.rbTagEqualTo.CheckedChanged += new System.EventHandler(this.rbTagEqualTo_CheckedChanged);
            // 
            // tbHasTag_Tag
            // 
            this.tbHasTag_Tag.Location = new System.Drawing.Point(148, 29);
            this.tbHasTag_Tag.Name = "tbHasTag_Tag";
            this.tbHasTag_Tag.Size = new System.Drawing.Size(100, 20);
            this.tbHasTag_Tag.TabIndex = 6;
            // 
            // rbHasTag
            // 
            this.rbHasTag.AutoSize = true;
            this.rbHasTag.Checked = true;
            this.rbHasTag.Location = new System.Drawing.Point(17, 30);
            this.rbHasTag.Name = "rbHasTag";
            this.rbHasTag.Size = new System.Drawing.Size(66, 17);
            this.rbHasTag.TabIndex = 5;
            this.rbHasTag.TabStop = true;
            this.rbHasTag.Text = "Has Tag";
            this.rbHasTag.UseVisualStyleBackColor = true;
            this.rbHasTag.CheckedChanged += new System.EventHandler(this.rbHasTag_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(35, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "is equal to";
            // 
            // tbTagEqualTo_Value
            // 
            this.tbTagEqualTo_Value.Enabled = false;
            this.tbTagEqualTo_Value.Location = new System.Drawing.Point(106, 81);
            this.tbTagEqualTo_Value.Name = "tbTagEqualTo_Value";
            this.tbTagEqualTo_Value.Size = new System.Drawing.Size(142, 20);
            this.tbTagEqualTo_Value.TabIndex = 2;
            // 
            // tbTagEqualTo_Tag
            // 
            this.tbTagEqualTo_Tag.Enabled = false;
            this.tbTagEqualTo_Tag.Location = new System.Drawing.Point(106, 55);
            this.tbTagEqualTo_Tag.Name = "tbTagEqualTo_Tag";
            this.tbTagEqualTo_Tag.Size = new System.Drawing.Size(142, 20);
            this.tbTagEqualTo_Tag.TabIndex = 1;
            // 
            // DiagramModificationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 460);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bStart);
            this.Controls.Add(this.nLWidth);
            this.Controls.Add(this.bLCol);
            this.Controls.Add(this.bFCol);
            this.Controls.Add(this.bBCol);
            this.Controls.Add(this.lLWidth);
            this.Controls.Add(this.lLCol);
            this.Controls.Add(this.lFCol);
            this.Controls.Add(this.lBCol);
            this.Controls.Add(this.lDiagram);
            this.Controls.Add(this.tbDiagram);
            this.Controls.Add(this.groupBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DiagramModificationForm";
            this.Text = "Diagram Modifications";
            ((System.ComponentModel.ISupportInitialize)(this.nLWidth)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbDiagram;
        private System.Windows.Forms.Label lDiagram;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Label lBCol;
        private System.Windows.Forms.Label lFCol;
        private System.Windows.Forms.Label lLCol;
        private System.Windows.Forms.Label lLWidth;
        private System.Windows.Forms.Button bBCol;
        private System.Windows.Forms.Button bFCol;
        private System.Windows.Forms.Button bLCol;
        private System.Windows.Forms.NumericUpDown nLWidth;
        private System.Windows.Forms.Button bStart;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbTagEqualTo_Value;
        private System.Windows.Forms.TextBox tbTagEqualTo_Tag;
        private System.Windows.Forms.RadioButton rbHasTag;
        private System.Windows.Forms.RadioButton rbTagEqualTo;
        private System.Windows.Forms.TextBox tbHasTag_Tag;
    }
}