using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public partial class DiagramModificationForm : Form
    {
        public DiagramModificationForm( ObjectStyle defaultStyle)
        {
            InitializeComponent();
            this.bBCol.BackColor = defaultStyle.BackgroundColor;
            this.bFCol.BackColor = defaultStyle.FontColor;
            this.bLCol.BackColor = defaultStyle.LineColor;
            this.nLWidth.Value = defaultStyle.LineWidth;
        }

        private void bBCol_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.bBCol.BackColor = colorDialog1.Color;
            }

        }

        private void bFCol_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.bFCol.BackColor = colorDialog1.Color;
            }
        }

        private void bLCol_Click(object sender, EventArgs e)
        {
            DialogResult result = colorDialog1.ShowDialog();

            if (result == DialogResult.OK)
            {
                this.bLCol.BackColor = colorDialog1.Color;
            }
        }

        // set name of the diagram to form
        public void setDiagram(string name){
            this.tbDiagram.Text = name;
            return;
        }

        // get current selected style from form
        public ObjectStyle getStyle(){
            ObjectStyle ret = new ObjectStyle();
            ret.BackgroundColor = this.bBCol.BackColor;
            ret.FontColor = this.bFCol.BackColor;
            ret.LineColor = this.bLCol.BackColor;
            ret.LineWidth = this.nLWidth.Value;
            return ret;        
        }

        // get current selected rule from form
        public ObjectRule getRule() {
            ObjectRule ret = new ObjectRule();

            if (this.rbHasTag.Checked == true)
            {
                ret.num = 1;
                ret.Tag = this.tbHasTag_Tag.Text;
                ret.Value = "";
            }
            else if (this.rbTagEqualTo.Checked == true)
            {
                ret.num = 2;
                ret.Tag = this.tbTagEqualTo_Tag.Text;
                ret.Value = this.tbTagEqualTo_Value.Text;
            }
            //ToDo: we assume system ensures at least on active radio button !!!
            return ret;
        }

        private void rbHasTag_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rbHasTag.Checked == true)
            {
                this.tbHasTag_Tag.Enabled = true;
            }
            else
            {
                this.tbHasTag_Tag.Enabled = false;
            }
        }

        private void rbTagEqualTo_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rbTagEqualTo.Checked == true)
            {
                this.tbTagEqualTo_Tag.Enabled = true;
                this.tbTagEqualTo_Value.Enabled = true;
            }
            else
            {
                this.tbTagEqualTo_Tag.Enabled = false;
                this.tbTagEqualTo_Value.Enabled = false;
            }
        }


    }
}