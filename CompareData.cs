using System;
using System.IO;
using System.Windows.Forms;

using System.Collections;
using System.Collections.Generic;


namespace RB_EA_LPSGen
{
    /* Class to import an LPS from CSV to EA
     */
    public class CompareData : EATreeWalk 
    {
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation
 
        ReadExcelFile m_ReadExcelFile = new ReadExcelFile();
        WriteExcelFile m_WriteExcelFile = new WriteExcelFile();

        private EAControl m_BaseCommands = new EAControl();


        private ArrayList m_DataList = new ArrayList();
        private ArrayList m_DataFound = new ArrayList();
        int m_FileLineNumer = 0;

        /* CTOR
         * Just to save the repository to work on.
         */
        public CompareData(EA.Repository Repository) 
        {
            curRepo = Repository;
        }

        /* This is the main workhouse. On calling this function, a file dialog will be raised, allowing the
         * user to select a cvs file for import. Afterwards, the import will be started.
         * The CSV must contain at least the LPS and the GUID coloum. Each element will be identified by it's GUID
         * and the LPS ID is always updated.
         */
        public void doCompare()
        {
            OpenFileDialog fDialog = new OpenFileDialog();

            fDialog.Title = "Compare data ...";
            fDialog.Filter = "xls Files|*.xls";
            fDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            fDialog.CheckFileExists = true;
            fDialog.CheckPathExists = true;

            m_DataList.Clear();
            m_DataFound.Clear();

            if (fDialog.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show(string.Format("Error opening: {0}", fDialog.FileName.ToString()));
                return;
            }

            m_ReadExcelFile.OpenFile(fDialog.FileName);


            string ExcelFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\Compare8" + ".xls";
            m_WriteExcelFile.OpenFile(ExcelFileName, null);

            int iMaxRows = m_ReadExcelFile.GetMaxRows();
            int iMaxColums = m_ReadExcelFile.GetMaxColums();

            for (int iLoop = 1; iLoop <= iMaxRows; iLoop++)
            {
                Data NewData = new Data();
                NewData.m_ReadData1 = m_ReadExcelFile.ReadFromFile(iLoop, 1);
                NewData.m_ReadData2 = m_ReadExcelFile.ReadFromFile(iLoop, 2);
          //      NewData.m_ReadData3 = m_ReadExcelFile.ReadFromFile(iLoop, 8);


         //       if (NewData.m_ReadData1.Length == 0)
                {
                    m_DataList.Add(NewData);
                }
            }
            // m_LpsName not found. Iterate over everything
            ProcessCompleteRepository(curRepo);

            m_ReadExcelFile.CloseFile();

           
            m_FileLineNumer = 2;
            foreach (Data data in m_DataList)
            {
                m_WriteExcelFile.WriteToFile(m_FileLineNumer, 1, data.m_ReadData1);
                m_WriteExcelFile.WriteToFile(m_FileLineNumer, 2, data.m_ReadData2);
                m_WriteExcelFile.WriteToFile(m_FileLineNumer, 3, data.m_ReadData3);
                m_WriteExcelFile.WriteToFile(m_FileLineNumer, 4, data.m_FoundData);
                m_WriteExcelFile.WriteToFile(m_FileLineNumer, 5, data.m_FoundName);
                m_WriteExcelFile.WriteToFile(m_FileLineNumer, 6, data.m_FoundPath);
  
                m_FileLineNumer++;

            }

            // close the file
            m_WriteExcelFile.SaveFile();

        //    NotUsedElements();
        }

        /* This is the overriden virtual from EATreeWalker. It is called on each package found during walk.
          * It will export the package to csv as "header=true".
          */
        public override void doWithPkg(EA.Package pkg)
        {
             
        }

        public override void doWithConnector(EA.Connector theConnector)
        {
        }

        /* This is the overriden virtual from EATreeWalker. It is called on each element found during walk.
         * It will export the element to csv if it is an LPS component.
         */
        public override void doWithElem(EA.Element elem)
        {

            m_BaseCommands.WriteToLog("doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", Type: " + elem.Type + "\n");

            if (((elem.Type == "Component")))
            {

                //   EA.Package pkg = GetUsedEAPackage();

                //    if (pkg != null)
                //    {
                //        EA.Element EAElement = pkg.Element;
                //       if (EAElement != null)
                //       {
   /*              
                                    foreach (EA.TaggedValue theTags in elem.TaggedValues)
                                    {
                                       if (String.Equals(theTags.Name, "GMMY16_LPS_ID"))
                                       {
                                           String LPS_ID = theTags.Value.TrimEnd('\r', '\n');
                                           if(LPS_ID.Length > 0 && (!LPS_ID.Equals("-99"))) { 
                                               foreach (Data data in m_DataList)
                                               {

                                                    if(String.Equals(data.m_ReadData1, LPS_ID)){
                                                        data.m_FoundData = LPS_ID;
                                                        data.m_FoundPath = getLevel_Path();
                                                        data.m_FoundName = elem.Name;

                                                        int index = m_DataList.IndexOf(data);
                                                        m_DataList.RemoveAt(index);
                                                        m_DataList.Insert(index, data);
  
                                                        fFound = true;
                                                        break;
                                                    }
                                               }

                                               if(fFound == false) {
                                                   Data NewData = new Data();
                                                   NewData.m_ReadData1 = LPS_ID;
                                                   NewData.m_FoundPath = getLevel_Path();
                                                   NewData.m_FoundName = elem.Name;
                                                   m_DataList.Add(NewData);
                                               }
                                           }
                                           break;
                                       }
                                    }
                 */

                foreach (Data data in m_DataList)
                {
                    if (data.m_ReadData2.Equals(elem.Name))
                    {
                       
                        data.m_FoundPath = getLevel_Path(2);
                        data.m_FoundName = elem.Name;

                        int index = m_DataList.IndexOf(data);
                        m_DataList.RemoveAt(index);
                        m_DataList.Insert(index, data);

                        break;
                    }
                }
            }

        }

        public override void doWritePkgInfo(EA.Package pkg)
        {
        }

        public void NotUsedElements()
        {

            foreach (String i1 in m_DataFound)
            {
                foreach (String i2 in m_DataList)
                {
                    if (i1.Equals(i2))
                    {
                        m_DataList.Remove(i2);
                        break;
                    }
                }
            }

            m_BaseCommands.WriteToLog("CheckList: Not found elements:\n");
            int iCounter = 1;
            foreach (String i2 in m_DataList)
            {
                m_BaseCommands.WriteToLog("not found (" + iCounter + "): " + i2);
                iCounter++;
            }

            m_BaseCommands.WriteToLog("CheckList: Found elements:\n");
            iCounter = 1;
            foreach (String i2 in m_DataFound)
            {
                m_BaseCommands.WriteToLog("found (" + iCounter + "): " + i2);
                iCounter++;
            }
        }


        /* Find first occurence of "seek" in "headers[]" and return coloum offset
         * @param headers[] : string array of csv coloum headers
         * @param header_count : number of csv coloumns (header[] entries) 
         * @param seek : csv coloum string to seek
         * @return : an int value, representing the coloumn number or "-1" if not found.
         */
        private int findFirstCsvOffset(string[] headers, int header_count, string seek)
        {
            for (int i = 0; i < header_count; i++)
            {
                if (String.Equals(headers[i], seek))
                {
                    return i;
                }
            }
            return -1;
        }

        class Data
        {
            public string m_ReadData1;
            public string m_ReadData2;
            public string m_ReadData3;
 
            public string m_FoundData;
            public string m_FoundPath;
            public string m_FoundName;


            public Data()
            {
                m_ReadData1 = "";
                m_ReadData2 = "";
                m_ReadData3 = "";
  
                m_FoundData = "";
                m_FoundPath = "";
                m_FoundName = "";
            }
        }
    }
}