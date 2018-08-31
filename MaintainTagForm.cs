using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public partial class MaintainTagForm : Form
    {
        private Label label1;
        private TextBox tbTag;
        private TextBox tbRenameTag;
        private Button bStart;
        private RadioButton rbCreate;
        private RadioButton rbDelete;
        private RadioButton rbRename;
        private TextBox tbCreateVal;
        private Label lbCreateVal;
        private RadioButton rbUpdate;
        private TextBox tbUpdateVal;
        private Label lbUpdateVal;
        private Label lStart;
        private TextBox tbStart;
        private TextBox textBox1;
        private Label label2;
        private TextBox tbUpdateIfVal;
        private CheckBox cbUpdateIf;
        private Button bCancel;
    
        public MaintainTagForm()
        {
            InitializeComponent();
        }

         private void MaintainTag_Load(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.tbTag = new System.Windows.Forms.TextBox();
            this.tbRenameTag = new System.Windows.Forms.TextBox();
            this.bStart = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.rbCreate = new System.Windows.Forms.RadioButton();
            this.rbDelete = new System.Windows.Forms.RadioButton();
            this.rbRename = new System.Windows.Forms.RadioButton();
            this.tbCreateVal = new System.Windows.Forms.TextBox();
            this.lbCreateVal = new System.Windows.Forms.Label();
            this.rbUpdate = new System.Windows.Forms.RadioButton();
            this.tbUpdateVal = new System.Windows.Forms.TextBox();
            this.lbUpdateVal = new System.Windows.Forms.Label();
            this.lStart = new System.Windows.Forms.Label();
            this.tbStart = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbUpdateIfVal = new System.Windows.Forms.TextBox();
            this.cbUpdateIf = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tag:";
            // 
            // tbTag
            // 
            this.tbTag.Location = new System.Drawing.Point(64, 100);
            this.tbTag.Name = "tbTag";
            this.tbTag.Size = new System.Drawing.Size(195, 20);
            this.tbTag.TabIndex = 1;
            // 
            // tbRenameTag
            // 
            this.tbRenameTag.Enabled = false;
            this.tbRenameTag.Location = new System.Drawing.Point(158, 209);
            this.tbRenameTag.Name = "tbRenameTag";
            this.tbRenameTag.Size = new System.Drawing.Size(101, 20);
            this.tbRenameTag.TabIndex = 5;
            // 
            // bStart
            // 
            this.bStart.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bStart.Location = new System.Drawing.Point(44, 308);
            this.bStart.Name = "bStart";
            this.bStart.Size = new System.Drawing.Size(75, 23);
            this.bStart.TabIndex = 6;
            this.bStart.TabStop = false;
            this.bStart.Text = "Start";
            this.bStart.UseVisualStyleBackColor = true;
            // 
            // bCancel
            // 
            this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bCancel.Location = new System.Drawing.Point(141, 308);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 7;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            // 
            // rbCreate
            // 
            this.rbCreate.AutoSize = true;
            this.rbCreate.Checked = true;
            this.rbCreate.Location = new System.Drawing.Point(26, 139);
            this.rbCreate.Name = "rbCreate";
            this.rbCreate.Size = new System.Drawing.Size(78, 17);
            this.rbCreate.TabIndex = 8;
            this.rbCreate.TabStop = true;
            this.rbCreate.Text = "Create with";
            this.rbCreate.UseVisualStyleBackColor = true;
            this.rbCreate.CheckedChanged += new System.EventHandler(this.rbCreate_CheckedChanged);
            // 
            // rbDelete
            // 
            this.rbDelete.AutoSize = true;
            this.rbDelete.Location = new System.Drawing.Point(26, 232);
            this.rbDelete.Name = "rbDelete";
            this.rbDelete.Size = new System.Drawing.Size(56, 17);
            this.rbDelete.TabIndex = 9;
            this.rbDelete.Text = "Delete";
            this.rbDelete.UseVisualStyleBackColor = true;
            // 
            // rbRename
            // 
            this.rbRename.AutoSize = true;
            this.rbRename.Location = new System.Drawing.Point(26, 209);
            this.rbRename.Name = "rbRename";
            this.rbRename.Size = new System.Drawing.Size(98, 17);
            this.rbRename.TabIndex = 10;
            this.rbRename.Text = "Rename tag to:";
            this.rbRename.UseVisualStyleBackColor = true;
            this.rbRename.CheckedChanged += new System.EventHandler(this.rbRename_CheckedChanged);
            // 
            // tbCreateVal
            // 
            this.tbCreateVal.Location = new System.Drawing.Point(158, 138);
            this.tbCreateVal.Name = "tbCreateVal";
            this.tbCreateVal.Size = new System.Drawing.Size(101, 20);
            this.tbCreateVal.TabIndex = 11;
            // 
            // lbCreateVal
            // 
            this.lbCreateVal.AutoSize = true;
            this.lbCreateVal.Location = new System.Drawing.Point(115, 142);
            this.lbCreateVal.Name = "lbCreateVal";
            this.lbCreateVal.Size = new System.Drawing.Size(37, 13);
            this.lbCreateVal.TabIndex = 12;
            this.lbCreateVal.Text = "Value:";
            // 
            // rbUpdate
            // 
            this.rbUpdate.AutoSize = true;
            this.rbUpdate.Location = new System.Drawing.Point(26, 163);
            this.rbUpdate.Name = "rbUpdate";
            this.rbUpdate.Size = new System.Drawing.Size(72, 17);
            this.rbUpdate.TabIndex = 13;
            this.rbUpdate.TabStop = true;
            this.rbUpdate.Text = "Update to";
            this.rbUpdate.UseVisualStyleBackColor = true;
            this.rbUpdate.CheckedChanged += new System.EventHandler(this.rbUpdate_CheckedChanged);
            // 
            // tbUpdateVal
            // 
            this.tbUpdateVal.Enabled = false;
            this.tbUpdateVal.Location = new System.Drawing.Point(158, 162);
            this.tbUpdateVal.Name = "tbUpdateVal";
            this.tbUpdateVal.Size = new System.Drawing.Size(101, 20);
            this.tbUpdateVal.TabIndex = 14;
            // 
            // lbUpdateVal
            // 
            this.lbUpdateVal.AutoSize = true;
            this.lbUpdateVal.Location = new System.Drawing.Point(115, 165);
            this.lbUpdateVal.Name = "lbUpdateVal";
            this.lbUpdateVal.Size = new System.Drawing.Size(37, 13);
            this.lbUpdateVal.TabIndex = 15;
            this.lbUpdateVal.Text = "Value:";
            // 
            // lStart
            // 
            this.lStart.AutoSize = true;
            this.lStart.Location = new System.Drawing.Point(23, 77);
            this.lStart.Name = "lStart";
            this.lStart.Size = new System.Drawing.Size(35, 13);
            this.lStart.TabIndex = 16;
            this.lStart.Text = "Start: ";
            // 
            // tbStart
            // 
            this.tbStart.Enabled = false;
            this.tbStart.Location = new System.Drawing.Point(64, 74);
            this.tbStart.Name = "tbStart";
            this.tbStart.ReadOnly = true;
            this.tbStart.Size = new System.Drawing.Size(195, 20);
            this.tbStart.TabIndex = 17;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Location = new System.Drawing.Point(26, 35);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(233, 33);
            this.textBox1.TabIndex = 18;
            this.textBox1.Text = "This will affect all \'Tag\' in elements below \r\n\'Start\' node. Take care !";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(23, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "Warning !";
            // 
            // tbUpdateIfVal
            // 
            this.tbUpdateIfVal.Enabled = false;
            this.tbUpdateIfVal.Location = new System.Drawing.Point(158, 183);
            this.tbUpdateIfVal.Name = "tbUpdateIfVal";
            this.tbUpdateIfVal.Size = new System.Drawing.Size(101, 20);
            this.tbUpdateIfVal.TabIndex = 21;
            // 
            // cbUpdateIf
            // 
            this.cbUpdateIf.AutoSize = true;
            this.cbUpdateIf.Location = new System.Drawing.Point(44, 186);
            this.cbUpdateIf.Name = "cbUpdateIf";
            this.cbUpdateIf.Size = new System.Drawing.Size(95, 17);
            this.cbUpdateIf.TabIndex = 22;
            this.cbUpdateIf.Text = "only if value is:";
            this.cbUpdateIf.UseVisualStyleBackColor = true;
            this.cbUpdateIf.CheckedChanged += new System.EventHandler(this.cbUpdateIf_CheckedChanged);
            // 
            // MaintainTagForm
            // 
            this.AcceptButton = this.bStart;
            this.CancelButton = this.bCancel;
            this.ClientSize = new System.Drawing.Size(284, 359);
            this.Controls.Add(this.cbUpdateIf);
            this.Controls.Add(this.tbUpdateIfVal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.tbStart);
            this.Controls.Add(this.lStart);
            this.Controls.Add(this.lbUpdateVal);
            this.Controls.Add(this.tbUpdateVal);
            this.Controls.Add(this.rbUpdate);
            this.Controls.Add(this.lbCreateVal);
            this.Controls.Add(this.tbCreateVal);
            this.Controls.Add(this.rbRename);
            this.Controls.Add(this.rbDelete);
            this.Controls.Add(this.rbCreate);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bStart);
            this.Controls.Add(this.tbRenameTag);
            this.Controls.Add(this.tbTag);
            this.Controls.Add(this.label1);
            this.Name = "MaintainTagForm";
            this.Text = "Tag maintenance";
            this.Load += new System.EventHandler(this.MaintainTag_Load_1);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void MaintainTag_Load_1(object sender, EventArgs e)
        {

        }
        private void rbCreate_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rbCreate.Checked == true)
            {
                this.lbCreateVal.Enabled = true;
                this.tbCreateVal.Enabled = true;
            }
            else 
            {
                this.lbCreateVal.Enabled = false;
                this.tbCreateVal.Enabled = false;            
            }
        }

        private void rbUpdate_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rbUpdate.Checked == true)
            {
                this.lbUpdateVal.Enabled = true;
                this.tbUpdateVal.Enabled = true;
                this.cbUpdateIf.Enabled = true;
            }
            else 
            {
                this.lbUpdateVal.Enabled = false;
                this.tbUpdateVal.Enabled = false;
                this.cbUpdateIf.Enabled = false;
            }
        }

        private void cbUpdateIf_CheckedChanged(object sender, EventArgs e)
        {
            if (this.cbUpdateIf.Checked == true)
            {
                this.tbUpdateIfVal.Enabled = true;
            }
            else
            {
                this.tbUpdateIfVal.Enabled = false;
            }
        }

        private void rbRename_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rbRename.Checked == true)
            {
                this.tbRenameTag.Enabled = true;
            }
            else
            {
                this.tbRenameTag.Enabled = false;
            }
        }

        public void setStart(string start)
        {
            this.tbStart.Text = start;
            return;
        }
  
        public string getTag()
        {
            return this.tbTag.Text;
        }

        public string getCreateVal()
        {
            return this.tbCreateVal.Text;
        }

        public string getUpdateVal()
        {
            return this.tbUpdateVal.Text;
        }

        public string getUpdateIfVal()
        {
            return this.tbUpdateIfVal.Text;
        }

        public string getRenameTag()
        {
            return this.tbRenameTag.Text;
        }

        public MaintainTags.enChoice getChoice()
        {
            if (this.rbCreate.Checked == true)
            {
                return MaintainTags.enChoice.Create;
                //return 1;
            }
            else if (this.rbUpdate.Checked == true)
            {
                if (this.cbUpdateIf.Checked == true)
                {
                    return MaintainTags.enChoice.UpdateIf;
                    //return 5;
                }
                else
                {
                    return MaintainTags.enChoice.Update;
                    //return 2;
                }
            }
            else if (this.rbDelete.Checked == true)
            {
                return MaintainTags.enChoice.Delete;
                //return 3;
            }
            else if (this.rbRename.Checked == true)
            {
                return MaintainTags.enChoice.Rename;
                //return 4;
            }
            else
            {
                return MaintainTags.enChoice.Nothing;
                //return -1;
            }
        }
    }
}