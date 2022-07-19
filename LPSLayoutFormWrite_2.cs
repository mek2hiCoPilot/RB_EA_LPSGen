using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public partial class LPSLayoutFormWrite_2 : Form
    {
        EAControl m_BaseCommands = new EAControl();
        public LPSLayoutFormWrite_2(LPSItem_2 item, string package)
        {
            
            InitializeComponent();
            /*
            if((item.m_CreateLPS_By_TaggedValue == true) || (diagram == null))
            {
                this.rbCreateByTaggedValue.Checked = true;
                this.rbCreateByDiagram.Checked = false;
             } else {
                this.rbCreateByTaggedValue.Checked = false;
                this.rbCreateByDiagram.Checked = true;
            }
            */
            //this.rbCreateByTaggedValue_Tag.Text = item.m_CreateByTaggedValue_Tag;
            this.rbCreateByTaggedValue_Tag.Text = item.m_Main_LPS_Content;

            this.textBoxCurrentPackage.Text = package;
            



            /*
            if (diagram != null)
            {
                this.rbDiagram.Text = diagram;
                
            } else {
                this.rbDiagram.Text = "";
                this.rbCreateByDiagram.Enabled = false;
                this.radioButtonFromCurrentDiagram.Enabled = false; //this is needed if no diagram is currently selected then also the selection should be disabeld
            }

            */
            this.m_ProjectInterfaceExportOnSupplierInterfaceFolderRadioButton.Checked = item.m_ProjectInterfaceExportOnSupplierInterfaceFolder;
            this.rbColumnNumbering.Checked = item.m_ColumnNumbering;
            this.rbColumnName.Checked = item.m_ColumnName;
            this.rbColumnLPS_ID.Checked = item.m_ColumnTaggedLPS_ID;
            this.rbColumnPath.Checked = item.m_ColumnPath;
            this.rbColumnElementID.Checked = item.m_ColumnElementID;
            this.rbColumnNotes.Checked = item.m_ColumnNotes;

            this.m_LPSFilterCheckBox.Checked = item.m_Filter_LPS_CheckBox;
            this.m_LPSFilterContent.Text = item.m_Filter_LPS_Content;


            this.rbColumnTaggedValue1.Checked = item.m_ColumnTaggedValue1;
            this.rbColumnTaggedValueText1.Text = item.m_ColumnTaggedValueText1_Tag;

            this.rbColumnTaggedValue2.Checked = item.m_ColumnTaggedValue2;
            this.rbColumnTaggedValueText2.Text = item.m_ColumnTaggedValueText2_Tag;

            this.rbColumnTaggedValue3.Checked = item.m_ColumnTaggedValue3;
            this.rbColumnTaggedValueText3.Text = item.m_ColumnTaggedValueText3_Tag;

            this.rbColumnTaggedValue4.Checked = item.m_ColumnTaggedValue4;
            this.rbColumnTaggedValueText4.Text = item.m_ColumnTaggedValueText4_Tag;

            this.rbColumnTaggedValue5.Checked = item.m_ColumnTaggedValue5;
            this.rbColumnTaggedValueText5.Text = item.m_ColumnTaggedValueText5_Tag;

            this.rbColumnTaggedValue6.Checked = item.m_ColumnTaggedValue6;
            this.rbColumnTaggedValueText6.Text = item.m_ColumnTaggedValueText6_Tag;

            this.rbColumnTaggedValue7.Checked = item.m_ColumnTaggedValue7;
            this.rbColumnTaggedValueText7.Text = item.m_ColumnTaggedValueText7_Tag;

            this.rbColumnTaggedValue8.Checked = item.m_ColumnTaggedValue8;
            this.rbColumnTaggedValueText8.Text = item.m_ColumnTaggedValueText8_Tag;

            this.rbColumnTaggedValue9.Checked = item.m_ColumnTaggedValue9;
            this.rbColumnTaggedValueText9.Text = item.m_ColumnTaggedValueText9_Tag;

            this.rbColumnTaggedValue10.Checked = item.m_ColumnTaggedValue10;
            this.rbColumnTaggedValueText10.Text = item.m_ColumnTaggedValueText10_Tag;
        }


        public LPSItem_2 Get_LPSLayoutData()
        {
            LPSItem_2 ret = new LPSItem_2();
            ret.m_ProjectInterfaceExportOnSupplierInterfaceFolder = this.m_ProjectInterfaceExportOnSupplierInterfaceFolderRadioButton.Checked;
            ret.m_CreateLPS_By_TaggedValue = this.rbCreateByTaggedValue.Checked;
            ret.m_Main_LPS_Content = this.rbCreateByTaggedValue_Tag.Text;

            ret.m_Filter_LPS_CheckBox = this.m_LPSFilterCheckBox.Checked;
            ret.m_Filter_LPS_Content = this.m_LPSFilterContent.Text;

            ret.m_radioButtonFromCurrentPackage = this.radioCurrentPackage.Checked;
            //ret.m_radioButtonFromCurrentDiagram = this.radioButtonFromCurrentDiagram.Checked;
            ret.m_textBoxCurrentPackage = this.textBoxCurrentPackage.Text;
            ret.m_radioButtonFromRoot = this.radioButtonFromRoot.Checked;


            ret.m_ColumnNumbering = this.rbColumnNumbering.Checked;
            ret.m_ColumnName = this.rbColumnName.Checked;
            ret.m_ColumnTaggedLPS_ID = this.rbColumnLPS_ID.Checked;
            ret.m_ColumnPath = this.rbColumnPath.Checked;
            ret.m_ColumnElementID = this.rbColumnElementID.Checked;
            ret.m_ColumnNotes = this.rbColumnNotes.Checked;

            ret.m_ColumnTaggedValue1 = this.rbColumnTaggedValue1.Checked;
            ret.m_ColumnTaggedValueText1_Tag = this.rbColumnTaggedValueText1.Text;

            ret.m_ColumnTaggedValue2 = this.rbColumnTaggedValue2.Checked;
            ret.m_ColumnTaggedValueText2_Tag = this.rbColumnTaggedValueText2.Text;

            ret.m_ColumnTaggedValue3 = this.rbColumnTaggedValue3.Checked;
            ret.m_ColumnTaggedValueText3_Tag = this.rbColumnTaggedValueText3.Text;

            ret.m_ColumnTaggedValue4 = this.rbColumnTaggedValue4.Checked;
            ret.m_ColumnTaggedValueText4_Tag = this.rbColumnTaggedValueText4.Text;

            ret.m_ColumnTaggedValue5 = this.rbColumnTaggedValue5.Checked;
            ret.m_ColumnTaggedValueText5_Tag = this.rbColumnTaggedValueText5.Text;

            ret.m_ColumnTaggedValue6 = this.rbColumnTaggedValue6.Checked;
            ret.m_ColumnTaggedValueText6_Tag = this.rbColumnTaggedValueText6.Text;

            ret.m_ColumnTaggedValue7 = this.rbColumnTaggedValue7.Checked;
            ret.m_ColumnTaggedValueText7_Tag = this.rbColumnTaggedValueText7.Text;

            ret.m_ColumnTaggedValue8 = this.rbColumnTaggedValue8.Checked;
            ret.m_ColumnTaggedValueText8_Tag = this.rbColumnTaggedValueText8.Text;

            ret.m_ColumnTaggedValue9 = this.rbColumnTaggedValue9.Checked;
            ret.m_ColumnTaggedValueText9_Tag = this.rbColumnTaggedValueText9.Text;

            ret.m_ColumnTaggedValue10 = this.rbColumnTaggedValue10.Checked;
            ret.m_ColumnTaggedValueText10_Tag = this.rbColumnTaggedValueText10.Text;
            return ret;
        }

        private void rbHasChanged_ByTaggedValue_Tag(object sender, EventArgs e)
        {
            
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void radioButtonEAGUID_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButtonFromCurrentDiagram_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBoxEAGUID_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbCreateByTaggedValue_Tag_2_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

    }
}