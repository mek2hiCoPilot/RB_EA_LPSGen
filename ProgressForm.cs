using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public partial class ProgressForm : Form
    {
        public Label line1;
        public Label line3;
        public Label line2;

        public int m_patternIndex = 0;
        public string m_pattern = ".oOo";

        public ProgressForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.line1 = new System.Windows.Forms.Label();
            this.line2 = new System.Windows.Forms.Label();
            this.line3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // line1
            // 
            this.line1.AutoSize = true;
            this.line1.Location = new System.Drawing.Point(40, 34);
            this.line1.Name = "line1";
            this.line1.Size = new System.Drawing.Size(71, 13);
            this.line1.TabIndex = 0;
            this.line1.Text = "in Progress ...";
            // 
            // line2
            // 
            this.line2.AutoSize = true;
            this.line2.Location = new System.Drawing.Point(40, 56);
            this.line2.Name = "line2";
            this.line2.Size = new System.Drawing.Size(16, 13);
            this.line2.TabIndex = 1;
            this.line2.Text = "...";
            // 
            // line3
            // 
            this.line3.AutoSize = true;
            this.line3.Location = new System.Drawing.Point(40, 78);
            this.line3.Name = "line3";
            this.line3.Size = new System.Drawing.Size(16, 13);
            this.line3.TabIndex = 2;
            this.line3.Text = "...";
            // 
            // ProgressForm
            // 
            this.ClientSize = new System.Drawing.Size(513, 115);
            this.Controls.Add(this.line3);
            this.Controls.Add(this.line2);
            this.Controls.Add(this.line1);
            this.Name = "ProgressForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        // set new string for one line and update form.
        public void vSetLineX(int num, string line)
        {
            switch (num)
            {
                case 1:
                    this.line1.Text = line;
                    break;
                case 2:
                    this.line2.Text = line;
                    break;
                case 3:
                    this.line3.Text = line;
                    break;
                default:
                    break;
            }
            this.Update();
        }

        // Update progress info.
        public void vUpdateProgress(string line3, bool bAddPattern)
        {
            if (bAddPattern)
            {
                // walk through progress pattern string
                m_patternIndex++;
                if (m_patternIndex >= m_pattern.Length)
                {
                    m_patternIndex = 0;
                }
                this.line3.Text = line3 + m_pattern[m_patternIndex];
            }
            else
            {
                // no progress pattern
                this.line3.Text = line3;
            }
            this.Update();
        }
    }
}