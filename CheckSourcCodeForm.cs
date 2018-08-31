using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public partial class CheckSourceCodeForm : Form
    {
        private TextBox tbCheck;
        private Button bStart;
        private RadioButton rbFoundInterfaces;
        private RadioButton rbProductDescriptions;
        private RadioButton rbFound;
        private Label lStart;
        private TextBox tbPath;

        private Button bCancel;

        public CheckSourceCodeForm()
        {
            InitializeComponent();
        }

         private void MaintainTag_Load(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.tbCheck = new System.Windows.Forms.TextBox();
            this.bStart = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.rbFoundInterfaces = new System.Windows.Forms.RadioButton();
            this.rbProductDescriptions = new System.Windows.Forms.RadioButton();
            this.rbFound = new System.Windows.Forms.RadioButton();
            this.lStart = new System.Windows.Forms.Label();
            this.tbPath = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // tbCheck
            // 
            this.tbCheck.Enabled = false;
            this.tbCheck.Location = new System.Drawing.Point(130, 100);
            this.tbCheck.Name = "tbCheck";
            this.tbCheck.Size = new System.Drawing.Size(128, 20);
            this.tbCheck.TabIndex = 5;
            // 
            // bStart
            // 
            this.bStart.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bStart.Location = new System.Drawing.Point(52, 139);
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
            this.bCancel.Location = new System.Drawing.Point(148, 139);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 7;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            // 
            // rbFoundInterfaces
            // 
            this.rbFoundInterfaces.AutoSize = true;
            this.rbFoundInterfaces.Checked = true;
            this.rbFoundInterfaces.Location = new System.Drawing.Point(25, 57);
            this.rbFoundInterfaces.Name = "rbFoundInterfaces";
            this.rbFoundInterfaces.Size = new System.Drawing.Size(104, 17);
            this.rbFoundInterfaces.TabIndex = 18;
            this.rbFoundInterfaces.TabStop = true;
            this.rbFoundInterfaces.Text = "Found interfaces";
            this.rbFoundInterfaces.UseVisualStyleBackColor = true;
            // 
            // rbProductDescriptions
            // 
            this.rbProductDescriptions.AutoSize = true;
            this.rbProductDescriptions.Location = new System.Drawing.Point(25, 80);
            this.rbProductDescriptions.Name = "rbProductDescriptions";
            this.rbProductDescriptions.Size = new System.Drawing.Size(153, 17);
            this.rbProductDescriptions.TabIndex = 8;
            this.rbProductDescriptions.Text = "Found product descriptions";
            this.rbProductDescriptions.UseVisualStyleBackColor = true;
            // 
            // rbFound
            // 
            this.rbFound.AutoSize = true;
            this.rbFound.Location = new System.Drawing.Point(25, 103);
            this.rbFound.Name = "rbFound";
            this.rbFound.Size = new System.Drawing.Size(55, 17);
            this.rbFound.TabIndex = 9;
            this.rbFound.Text = "Found";
            this.rbFound.UseVisualStyleBackColor = true;
            this.rbFound.CheckedChanged += new System.EventHandler(this.rbDate_CheckedChanged);
            // 
            // lStart
            // 
            this.lStart.AutoSize = true;
            this.lStart.Location = new System.Drawing.Point(22, 28);
            this.lStart.Name = "lStart";
            this.lStart.Size = new System.Drawing.Size(32, 13);
            this.lStart.TabIndex = 16;
            this.lStart.Text = "Path:";
            // 
            // tbPath
            // 
            this.tbPath.Enabled = false;
            this.tbPath.Location = new System.Drawing.Point(63, 25);
            this.tbPath.Name = "tbPath";
            this.tbPath.ReadOnly = true;
            this.tbPath.Size = new System.Drawing.Size(195, 20);
            this.tbPath.TabIndex = 17;
            // 
            // CheckSourceCodeForm
            // 
            this.AcceptButton = this.bStart;
            this.CancelButton = this.bCancel;
            this.ClientSize = new System.Drawing.Size(284, 176);
            this.Controls.Add(this.rbFoundInterfaces);
            this.Controls.Add(this.tbPath);
            this.Controls.Add(this.lStart);
            this.Controls.Add(this.rbFound);
            this.Controls.Add(this.rbProductDescriptions);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bStart);
            this.Controls.Add(this.tbCheck);
            this.Name = "CheckSourceCodeForm";
            this.Text = "Check source code";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

  
 

        private void rbDate_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rbFound.Checked == true)
            {
                this.tbCheck.Enabled = true;
            }
            else
            {
                this.tbCheck.Enabled = false;
            }
        }

        public void setPath(string path)
        {
            this.tbPath.Text = path;
            return;
        }

        public void setCheck(string check)
        {
            this.tbCheck.Text = check;
            return;
        }

        public string getCheck()
        {
            return this.tbCheck.Text;
        }

        public CheckSourceCode.enChoice getChecked()
        {
            CheckSourceCode.enChoice Ret = CheckSourceCode.enChoice.Default;
            if (this.rbFoundInterfaces.Checked == true)
            {
                Ret = CheckSourceCode.enChoice.Interfaces; 
            } else if (this.rbProductDescriptions.Checked == true)
            {
                Ret = CheckSourceCode.enChoice.ProductDescriptions;
            } else if (this.rbFound.Checked == true)
            {
                Ret = CheckSourceCode.enChoice.FoundText; 
            }
            return Ret;
        }
 
     }
}