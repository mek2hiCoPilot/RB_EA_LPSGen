using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public partial class CheckProductDeclartionsForm : Form
    {
        private Button bStart;
        private Label lStart;
        private TextBox tbPathConfigFiles;
        private CheckBox rb_FoundProducts_iMx;
        private Label label1;
        private TextBox tbPathDiagrams;
        private CheckBox rb_FoundProducts_V850;
        private CheckBox rbCreateProductList_iMx;
        private CheckBox rbCreateOverviewListV850;

        private Button bCancel;

        public CheckProductDeclartionsForm()
        {
            InitializeComponent();
        }

         private void MaintainTag_Load(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.bStart = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.lStart = new System.Windows.Forms.Label();
            this.tbPathConfigFiles = new System.Windows.Forms.TextBox();
            this.rb_FoundProducts_iMx = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbPathDiagrams = new System.Windows.Forms.TextBox();
            this.rb_FoundProducts_V850 = new System.Windows.Forms.CheckBox();
            this.rbCreateProductList_iMx = new System.Windows.Forms.CheckBox();
            this.rbCreateOverviewListV850 = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // bStart
            // 
            this.bStart.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bStart.Location = new System.Drawing.Point(180, 235);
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
            this.bCancel.Location = new System.Drawing.Point(285, 235);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 7;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            // 
            // lStart
            // 
            this.lStart.AutoSize = true;
            this.lStart.Location = new System.Drawing.Point(22, 28);
            this.lStart.Name = "lStart";
            this.lStart.Size = new System.Drawing.Size(117, 13);
            this.lStart.TabIndex = 16;
            this.lStart.Text = "Path of config XML file:";
            // 
            // tbPathConfigFiles
            // 
            this.tbPathConfigFiles.Enabled = false;
            this.tbPathConfigFiles.Location = new System.Drawing.Point(141, 25);
            this.tbPathConfigFiles.Name = "tbPathConfigFiles";
            this.tbPathConfigFiles.ReadOnly = true;
            this.tbPathConfigFiles.Size = new System.Drawing.Size(382, 20);
            this.tbPathConfigFiles.TabIndex = 17;
            // 
            // rb_FoundProducts_iMx
            // 
            this.rb_FoundProducts_iMx.AutoSize = true;
            this.rb_FoundProducts_iMx.Checked = true;
            this.rb_FoundProducts_iMx.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rb_FoundProducts_iMx.Location = new System.Drawing.Point(25, 85);
            this.rb_FoundProducts_iMx.Name = "rb_FoundProducts_iMx";
            this.rb_FoundProducts_iMx.Size = new System.Drawing.Size(132, 17);
            this.rb_FoundProducts_iMx.TabIndex = 18;
            this.rb_FoundProducts_iMx.Text = "Found all product i.MX";
            this.rb_FoundProducts_iMx.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 13);
            this.label1.TabIndex = 19;
            this.label1.Text = "Path of diagrams:";
            // 
            // tbPathDiagrams
            // 
            this.tbPathDiagrams.Enabled = false;
            this.tbPathDiagrams.Location = new System.Drawing.Point(141, 52);
            this.tbPathDiagrams.Name = "tbPathDiagrams";
            this.tbPathDiagrams.ReadOnly = true;
            this.tbPathDiagrams.Size = new System.Drawing.Size(382, 20);
            this.tbPathDiagrams.TabIndex = 20;
            // 
            // rb_FoundProducts_V850
            // 
            this.rb_FoundProducts_V850.AutoSize = true;
            this.rb_FoundProducts_V850.Checked = true;
            this.rb_FoundProducts_V850.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rb_FoundProducts_V850.Location = new System.Drawing.Point(25, 131);
            this.rb_FoundProducts_V850.Name = "rb_FoundProducts_V850";
            this.rb_FoundProducts_V850.Size = new System.Drawing.Size(136, 17);
            this.rb_FoundProducts_V850.TabIndex = 21;
            this.rb_FoundProducts_V850.Text = "Found all product V850";
            this.rb_FoundProducts_V850.UseVisualStyleBackColor = true;
            // 
            // rbCreateProductList_iMx
            // 
            this.rbCreateProductList_iMx.AutoSize = true;
            this.rbCreateProductList_iMx.Checked = true;
            this.rbCreateProductList_iMx.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rbCreateProductList_iMx.Location = new System.Drawing.Point(54, 108);
            this.rbCreateProductList_iMx.Name = "rbCreateProductList_iMx";
            this.rbCreateProductList_iMx.Size = new System.Drawing.Size(142, 17);
            this.rbCreateProductList_iMx.TabIndex = 22;
            this.rbCreateProductList_iMx.Text = "CreateOverviewList i.MX";
            this.rbCreateProductList_iMx.UseVisualStyleBackColor = true;
            // 
            // rbCreateOverviewListV850
            // 
            this.rbCreateOverviewListV850.AutoSize = true;
            this.rbCreateOverviewListV850.Checked = true;
            this.rbCreateOverviewListV850.CheckState = System.Windows.Forms.CheckState.Checked;
            this.rbCreateOverviewListV850.Location = new System.Drawing.Point(54, 154);
            this.rbCreateOverviewListV850.Name = "rbCreateOverviewListV850";
            this.rbCreateOverviewListV850.Size = new System.Drawing.Size(146, 17);
            this.rbCreateOverviewListV850.TabIndex = 23;
            this.rbCreateOverviewListV850.Text = "CreateOverviewList V850";
            this.rbCreateOverviewListV850.UseVisualStyleBackColor = true;
            // 
            // CheckProductDeclartionsForm
            // 
            this.AcceptButton = this.bStart;
            this.CancelButton = this.bCancel;
            this.ClientSize = new System.Drawing.Size(552, 286);
            this.Controls.Add(this.rbCreateOverviewListV850);
            this.Controls.Add(this.rbCreateProductList_iMx);
            this.Controls.Add(this.rb_FoundProducts_V850);
            this.Controls.Add(this.tbPathDiagrams);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rb_FoundProducts_iMx);
            this.Controls.Add(this.tbPathConfigFiles);
            this.Controls.Add(this.lStart);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bStart);
            this.Name = "CheckProductDeclartionsForm";
            this.Text = "Check product declarations";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        public void setPathConfigFiles(string path)
        {
            this.tbPathConfigFiles.Text = path;
            return;
        }
        public void setPathDiagrams(string path)
        {
            this.tbPathDiagrams.Text = path;
            return;
        }


        public bool getChecked_FoundProducts_iMx()
        {
            if (this.rb_FoundProducts_iMx.Checked == true)
            {
                return true; 
            }
            return false;
        }

        public bool getChecked_FoundProducts_V850()
        {
            if (this.rb_FoundProducts_V850.Checked == true)
            {
                return true;
            }
            return false;
        }

        public bool getChecked_CreateProductList_iMx()
        {
            if (this.rbCreateProductList_iMx.Checked == true)
            {
                return true;
            }
            return false;
        }

        public bool getChecked_CreateProductList_V850()
        {
            if (this.rbCreateOverviewListV850.Checked == true)
            {
                return true;
            }
            return false;
        }

    }
}