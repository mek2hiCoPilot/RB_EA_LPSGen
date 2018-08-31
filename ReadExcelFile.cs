using System;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

//namespace ReadExcelFile
//{
    public partial class ReadExcelFile : Form
    {
        String FileName;

        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;
        Excel.Range range;


        int m_MaxColums;
        int m_MaxRows;
        public ReadExcelFile()
        {
            m_MaxColums = 0;
            m_MaxRows = 0;
        }

        public void OpenFile(String NewFileName)
        {
            FileName = NewFileName;
            object misValue = System.Reflection.Missing.Value;
   
            xlApp = new Excel.ApplicationClass();
            xlWorkBook = xlApp.Workbooks.Open(FileName, 0, true, 5, "", "", true, Microsoft.Office.Interop.Excel.XlPlatform.xlWindows, "\t", false, false, 0, true, 1, 0);
            xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);

            range = xlWorkSheet.UsedRange;
            m_MaxColums = range.Columns.Count;
            m_MaxRows = range.Rows.Count;
        }
        
        public int GetMaxColums() {
            return m_MaxColums;
        }

        public int GetMaxRows()  {
            return m_MaxRows;
        }

        public string ReadFromFile(int iRow, int iColum)
        {
            string RetVal = "";
            if ((iColum <= range.Columns.Count) && (iRow <= range.Rows.Count)) {
              
                if (((range.Cells[iRow, iColum] as Excel.Range).Value2) != null)
                {
                    RetVal = (string)(range.Cells[iRow, iColum] as Excel.Range).Value2.ToString();
                }
            }

            if (RetVal == null) {
                return "";
            } else {
                return RetVal;
            }
        }

        public LPSItem ReadFromFile(int iRow, LPSItem LPS)
        {
            int iColumn = 1;

            if (LPS.m_ColumnNumbering == true)
            {
                LPS.m_Value_Numbering = ReadFromFile(iRow,iColumn);
                iColumn++;
            }

            if (LPS.m_ColumnName == true)
            {
                LPS.m_Value_COMPONENT_NAME = ReadFromFile(iRow, iColumn);
                iColumn++;
            }

            if (LPS.m_ColumnTaggedLPS_ID == true)
            {
                LPS.m_Value_LPS_ID = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }
 
            if (LPS.m_ColumnPath == true)
            {
                LPS.m_Value_Path = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnElementID == true)
            {
                LPS.m_Value_EA_ELEMENT_GUID = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnNotes == true)
            {
                LPS.m_Value_NOTE = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue1 == true)
            {
                LPS.m_Value_TaggedValue1 = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue2 == true)
            {
                LPS.m_Value_TaggedValue2 = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue3 == true)
            {
                LPS.m_Value_TaggedValue3 = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue4 == true)
            {
                LPS.m_Value_TaggedValue4 = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue5 == true)
            {
                LPS.m_Value_TaggedValue5 = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue6 == true)
            {
                LPS.m_Value_TaggedValue6 = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue7 == true)
            {
                LPS.m_Value_TaggedValue7 = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }

            if (LPS.m_ColumnTaggedValue8 == true)
            {
                LPS.m_Value_TaggedValue8 = ReadFromFile(iRow, iColumn);
                iColumn ++;
            }
            if (LPS.m_ColumnTaggedValue9 == true)
            {
                LPS.m_Value_TaggedValue9 = ReadFromFile(iRow, iColumn);
                iColumn++;
            }

            if (LPS.m_ColumnTaggedValue10 == true)
            {
                LPS.m_Value_TaggedValue10 = ReadFromFile(iRow, iColumn);
                iColumn++;
            }
            return LPS;
        }


        public void CloseFile () 
        {
            xlWorkBook.Close(true, null, null);
            xlApp.Quit();

            releaseObject(xlWorkSheet);
            releaseObject(xlWorkBook);
            releaseObject(xlApp);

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
                MessageBox.Show("Unable to release the Object " + ex.ToString());
            }
            finally
            {
                GC.Collect();
            }
        }
    }
//}