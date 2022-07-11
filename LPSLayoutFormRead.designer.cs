namespace RB_EA_LPSGen
{
    partial class LPSLayoutFormRead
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
            this.rbDiagram = new System.Windows.Forms.TextBox();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.bStart = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbCreateByDiagram = new System.Windows.Forms.RadioButton();
            this.rbCreateByTaggedValue = new System.Windows.Forms.RadioButton();
            this.rbCreateByTaggedValue_Tag = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbColumnName = new System.Windows.Forms.CheckBox();
            this.rbColumnLPS_ID = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValueText10 = new System.Windows.Forms.TextBox();
            this.rbColumnTaggedValueText9 = new System.Windows.Forms.TextBox();
            this.rbColumnTaggedValue10 = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValue9 = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValueText8 = new System.Windows.Forms.TextBox();
            this.rbColumnTaggedValueText7 = new System.Windows.Forms.TextBox();
            this.rbColumnTaggedValueText6 = new System.Windows.Forms.TextBox();
            this.rbColumnTaggedValueText5 = new System.Windows.Forms.TextBox();
            this.rbColumnTaggedValueText4 = new System.Windows.Forms.TextBox();
            this.rbColumnTaggedValueText3 = new System.Windows.Forms.TextBox();
            this.rbColumnTaggedValueText2 = new System.Windows.Forms.TextBox();
            this.rbColumnTaggedValue8 = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValue7 = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValue6 = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValue5 = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValue4 = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValue3 = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValue2 = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValue1 = new System.Windows.Forms.CheckBox();
            this.rbColumnNotes = new System.Windows.Forms.CheckBox();
            this.rbColumnElementID = new System.Windows.Forms.CheckBox();
            this.rbColumnPath = new System.Windows.Forms.CheckBox();
            this.rbColumnNumbering = new System.Windows.Forms.CheckBox();
            this.rbColumnTaggedValueText1 = new System.Windows.Forms.TextBox();
            this.m_LPS_FilterContent = new System.Windows.Forms.TextBox();
            this.m_LPS_FilterCheckBox = new System.Windows.Forms.CheckBox();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rbDiagram
            // 
            this.rbDiagram.Location = new System.Drawing.Point(115, 45);
            this.rbDiagram.Name = "rbDiagram";
            this.rbDiagram.ReadOnly = true;
            this.rbDiagram.Size = new System.Drawing.Size(133, 20);
            this.rbDiagram.TabIndex = 0;
            // 
            // bStart
            // 
            this.bStart.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bStart.Location = new System.Drawing.Point(47, 538);
            this.bStart.Name = "bStart";
            this.bStart.Size = new System.Drawing.Size(75, 23);
            this.bStart.TabIndex = 10;
            this.bStart.Text = "Start";
            this.bStart.UseVisualStyleBackColor = true;
            // 
            // bCancel
            // 
            this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bCancel.Location = new System.Drawing.Point(155, 538);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 11;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbCreateByDiagram);
            this.groupBox2.Controls.Add(this.rbCreateByTaggedValue);
            this.groupBox2.Controls.Add(this.rbDiagram);
            this.groupBox2.Location = new System.Drawing.Point(12, 32);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(260, 78);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Read LPS to ";
            // 
            // rbCreateByDiagram
            // 
            this.rbCreateByDiagram.AutoSize = true;
            this.rbCreateByDiagram.Checked = true;
            this.rbCreateByDiagram.Location = new System.Drawing.Point(17, 45);
            this.rbCreateByDiagram.Name = "rbCreateByDiagram";
            this.rbCreateByDiagram.Size = new System.Drawing.Size(64, 17);
            this.rbCreateByDiagram.TabIndex = 7;
            this.rbCreateByDiagram.TabStop = true;
            this.rbCreateByDiagram.Text = "Diagram";
            this.rbCreateByDiagram.UseVisualStyleBackColor = true;
            // 
            // rbCreateByTaggedValue
            // 
            this.rbCreateByTaggedValue.AutoSize = true;
            this.rbCreateByTaggedValue.Checked = true;
            this.rbCreateByTaggedValue.Location = new System.Drawing.Point(17, 19);
            this.rbCreateByTaggedValue.Name = "rbCreateByTaggedValue";
            this.rbCreateByTaggedValue.Size = new System.Drawing.Size(84, 17);
            this.rbCreateByTaggedValue.TabIndex = 5;
            this.rbCreateByTaggedValue.TabStop = true;
            this.rbCreateByTaggedValue.Text = "Components";
            this.rbCreateByTaggedValue.UseVisualStyleBackColor = true;
            // 
            // rbCreateByTaggedValue_Tag
            // 
            this.rbCreateByTaggedValue_Tag.Location = new System.Drawing.Point(115, 59);
            this.rbCreateByTaggedValue_Tag.Name = "rbCreateByTaggedValue_Tag";
            this.rbCreateByTaggedValue_Tag.Size = new System.Drawing.Size(133, 20);
            this.rbCreateByTaggedValue_Tag.TabIndex = 8;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.m_LPS_FilterContent);
            this.groupBox1.Controls.Add(this.m_LPS_FilterCheckBox);
            this.groupBox1.Controls.Add(this.rbColumnName);
            this.groupBox1.Controls.Add(this.rbCreateByTaggedValue_Tag);
            this.groupBox1.Controls.Add(this.rbColumnLPS_ID);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText10);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText9);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue10);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue9);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText8);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText7);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText6);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText5);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText4);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText3);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText2);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue8);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue7);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue6);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue5);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue4);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue3);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue2);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValue1);
            this.groupBox1.Controls.Add(this.rbColumnNotes);
            this.groupBox1.Controls.Add(this.rbColumnElementID);
            this.groupBox1.Controls.Add(this.rbColumnPath);
            this.groupBox1.Controls.Add(this.rbColumnNumbering);
            this.groupBox1.Controls.Add(this.rbColumnTaggedValueText1);
            this.groupBox1.Location = new System.Drawing.Point(12, 116);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(260, 416);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "LPS columns";
            // 
            // rbColumnName
            // 
            this.rbColumnName.AutoSize = true;
            this.rbColumnName.Location = new System.Drawing.Point(16, 39);
            this.rbColumnName.Name = "rbColumnName";
            this.rbColumnName.Size = new System.Drawing.Size(54, 17);
            this.rbColumnName.TabIndex = 47;
            this.rbColumnName.Text = "Name";
            this.rbColumnName.UseVisualStyleBackColor = true;
            // 
            // rbColumnLPS_ID
            // 
            this.rbColumnLPS_ID.AutoSize = true;
            this.rbColumnLPS_ID.Location = new System.Drawing.Point(17, 62);
            this.rbColumnLPS_ID.Name = "rbColumnLPS_ID";
            this.rbColumnLPS_ID.Size = new System.Drawing.Size(76, 17);
            this.rbColumnLPS_ID.TabIndex = 46;
            this.rbColumnLPS_ID.Text = "LPS Value";
            this.rbColumnLPS_ID.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValueText10
            // 
            this.rbColumnTaggedValueText10.Location = new System.Drawing.Point(115, 384);
            this.rbColumnTaggedValueText10.Name = "rbColumnTaggedValueText10";
            this.rbColumnTaggedValueText10.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText10.TabIndex = 45;
            // 
            // rbColumnTaggedValueText9
            // 
            this.rbColumnTaggedValueText9.Location = new System.Drawing.Point(115, 361);
            this.rbColumnTaggedValueText9.Name = "rbColumnTaggedValueText9";
            this.rbColumnTaggedValueText9.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText9.TabIndex = 44;
            // 
            // rbColumnTaggedValue10
            // 
            this.rbColumnTaggedValue10.AutoSize = true;
            this.rbColumnTaggedValue10.Location = new System.Drawing.Point(16, 387);
            this.rbColumnTaggedValue10.Name = "rbColumnTaggedValue10";
            this.rbColumnTaggedValue10.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue10.TabIndex = 43;
            this.rbColumnTaggedValue10.Text = "Tagged Value";
            this.rbColumnTaggedValue10.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValue9
            // 
            this.rbColumnTaggedValue9.AutoSize = true;
            this.rbColumnTaggedValue9.Location = new System.Drawing.Point(17, 364);
            this.rbColumnTaggedValue9.Name = "rbColumnTaggedValue9";
            this.rbColumnTaggedValue9.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue9.TabIndex = 42;
            this.rbColumnTaggedValue9.Text = "Tagged Value";
            this.rbColumnTaggedValue9.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValueText8
            // 
            this.rbColumnTaggedValueText8.Location = new System.Drawing.Point(115, 338);
            this.rbColumnTaggedValueText8.Name = "rbColumnTaggedValueText8";
            this.rbColumnTaggedValueText8.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText8.TabIndex = 41;
            // 
            // rbColumnTaggedValueText7
            // 
            this.rbColumnTaggedValueText7.Location = new System.Drawing.Point(115, 315);
            this.rbColumnTaggedValueText7.Name = "rbColumnTaggedValueText7";
            this.rbColumnTaggedValueText7.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText7.TabIndex = 40;
            // 
            // rbColumnTaggedValueText6
            // 
            this.rbColumnTaggedValueText6.Location = new System.Drawing.Point(115, 292);
            this.rbColumnTaggedValueText6.Name = "rbColumnTaggedValueText6";
            this.rbColumnTaggedValueText6.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText6.TabIndex = 39;
            // 
            // rbColumnTaggedValueText5
            // 
            this.rbColumnTaggedValueText5.Location = new System.Drawing.Point(115, 269);
            this.rbColumnTaggedValueText5.Name = "rbColumnTaggedValueText5";
            this.rbColumnTaggedValueText5.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText5.TabIndex = 38;
            // 
            // rbColumnTaggedValueText4
            // 
            this.rbColumnTaggedValueText4.Location = new System.Drawing.Point(115, 246);
            this.rbColumnTaggedValueText4.Name = "rbColumnTaggedValueText4";
            this.rbColumnTaggedValueText4.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText4.TabIndex = 37;
            // 
            // rbColumnTaggedValueText3
            // 
            this.rbColumnTaggedValueText3.Location = new System.Drawing.Point(115, 224);
            this.rbColumnTaggedValueText3.Name = "rbColumnTaggedValueText3";
            this.rbColumnTaggedValueText3.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText3.TabIndex = 36;
            // 
            // rbColumnTaggedValueText2
            // 
            this.rbColumnTaggedValueText2.Location = new System.Drawing.Point(115, 200);
            this.rbColumnTaggedValueText2.Name = "rbColumnTaggedValueText2";
            this.rbColumnTaggedValueText2.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText2.TabIndex = 35;
            // 
            // rbColumnTaggedValue8
            // 
            this.rbColumnTaggedValue8.AutoSize = true;
            this.rbColumnTaggedValue8.Location = new System.Drawing.Point(17, 341);
            this.rbColumnTaggedValue8.Name = "rbColumnTaggedValue8";
            this.rbColumnTaggedValue8.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue8.TabIndex = 34;
            this.rbColumnTaggedValue8.Text = "Tagged Value";
            this.rbColumnTaggedValue8.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValue7
            // 
            this.rbColumnTaggedValue7.AutoSize = true;
            this.rbColumnTaggedValue7.Location = new System.Drawing.Point(17, 318);
            this.rbColumnTaggedValue7.Name = "rbColumnTaggedValue7";
            this.rbColumnTaggedValue7.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue7.TabIndex = 33;
            this.rbColumnTaggedValue7.Text = "Tagged Value";
            this.rbColumnTaggedValue7.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValue6
            // 
            this.rbColumnTaggedValue6.AutoSize = true;
            this.rbColumnTaggedValue6.Location = new System.Drawing.Point(17, 295);
            this.rbColumnTaggedValue6.Name = "rbColumnTaggedValue6";
            this.rbColumnTaggedValue6.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue6.TabIndex = 32;
            this.rbColumnTaggedValue6.Text = "Tagged Value";
            this.rbColumnTaggedValue6.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValue5
            // 
            this.rbColumnTaggedValue5.AutoSize = true;
            this.rbColumnTaggedValue5.Location = new System.Drawing.Point(17, 272);
            this.rbColumnTaggedValue5.Name = "rbColumnTaggedValue5";
            this.rbColumnTaggedValue5.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue5.TabIndex = 31;
            this.rbColumnTaggedValue5.Text = "Tagged Value";
            this.rbColumnTaggedValue5.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValue4
            // 
            this.rbColumnTaggedValue4.AutoSize = true;
            this.rbColumnTaggedValue4.Location = new System.Drawing.Point(17, 249);
            this.rbColumnTaggedValue4.Name = "rbColumnTaggedValue4";
            this.rbColumnTaggedValue4.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue4.TabIndex = 30;
            this.rbColumnTaggedValue4.Text = "Tagged Value";
            this.rbColumnTaggedValue4.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValue3
            // 
            this.rbColumnTaggedValue3.AutoSize = true;
            this.rbColumnTaggedValue3.Location = new System.Drawing.Point(17, 226);
            this.rbColumnTaggedValue3.Name = "rbColumnTaggedValue3";
            this.rbColumnTaggedValue3.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue3.TabIndex = 29;
            this.rbColumnTaggedValue3.Text = "Tagged Value";
            this.rbColumnTaggedValue3.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValue2
            // 
            this.rbColumnTaggedValue2.AutoSize = true;
            this.rbColumnTaggedValue2.Location = new System.Drawing.Point(17, 203);
            this.rbColumnTaggedValue2.Name = "rbColumnTaggedValue2";
            this.rbColumnTaggedValue2.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue2.TabIndex = 28;
            this.rbColumnTaggedValue2.Text = "Tagged Value";
            this.rbColumnTaggedValue2.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValue1
            // 
            this.rbColumnTaggedValue1.AutoSize = true;
            this.rbColumnTaggedValue1.Location = new System.Drawing.Point(17, 180);
            this.rbColumnTaggedValue1.Name = "rbColumnTaggedValue1";
            this.rbColumnTaggedValue1.Size = new System.Drawing.Size(93, 17);
            this.rbColumnTaggedValue1.TabIndex = 27;
            this.rbColumnTaggedValue1.Text = "Tagged Value";
            this.rbColumnTaggedValue1.UseVisualStyleBackColor = true;
            // 
            // rbColumnNotes
            // 
            this.rbColumnNotes.AutoSize = true;
            this.rbColumnNotes.Location = new System.Drawing.Point(17, 157);
            this.rbColumnNotes.Name = "rbColumnNotes";
            this.rbColumnNotes.Size = new System.Drawing.Size(54, 17);
            this.rbColumnNotes.TabIndex = 26;
            this.rbColumnNotes.Text = "Notes";
            this.rbColumnNotes.UseVisualStyleBackColor = true;
            // 
            // rbColumnElementID
            // 
            this.rbColumnElementID.AutoSize = true;
            this.rbColumnElementID.Location = new System.Drawing.Point(17, 134);
            this.rbColumnElementID.Name = "rbColumnElementID";
            this.rbColumnElementID.Size = new System.Drawing.Size(95, 17);
            this.rbColumnElementID.TabIndex = 25;
            this.rbColumnElementID.Text = "EA Element ID";
            this.rbColumnElementID.UseVisualStyleBackColor = true;
            // 
            // rbColumnPath
            // 
            this.rbColumnPath.AutoSize = true;
            this.rbColumnPath.Location = new System.Drawing.Point(17, 111);
            this.rbColumnPath.Name = "rbColumnPath";
            this.rbColumnPath.Size = new System.Drawing.Size(106, 17);
            this.rbColumnPath.TabIndex = 24;
            this.rbColumnPath.Text = "EA Element Path";
            this.rbColumnPath.UseVisualStyleBackColor = true;
            // 
            // rbColumnNumbering
            // 
            this.rbColumnNumbering.AutoSize = true;
            this.rbColumnNumbering.Location = new System.Drawing.Point(17, 19);
            this.rbColumnNumbering.Name = "rbColumnNumbering";
            this.rbColumnNumbering.Size = new System.Drawing.Size(77, 17);
            this.rbColumnNumbering.TabIndex = 23;
            this.rbColumnNumbering.Text = "Numbering";
            this.rbColumnNumbering.UseVisualStyleBackColor = true;
            // 
            // rbColumnTaggedValueText1
            // 
            this.rbColumnTaggedValueText1.Location = new System.Drawing.Point(115, 178);
            this.rbColumnTaggedValueText1.Name = "rbColumnTaggedValueText1";
            this.rbColumnTaggedValueText1.Size = new System.Drawing.Size(133, 20);
            this.rbColumnTaggedValueText1.TabIndex = 6;
            // 
            // m_LPS_FilterContent
            // 
            this.m_LPS_FilterContent.Location = new System.Drawing.Point(116, 83);
            this.m_LPS_FilterContent.Name = "m_LPS_FilterContent";
            this.m_LPS_FilterContent.Size = new System.Drawing.Size(133, 20);
            this.m_LPS_FilterContent.TabIndex = 48;
            this.m_LPS_FilterContent.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // m_LPS_FilterCheckBox
            // 
            this.m_LPS_FilterCheckBox.AutoSize = true;
            this.m_LPS_FilterCheckBox.Location = new System.Drawing.Point(18, 86);
            this.m_LPS_FilterCheckBox.Name = "m_LPS_FilterCheckBox";
            this.m_LPS_FilterCheckBox.Size = new System.Drawing.Size(71, 17);
            this.m_LPS_FilterCheckBox.TabIndex = 49;
            this.m_LPS_FilterCheckBox.Text = "LPS Filter";
            this.m_LPS_FilterCheckBox.UseVisualStyleBackColor = true;
            this.m_LPS_FilterCheckBox.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // LPSLayoutFormRead
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 569);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bStart);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LPSLayoutFormRead";
            this.Text = "Read LPS from Excel file";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox rbDiagram;
        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.Button bStart;
        private System.Windows.Forms.Button bCancel;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbCreateByTaggedValue;
        private System.Windows.Forms.RadioButton rbCreateByDiagram;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText1;
        private System.Windows.Forms.CheckBox rbColumnNumbering;
        private System.Windows.Forms.CheckBox rbColumnPath;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue1;
        private System.Windows.Forms.CheckBox rbColumnNotes;
        private System.Windows.Forms.CheckBox rbColumnElementID;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue7;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue6;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue5;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue4;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue3;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue2;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText8;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText7;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText6;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText5;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText4;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText3;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText2;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue8;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText10;
        private System.Windows.Forms.TextBox rbColumnTaggedValueText9;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue10;
        private System.Windows.Forms.CheckBox rbColumnTaggedValue9;
        private System.Windows.Forms.CheckBox rbColumnLPS_ID;
        private System.Windows.Forms.TextBox rbCreateByTaggedValue_Tag;
        private System.Windows.Forms.CheckBox rbColumnName;
        private System.Windows.Forms.TextBox m_LPS_FilterContent;
        private System.Windows.Forms.CheckBox m_LPS_FilterCheckBox;
    }
}