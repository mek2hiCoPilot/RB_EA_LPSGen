using System;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;


using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;


//namespace WriteExcelFile
//{


    public interface WriteToFile
    {
        void WriteToFile(int iRow, int iColum, String Text);
        //void WriteToFile(int iRow, int iColum, String Text, String color);
    }

    public class WriteToFileData
    {
        int m_row;
        int m_Colum;
        String m_string;
        public WriteToFileData (int iRow, int iColum, String Text)
        {
            m_row = iRow;
            m_Colum = iColum;
            m_string = Text;
        }
        public override String ToString()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(m_row.ToString() + ","+m_Colum.ToString()+","+m_string);
            return sb.ToString(); 
        }

    }




public class Mock_WriteToFileClass : WriteToFile
{
    ArrayList m_ar = new ArrayList();


    WriteToFileData wtfd;


    
    public void WriteToFile(int iRow, int iColum, String iText)
    {
        wtfd = new WriteToFileData(iRow, iColum,iText);
        m_ar.Add(wtfd);

    }
    /*
    public bool compareToExpected(int eRow, int eColum, String eText)
    {
        if (m_row == eRow && m_Colum == eColum && m_string.Equals(eText))
        {
            return true;
        }
        else
        {
            return false;
        }

    } */


    public override string ToString()
    {

        var sb = new System.Text.StringBuilder();
        for (short i=0; i< m_ar.Count; i++ )
        {
            sb.AppendLine(m_ar[i].ToString());



        }
        return sb.ToString();
    }
}
public class WriteExcelFile : Form, WriteToFile
{
        String FileName;

        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;

        public WriteExcelFile()
        {

        }
        public void OpenFile(String NewFileName)
        {
            FileName = NewFileName;
            object misValue = System.Reflection.Missing.Value;

            xlApp = new Excel.ApplicationClass();
            xlWorkBook = xlApp.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
        }

        public void OpenFile(String NewFileName, LPSItem_2 LPS)
        {
            FileName = NewFileName;
            object misValue = System.Reflection.Missing.Value;

            xlApp = new Excel.ApplicationClass();
            xlWorkBook = xlApp.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            if (LPS != null)
            {
                // set the width of the columns
                int iColumn = 1;
                if (LPS.m_ColumnNumbering == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 13;
                    iColumn++;
                }

                ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 30;
                iColumn++;

                if (LPS.m_ColumnTaggedLPS_ID == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 16;
                    iColumn++;
                }

                if (LPS.m_ColumnPath == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 110;
                    iColumn++;
                }
                if (LPS.m_ColumnElementID == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 40;
                    iColumn++;
                }
                if (LPS.m_ColumnNotes == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 70;
                    iColumn++;
                }

                if (LPS.m_ColumnTaggedValue1 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue2 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue3 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue4 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue5 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue6 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue7 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue8 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue9 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue10 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
            }
        }
        public void OpenFile(String NewFileName, LPSItem LPS)
        {
            FileName = NewFileName;
            object misValue = System.Reflection.Missing.Value;

            xlApp = new Excel.ApplicationClass();
            xlWorkBook = xlApp.Workbooks.Add(misValue);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            if (LPS != null)
            {
                // set the width of the columns
                int iColumn = 1;
                if (LPS.m_ColumnNumbering == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 13;
                    iColumn++;
                }

                ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 30;
                iColumn++;

                if (LPS.m_ColumnTaggedLPS_ID == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 16;
                    iColumn++;
                }

                if (LPS.m_ColumnPath == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 110;
                    iColumn++;
                }
                if (LPS.m_ColumnElementID == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 40;
                    iColumn++;
                }
                if (LPS.m_ColumnNotes == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 70;
                    iColumn++;
                }

                if (LPS.m_ColumnTaggedValue1 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue2 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue3 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue4 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue5 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue6 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue7 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue8 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue9 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
                if (LPS.m_ColumnTaggedValue10 == true)
                {
                    ((Excel.Range)xlWorkSheet.Columns[iColumn, Type.Missing]).ColumnWidth = 20;
                    iColumn++;
                }
            }
        }

        public void WriteToFile(int iRow, int iColum, String Text)
        {
            xlWorkSheet.Cells[iRow, iColum] = Text;
        }

        public void WriteToFile(int iRow, bool fWriteHeadline, LPSItem_2 LPS)
        {
            int iColumn = 1;

            if (LPS.m_ColumnNumbering == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "Number";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_Numbering;
                }
                iColumn++;
            }

            if (LPS.m_ColumnName == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "Object Heading";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_COMPONENT_NAME;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedLPS_ID == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Main_LPS_Content;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_LPS_ID;
                }
                iColumn++;
            }
            if (LPS.m_ColumnPath == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "EA Element PATH";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_Path;
                }
                iColumn++;
            }

            if (LPS.m_ColumnElementID == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "EA Element ID";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_EA_ELEMENT_GUID;
                }
                iColumn++;
            }

            if (LPS.m_ColumnNotes == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "NOTES";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_NOTE;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue1 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText1_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue1;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue2 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText2_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue2;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue3 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText3_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue3;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue4 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText4_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue4;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue5 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText5_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue5;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue6 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText6_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue6;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue7 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText7_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue7;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue8 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText8_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue8;
                }
                iColumn++;
            }
            if (LPS.m_ColumnTaggedValue9 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText9_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue9;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue10 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText10_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue10;

                }
                iColumn++;
            }
        }

        public void WriteToFile(int iRow, bool fWriteHeadline, LPSItem LPS)
        {
            int iColumn = 1;
            
            if (LPS.m_ColumnNumbering == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "Number";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_Numbering;
                }
                iColumn++;
            }

            if (LPS.m_ColumnName == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "Object Heading";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_COMPONENT_NAME;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedLPS_ID == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_CreateByTaggedValue_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_LPS_ID;
                }
                iColumn ++;
            }
            if (LPS.m_ColumnPath == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "EA Element PATH";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_Path;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnElementID == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "EA Element ID";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_EA_ELEMENT_GUID;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnNotes == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = "NOTES";
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_NOTE;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue1 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText1_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue1;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue2 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText2_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue2;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue3 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText3_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue3;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue4 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText4_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue4;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue5 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText5_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue5;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue6 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText6_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue6;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue7 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText7_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue7;
                }
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue8 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText8_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue8;
                }
                iColumn ++;
            }
            if (LPS.m_ColumnTaggedValue9 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText9_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue9;
                }
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue10 == true)
            {
                if (fWriteHeadline == true)
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_ColumnTaggedValueText10_Tag;
                }
                else
                {
                    xlWorkSheet.Cells[iRow, iColumn] = LPS.m_Value_TaggedValue10;

                }
                iColumn++;
            }
        }
       
        public void SaveFile () 
        {
            object misValue = System.Reflection.Missing.Value;
            xlWorkBook.SaveAs(FileName, Excel.XlFileFormat.xlWorkbookNormal, misValue, misValue, misValue, misValue, Excel.XlSaveAsAccessMode.xlExclusive, misValue, misValue, misValue, misValue, misValue);
            xlWorkBook.Close(true, misValue, misValue);
            xlApp.Quit();

            releaseObject(xlWorkSheet);
            releaseObject(xlWorkBook);
            releaseObject(xlApp);

            MessageBox.Show("Excel file created , you can find the file " + FileName); //c:\\csharp-Excel.xls");
        }

        private void releaseObject(object obj)
        {
            try
            {
                System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                obj = null;
            }
            catch (Exception ex)
            {
                obj = null;
                MessageBox.Show("Exception Occured while releasing object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
    }
//}