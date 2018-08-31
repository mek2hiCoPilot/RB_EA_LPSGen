using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public partial class ExportDiagramInfoLayout : Form
    {
        public ExportDiagramInfoLayout( string path)
        {
            InitializeComponent();
            this.rbPath.Text = path;
        }

     }
}