using System;
using System.Drawing;
using System.Collections;
using System.Windows.Forms;
using System.IO;
using System.Text;

    public  class LPSItem_2 
    {

        public bool m_CreateLPS_By_TaggedValue = true;
        public string m_Main_LPS_Content = "GMVCU_LPS_ID";
        public string m_Filter_LPS_Content = "GMVCU_LPS_ID";
        public bool m_Filter_LPS_CheckBox = true;
        public bool m_ProjectInterfaceExportOnSupplierInterfaceFolder = false;
        public bool m_ColumnNumbering = false;
        public bool m_ColumnName = true;
        public bool m_ColumnTaggedLPS_ID = true;
        public bool m_ColumnPath = true;
        public bool m_ColumnElementID = true;
        public bool m_ColumnNotes = false;

        public bool m_ColumnTaggedValue1 = false;
        public string m_ColumnTaggedValueText1_Tag = "GMMY16_Team";
        public bool m_ColumnTaggedValue2 = false;
        public string m_ColumnTaggedValueText2_Tag = "CpM";
        public bool m_ColumnTaggedValue3 = false;
        public string m_ColumnTaggedValueText3_Tag = "Supplier";
        public bool m_ColumnTaggedValue4 = false;
        public string m_ColumnTaggedValueText4_Tag = "Licence";
        public bool m_ColumnTaggedValue5 = false;
        public string m_ColumnTaggedValueText5_Tag = "Linknode";
        public bool m_ColumnTaggedValue6 = false;
        public string m_ColumnTaggedValueText6_Tag = "SourceCodeRepository";
        public bool m_ColumnTaggedValue7 = true;
        public string m_ColumnTaggedValueText7_Tag = "GMVCU_Team";
        public bool m_ColumnTaggedValue8 = true;
        public string m_ColumnTaggedValueText8_Tag = "GMVCU_SWCDD_NAME";
        public bool m_ColumnTaggedValue9 = true;
        public string m_ColumnTaggedValueText9_Tag = "GMVCU_SWCDD_LINK"; 
        public bool m_ColumnTaggedValue10 = true;
        public string m_ColumnTaggedValueText10_Tag = "GMVCU_Supplier";

        public string m_Value_Numbering = "";
        public string m_Value_COMPONENT_NAME = "";
        public string m_Value_LPS_ID = "";
        public string m_Value_Path = "";
        public string m_Value_EA_ELEMENT_GUID = "";
        public string m_Value_EA_ELEMENT_ID = "";
        public string m_Value_NOTE = "";
        public string m_Value_TaggedValue1 = "";
        public string m_Value_TaggedValue2 = "";
        public string m_Value_TaggedValue3 = "";
        public string m_Value_TaggedValue4 = "";
        public string m_Value_TaggedValue5 = "";
        public string m_Value_TaggedValue6 = "";
        public string m_Value_TaggedValue7 = "";
        public string m_Value_TaggedValue8 = "";
        public string m_Value_TaggedValue9 = "";
        public string m_Value_TaggedValue10 = "";


        public bool m_radioButtonFromCurrentPackage = false;
        public bool m_radioButtonFromCurrentDiagram = false;
        public bool m_radioButtonFromRoot = true;    
        public String m_textBoxCurrentPackage ="";


        public LPSItem_2()
        {
            Clear();
        }

        public void Clear(){
            m_Value_Numbering = "";
            m_Value_COMPONENT_NAME = "";
            m_Value_LPS_ID = "";
            m_Value_Path = "";
            m_Value_EA_ELEMENT_GUID = "";
            m_Value_EA_ELEMENT_ID = "";
            m_Value_NOTE = "";
            m_Value_TaggedValue1 = "";
            m_Value_TaggedValue2 = "";
            m_Value_TaggedValue3 = "";
            m_Value_TaggedValue4 = "";
            m_Value_TaggedValue5 = "";
            m_Value_TaggedValue6 = "";
            m_Value_TaggedValue7 = "";
            m_Value_TaggedValue8 = "";
            m_Value_TaggedValue9 = "";
            m_Value_TaggedValue10 = "";
            m_textBoxCurrentPackage ="";
        }

        public void Copy(LPSItem_2 c)
        {
            m_CreateLPS_By_TaggedValue = c.m_CreateLPS_By_TaggedValue;
            m_Main_LPS_Content = c.m_Main_LPS_Content;
            m_Filter_LPS_Content = c.m_Filter_LPS_Content;
            m_Filter_LPS_CheckBox = c.m_Filter_LPS_CheckBox;
            m_ProjectInterfaceExportOnSupplierInterfaceFolder = c.m_ProjectInterfaceExportOnSupplierInterfaceFolder;
            m_ColumnNumbering = c.m_ColumnNumbering;
            m_ColumnName = c.m_ColumnName;
            m_ColumnTaggedLPS_ID = c.m_ColumnTaggedLPS_ID;
            m_ColumnPath = c.m_ColumnPath;
            m_ColumnElementID = c.m_ColumnElementID;
            m_ColumnNotes = c.m_ColumnNotes;

            m_ColumnTaggedValue1 = c.m_ColumnTaggedValue1;
            m_ColumnTaggedValueText1_Tag = c.m_ColumnTaggedValueText1_Tag;
            m_ColumnTaggedValue2 = c.m_ColumnTaggedValue2;
            m_ColumnTaggedValueText2_Tag = c.m_ColumnTaggedValueText2_Tag;
            m_ColumnTaggedValue3 = c.m_ColumnTaggedValue3;
            m_ColumnTaggedValueText3_Tag = c.m_ColumnTaggedValueText3_Tag;
            m_ColumnTaggedValue4 = c.m_ColumnTaggedValue4;
            m_ColumnTaggedValueText4_Tag = c.m_ColumnTaggedValueText4_Tag;
            m_ColumnTaggedValue5 = c.m_ColumnTaggedValue5;
            m_ColumnTaggedValueText5_Tag = c.m_ColumnTaggedValueText5_Tag;
            m_ColumnTaggedValue6 = c.m_ColumnTaggedValue6;
            m_ColumnTaggedValueText6_Tag = c.m_ColumnTaggedValueText6_Tag;
            m_ColumnTaggedValue7 = c.m_ColumnTaggedValue7;
            m_ColumnTaggedValueText7_Tag = c.m_ColumnTaggedValueText7_Tag;
            m_ColumnTaggedValue8 = c.m_ColumnTaggedValue8;
            m_ColumnTaggedValueText8_Tag = c.m_ColumnTaggedValueText8_Tag;
            m_ColumnTaggedValue9 = c.m_ColumnTaggedValue9;
            m_ColumnTaggedValueText9_Tag = c.m_ColumnTaggedValueText9_Tag;
            m_ColumnTaggedValue10 = c.m_ColumnTaggedValue10;
            m_ColumnTaggedValueText10_Tag = c.m_ColumnTaggedValueText10_Tag;

            m_Value_Numbering = c.m_Value_Numbering;
            m_Value_COMPONENT_NAME = c.m_Value_COMPONENT_NAME;
            m_Value_LPS_ID = c.m_Value_LPS_ID;
            m_Value_Path = c.m_Value_Path;
            m_Value_EA_ELEMENT_GUID = c.m_Value_EA_ELEMENT_GUID;
            m_Value_EA_ELEMENT_ID = c.m_Value_EA_ELEMENT_ID;
            m_Value_NOTE = c.m_Value_NOTE;
            m_Value_TaggedValue1 = c.m_Value_TaggedValue1;
            m_Value_TaggedValue2 = c.m_Value_TaggedValue2;
            m_Value_TaggedValue3 = c.m_Value_TaggedValue3;
            m_Value_TaggedValue4 = c.m_Value_TaggedValue4;
            m_Value_TaggedValue5 = c.m_Value_TaggedValue5;
            m_Value_TaggedValue6 = c.m_Value_TaggedValue6;
            m_Value_TaggedValue7 = c.m_Value_TaggedValue7;
            m_Value_TaggedValue8 = c.m_Value_TaggedValue8;
            m_Value_TaggedValue9 = c.m_Value_TaggedValue9;
            m_Value_TaggedValue10 = c.m_Value_TaggedValue10;

            m_radioButtonFromCurrentPackage = c.m_radioButtonFromCurrentPackage;
            m_radioButtonFromCurrentDiagram = c.m_radioButtonFromCurrentDiagram;
            m_textBoxCurrentPackage = c.m_textBoxCurrentPackage;



        }
 
        public void AddValue_Numbering(String Number)
        {
            if (m_ColumnNumbering == true)
            {
                m_Value_Numbering = Number;
            }
        }

        public void AddValue_ComponentName(String Name)
        {
            m_Value_COMPONENT_NAME = Name;
        }


        public void AddValue_EA_Element(EA.Element elem, String Path)
        {
            m_Value_COMPONENT_NAME = elem.Name;

            if ((m_ColumnPath == true) && (Path != null))
            {
                m_Value_Path = Path;
            }

            if (m_ColumnElementID == true)
            {
                m_Value_EA_ELEMENT_GUID = elem.ElementGUID;
                m_Value_EA_ELEMENT_ID = elem.ElementID.ToString();
                //m_Value_EA_ELEMENT_ID = elem.ElementID.ToString();
            }

            if (m_ColumnNotes == true)
            {
                m_Value_NOTE = elem.Notes;
            }
        }

        public void AddValue_TaggedValue( EA.TaggedValue theTag)
        {

            if ((String.Equals(theTag.Name, m_Main_LPS_Content)) && (m_ColumnTaggedLPS_ID == true) && (m_Main_LPS_Content.Length > 0))
            {
                m_Value_LPS_ID = theTag.Value.TrimEnd('\r', '\n');
            }

            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText1_Tag)) && (m_ColumnTaggedValue1 == true) && (m_ColumnTaggedValueText1_Tag.Length > 0))
            {
                m_Value_TaggedValue1 = theTag.Value.TrimEnd('\r', '\n');
            }
            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText2_Tag)) && (m_ColumnTaggedValue2 == true) && (m_ColumnTaggedValueText2_Tag.Length > 0))
            {
                m_Value_TaggedValue2 = theTag.Value.TrimEnd('\r', '\n');
            }
            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText3_Tag)) && (m_ColumnTaggedValue3 == true) && (m_ColumnTaggedValueText3_Tag.Length > 0))
            {
                m_Value_TaggedValue3 = theTag.Value.TrimEnd('\r', '\n');
            }
            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText4_Tag)) && (m_ColumnTaggedValue4 == true) && (m_ColumnTaggedValueText4_Tag.Length > 0))
            {
                m_Value_TaggedValue4 = theTag.Value.TrimEnd('\r', '\n');
            }
            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText5_Tag)) && (m_ColumnTaggedValue5 == true) && (m_ColumnTaggedValueText5_Tag.Length > 0))
            {
                m_Value_TaggedValue5 = theTag.Value.TrimEnd('\r', '\n');
            }
            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText6_Tag)) && (m_ColumnTaggedValue6 == true) && (m_ColumnTaggedValueText6_Tag.Length > 0))
            {
                m_Value_TaggedValue6 = theTag.Value.TrimEnd('\r', '\n');
            }
            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText7_Tag)) && (m_ColumnTaggedValue7 == true) && (m_ColumnTaggedValueText7_Tag.Length > 0))
            {
                m_Value_TaggedValue7 = theTag.Value.TrimEnd('\r', '\n');
            }
            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText8_Tag)) && (m_ColumnTaggedValue8 == true) && (m_ColumnTaggedValueText8_Tag.Length > 0))
            {
                m_Value_TaggedValue8 = theTag.Value.TrimEnd('\r', '\n');
            }
            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText9_Tag)) && (m_ColumnTaggedValue9 == true) && (m_ColumnTaggedValueText9_Tag.Length > 0))
            {
                m_Value_TaggedValue9 = theTag.Value.TrimEnd('\r', '\n');
            }
            if ((String.Equals(theTag.Name, m_ColumnTaggedValueText10_Tag)) && (m_ColumnTaggedValue10 == true) && (m_ColumnTaggedValueText10_Tag.Length > 0))
            {
                m_Value_TaggedValue10 = theTag.Value.TrimEnd('\r', '\n');
            }
        }


    }
