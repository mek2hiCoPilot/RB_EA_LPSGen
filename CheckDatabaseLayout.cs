using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public partial class CheckDatabaseLayout : Form
    {
        public CheckDatabaseLayout( string path)
        {
            InitializeComponent();
            this.rbPath.Text = path;
        }

        public CheckDatabaseDescription GetDatabaseLayoutData()
        {
            CheckDatabaseDescription Description = new CheckDatabaseDescription();

            Description.fReportCheckedDiagrams = this.rbReportDiagrams.Checked;
            Description.fReportUnusedElements = this.rbReportNotUsedElements.Checked;
            Description.fDeleteUnusedElements = this.rbDeleteNotUsedElements.Checked;
            Description.fReportUnusedConnectors = this.rbReportConnectors.Checked;
            Description.fDeleteUnusedConnectors = this.rbRemoveConnectors.Checked;

            return Description;
        }
    }
}