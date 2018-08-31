using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public partial class FoundLastChangesForm : Form
    {
        private TextBox tbDate;
        private Button bStart;
        private RadioButton rbAll;
        private RadioButton rbToday;
        private RadioButton rbDate;
        private RadioButton rbLastMonth;
        private RadioButton rbLastWeek;
        private Label lStart;
        private TextBox tbStart;

        private Button bCancel;

        public FoundLastChangesForm()
        {
            InitializeComponent();
        }

         private void MaintainTag_Load(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.tbDate = new System.Windows.Forms.TextBox();
            this.bStart = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.rbAll = new System.Windows.Forms.RadioButton();
            this.rbToday = new System.Windows.Forms.RadioButton();
            this.rbDate = new System.Windows.Forms.RadioButton();
            this.rbLastMonth = new System.Windows.Forms.RadioButton();
            this.rbLastWeek = new System.Windows.Forms.RadioButton();
            this.lStart = new System.Windows.Forms.Label();
            this.tbStart = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // tbDate
            // 
            this.tbDate.Enabled = false;
            this.tbDate.Location = new System.Drawing.Point(130, 146);
            this.tbDate.Name = "tbDate";
            this.tbDate.Size = new System.Drawing.Size(128, 20);
            this.tbDate.TabIndex = 5;
            // 
            // bStart
            // 
            this.bStart.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bStart.Location = new System.Drawing.Point(52, 185);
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
            this.bCancel.Location = new System.Drawing.Point(148, 185);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 23);
            this.bCancel.TabIndex = 7;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = true;
            // 
            // rbAll
            // 
            this.rbAll.AutoSize = true;
            this.rbAll.Location = new System.Drawing.Point(25, 57);
            this.rbAll.Name = "rbAll";
            this.rbAll.Size = new System.Drawing.Size(36, 17);
            this.rbAll.TabIndex = 18;
            this.rbAll.Text = "All";
            this.rbAll.UseVisualStyleBackColor = true;
            // 
            // rbToday
            // 
            this.rbToday.AutoSize = true;
            this.rbToday.Checked = true;
            this.rbToday.Location = new System.Drawing.Point(25, 80);
            this.rbToday.Name = "rbToday";
            this.rbToday.Size = new System.Drawing.Size(55, 17);
            this.rbToday.TabIndex = 8;
            this.rbToday.TabStop = true;
            this.rbToday.Text = "Today";
            this.rbToday.UseVisualStyleBackColor = true;
            // 
            // rbDate
            // 
            this.rbDate.AutoSize = true;
            this.rbDate.Location = new System.Drawing.Point(25, 149);
            this.rbDate.Name = "rbDate";
            this.rbDate.Size = new System.Drawing.Size(48, 17);
            this.rbDate.TabIndex = 9;
            this.rbDate.Text = "Date";
            this.rbDate.UseVisualStyleBackColor = true;
            this.rbDate.CheckedChanged += new System.EventHandler(this.rbDate_CheckedChanged);
            // 
            // rbLastMonth
            // 
            this.rbLastMonth.AutoSize = true;
            this.rbLastMonth.Location = new System.Drawing.Point(25, 126);
            this.rbLastMonth.Name = "rbLastMonth";
            this.rbLastMonth.Size = new System.Drawing.Size(85, 17);
            this.rbLastMonth.TabIndex = 10;
            this.rbLastMonth.Text = "Last 30 days";
            this.rbLastMonth.UseVisualStyleBackColor = true;
            // 
            // rbLastWeek
            // 
            this.rbLastWeek.AutoSize = true;
            this.rbLastWeek.Location = new System.Drawing.Point(25, 103);
            this.rbLastWeek.Name = "rbLastWeek";
            this.rbLastWeek.Size = new System.Drawing.Size(79, 17);
            this.rbLastWeek.TabIndex = 13;
            this.rbLastWeek.TabStop = true;
            this.rbLastWeek.Text = "Last 5 days";
            this.rbLastWeek.UseVisualStyleBackColor = true;
            // 
            // lStart
            // 
            this.lStart.AutoSize = true;
            this.lStart.Location = new System.Drawing.Point(22, 28);
            this.lStart.Name = "lStart";
            this.lStart.Size = new System.Drawing.Size(35, 13);
            this.lStart.TabIndex = 16;
            this.lStart.Text = "Start: ";
            // 
            // tbStart
            // 
            this.tbStart.Enabled = false;
            this.tbStart.Location = new System.Drawing.Point(63, 25);
            this.tbStart.Name = "tbStart";
            this.tbStart.ReadOnly = true;
            this.tbStart.Size = new System.Drawing.Size(195, 20);
            this.tbStart.TabIndex = 17;
            // 
            // FoundLastChangesForm
            // 
            this.AcceptButton = this.bStart;
            this.CancelButton = this.bCancel;
            this.ClientSize = new System.Drawing.Size(284, 226);
            this.Controls.Add(this.rbAll);
            this.Controls.Add(this.tbStart);
            this.Controls.Add(this.lStart);
            this.Controls.Add(this.rbLastWeek);
            this.Controls.Add(this.rbLastMonth);
            this.Controls.Add(this.rbDate);
            this.Controls.Add(this.rbToday);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bStart);
            this.Controls.Add(this.tbDate);
            this.Name = "FoundLastChangesForm";
            this.Text = "Found last changes";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

  
 

        private void rbDate_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rbDate.Checked == true)
            {
                this.tbDate.Enabled = true;
            }
            else
            {
                this.tbDate.Enabled = false;
            }
        }

        public void setStart(string start)
        {
            this.tbStart.Text = start;
            return;
        }

        public void setDate(string start)
        {
            this.tbDate.Text = start;
            return;
        }

        public string getDate()
        {
            return this.tbDate.Text;
        }

        public FoundLastChanges.enChoice getChecked()
        {
            FoundLastChanges.enChoice Ret = FoundLastChanges.enChoice.Default;
            if (this.rbAll.Checked == true)
            {
                Ret = FoundLastChanges.enChoice.All; 
            } else if (this.rbToday.Checked == true)
            {
                Ret = FoundLastChanges.enChoice.Today;
            } else if (this.rbLastWeek.Checked == true)
            {
                Ret = FoundLastChanges.enChoice.LastWeek; 
            } else if (this.rbLastMonth.Checked == true)
            {
                Ret = FoundLastChanges.enChoice.LastMonth; 
            } else if (this.rbDate.Checked == true)
            {
                Ret = FoundLastChanges.enChoice.Date; 
            }
            return Ret;
        }
 
     }
}