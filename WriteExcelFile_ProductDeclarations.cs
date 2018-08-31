using System;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;


using System.IO;
using System.Collections;
using System.Collections.Generic;


//namespace WriteExcelFile
//{
    public class WriteExcelFile_ProductDeclarations : Form
    {
        String FileName;

        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;

        public WriteExcelFile_ProductDeclarations()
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

        public void WriteToFile(int iRow, int iColum, String Text)
        {
            xlWorkSheet.Cells[iRow, iColum] = Text;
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