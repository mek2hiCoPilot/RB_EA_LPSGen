using System;
using System.IO;
using System.Windows.Forms;

using System.Collections;
using System.Collections.Generic;

using System.Configuration;

using System.Text;
using System.Drawing;

namespace RB_EA_LPSGen
{
    /* Class to import an LPS from CSV to EA
     */
    public class LpsImport : EATreeWalk 
    {
        ProgressForm m_ProgressForm; // a global used progress popup
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation

        ReadExcelFile m_ReadExcelFile = new ReadExcelFile();
        private EAControl m_BaseCommands = new EAControl();

        private LPSItem m_LPSItem = new LPSItem();

        private ArrayList m_LPSList = new ArrayList();
        private ArrayList m_LPSFound = new ArrayList();
        private ArrayList m_LPS_DiagramElementList = new ArrayList();
        private ArrayList m_ExistInDiagram = new ArrayList();
        private EA.Diagram m_Import = null;

        int m_Diagram_Cx = 0;
        int m_Diagram_Cy = 0;
        int m_Diagram_Botton = 0;

        string m_ReportFileName = null;
        /* CTOR
         * Just to save the repository to work on.
         */
        public LpsImport(EA.Repository Repository) 
        {
            curRepo = Repository;
        }

        /* This is the main workhouse. On calling this function, a file dialog will be raised, allowing the
         * user to select a cvs file for import. Afterwards, the import will be started.
         * The CSV must contain at least the LPS and the GUID coloum. Each element will be identified by it's GUID
         * and the LPS ID is always updated.
         */
        public void doImport(LPSItem LPSItem)
        {
            m_Import = curRepo.GetCurrentDiagram();     // get current selected diagram
           
            m_ReportFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\Report_LPS_Import" + ".txt";
            m_BaseCommands.CreateReportFile(m_ReportFileName);

            m_LPS_DiagramElementList.Clear();
            m_LPSFound.Clear();

            LPSLayoutFormRead LpsForm;
            if (m_Import != null)
            {
               LpsForm = new LPSLayoutFormRead(LPSItem, m_Import.Name.ToString());
            } else {
               LpsForm = new LPSLayoutFormRead(LPSItem, null);
            }

            if( LpsForm != null)
            {
               // forward diagram name to dialog
               if (LpsForm.ShowDialog() == DialogResult.OK)
               {

                   m_LPSItem = LpsForm.Get_LPSLayoutData();

                   OpenFileDialog fDialog = new OpenFileDialog();

                   fDialog.Title = "Import LPS ...";
                   fDialog.Filter = "xls Files|*.xls|xlsx Files|*.xlsx";
                   fDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                   fDialog.CheckFileExists = true;
                   fDialog.CheckPathExists = true;

                   m_LPSList.Clear();

                   if (fDialog.ShowDialog() != DialogResult.OK)
                   {
                       MessageBox.Show(string.Format("Error opening: {0}", fDialog.FileName.ToString()));
                       return;
                   }

                   // raise progress popup
                   m_ProgressForm = new ProgressForm();
                   m_ProgressForm.vSetLineX(1, string.Format("Importing LPS from file {0}", fDialog.FileName));
                   m_ProgressForm.vSetLineX(2, "");
                   m_ProgressForm.vSetLineX(3, "");
                   m_ProgressForm.Update();
                   m_ProgressForm.Show();

 
                   m_ReadExcelFile.OpenFile(fDialog.FileName);
                   int iMaxRows = m_ReadExcelFile.GetMaxRows();
                   int iMaxColums = m_ReadExcelFile.GetMaxColums();

                   for (int iLoop = 2; iLoop <= iMaxRows; iLoop++)
                   {
                       LPSItem LPSData = new LPSItem();
                       LPSData.Copy(m_LPSItem);

                       LPSData = m_ReadExcelFile.ReadFromFile(iLoop, LPSData);

                       if(LPSData.m_Value_TaggedValue7.Equals("\\")) {
                           LPSData.m_Value_TaggedValue7 = "";
                       }

                       if (LPSData.m_Value_EA_ELEMENT_GUID.Length > 0)
                       {
                           m_LPSList.Add(LPSData);
                       }
                       m_ProgressForm.vUpdateProgress("Reading file: ", true);
                    }
                    m_ReadExcelFile.CloseFile();

                    if ((m_LPSItem.m_CreateLPS_By_TaggedValue == false) && (m_Import != null))
                    {
                        m_Diagram_Cx = m_Import.cx;
                        m_Diagram_Cy = m_Import.cy;

                        m_Diagram_Botton = 0;
                        // check diagramm: found elemts in diagram
                        foreach (EA.DiagramObject diagram in m_Import.DiagramObjects)
                        {
                            LPSItem LPSElement = new LPSItem();
                            LPSElement.m_Value_EA_ELEMENT_ID = diagram.ElementID.ToString();

                            if (m_Diagram_Botton > diagram.bottom )
                            {
                                m_Diagram_Botton = diagram.bottom;
                            }
                            int iB = diagram.bottom;
                            int iT = diagram.top;
                            int il = diagram.left;
                            int ir = diagram.right;
                            int iS = diagram.Sequence;
                            EA.ObjectType Type = diagram.ObjectType;
                            int iHash = diagram.GetHashCode();
                           object Style = diagram.Style; 
                            

                            m_LPS_DiagramElementList.Add(LPSElement);

                            m_ProgressForm.vUpdateProgress("Checking diagram: ", true);
                        }
                    }

                   // Iterate and export
                   //ProcessCompleteRepository(curRepo);


                   // compare lists and remove element, if element is exsisting 
                   foreach (LPSItem i1 in m_LPSList)
                   {

                       m_ProgressForm.vUpdateProgress("Updating database: ", true);

                       EA.Element EAElem = (EA.Element)curRepo.GetElementByGuid(i1.m_Value_EA_ELEMENT_GUID);
                       if (EAElem != null)
                       {
                           UpdateElement(EAElem, i1);
                           string ElementName = EAElem.Name; 
                           EAElem.Update();

                           // udate view it it is selected
                           if (m_LPSItem.m_CreateLPS_By_TaggedValue == false)
                           {
                               i1.m_Value_EA_ELEMENT_ID = EAElem.ElementID.ToString();
                               m_LPSFound.Add(i1);

                           }
                       }
                   }

 
                   if((m_LPSItem.m_CreateLPS_By_TaggedValue == false) && (m_Import != null))
                   {
                       // compare lists and remove element, if element is exsisting 
                       foreach (LPSItem i1 in m_LPS_DiagramElementList)
                       {
                           foreach (LPSItem i2 in m_LPSFound)
                           {
                               if (String.Equals(i1.m_Value_EA_ELEMENT_ID, i2.m_Value_EA_ELEMENT_ID))
                               {
                                   // update m_LPS_DiagramElementList
                                   i1.Copy(i2);

                                   // add object m_ExistInDiagram
                                   m_ExistInDiagram.Add(i1);

                                   // remove object from m_LPSFound
                                   m_LPSFound.Remove(i2);
                                   break;
                               }
                           }
                       }

                       int l = 50;
                       int r = 0;
                       int t = (m_Diagram_Botton * -1) + 40;
                       int b = 0;
                       string Path = "";
                       int iCounter = 0;
                       // add elements to diagram
                       foreach (LPSItem i in m_LPSFound)
                       {
                           
                           if (iCounter == 0)
                           {
                               Path = i.m_Value_Path;
                               iCounter++;
                           }
                           else
                           {

                               if (!(Path.Equals(i.m_Value_Path)))
                               {
                                   l = 50;
                                   t += 120;
                                   Path = i.m_Value_Path;
                               }
                               else
                               {
                                   l += 200;
                               }
                           }

                           b = t + 80;
                           r = l + 100;

                           // "l=200;r=400;t=200;b=600;"
                           String s = "l=" + l.ToString() + ";r=" + r.ToString() + ";t=" + t.ToString() + ";b=" + b.ToString(); 

                           EA.DiagramObject diagramObject = (EA.DiagramObject)m_Import.DiagramObjects.AddNew(s, "Component");

                           ObjectStyle Style = new ObjectStyle();
                           Style.BackgroundColor = System.Drawing.ColorTranslator.FromHtml("#FF0000"); // red
                           Style.FontColor = System.Drawing.ColorTranslator.FromHtml("#000000");
                           Style.LineColor = System.Drawing.ColorTranslator.FromHtml("#000000");
                           Style.LineWidth = 1; 
                         
                           
                           diagramObject.ElementID = int.Parse(i.m_Value_EA_ELEMENT_ID);
                           diagramObject.Style = Style.getEAStyle();
                           diagramObject.Update();
                                                     
                       }

                       // update diagram
                       m_Import.Update();
                       UpdateRootPkg(curRepo);
                   }
                   
                   
                   NotUsedElements();

                   // close progress popup
                   m_ProgressForm.Dispose();
                   MessageBox.Show(string.Format("Importing LPS is finished!\n\nYou can found the report here:\n{0}", m_ReportFileName)); 
                }
            }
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
                foreach (LPSItem i in m_LPSList)
                {
                    if (i.m_Value_EA_ELEMENT_GUID.Equals(elem.ElementGUID.ToString()))
                    {
                        UpdateElement ( elem, i);

                        // udate view it it is selected
                        if (m_LPSItem.m_CreateLPS_By_TaggedValue == false)
                        {
                            i.m_Value_EA_ELEMENT_ID = elem.ElementID.ToString();
                            m_LPSFound.Add(i);

                        }
                        m_LPSList.Remove(i);
                        elem.Update();
                        break;
                    }
                }

                // udate view it it is selected
                if (m_LPSItem.m_CreateLPS_By_TaggedValue == false)
                {

                    // update DiagramElementList 
                    foreach (LPSItem i2 in m_LPS_DiagramElementList)
                    {
                        if (i2.m_Value_EA_ELEMENT_ID.Equals(elem.ElementID.ToString()))
                        {
                            LPSItem LPSElement = new LPSItem();
                            LPSElement.m_Value_EA_ELEMENT_ID = elem.ElementID.ToString();
                            LPSElement.m_Value_COMPONENT_NAME = elem.Name;
  
                            int index = m_LPS_DiagramElementList.IndexOf(i2);
                            m_LPS_DiagramElementList.RemoveAt(index);
                            m_LPS_DiagramElementList.Insert(index, LPSElement);
                            break;
                        }
                    }
                }
            }
            // update progress
            if (m_LPSItem.m_CreateLPS_By_TaggedValue == true)
            {
                m_ProgressForm.vUpdateProgress("Writing date to EA model: ", true);
            }
            else
            {
                m_ProgressForm.vUpdateProgress("Checking EA model: ", true);
            }
        }

        public override void doWritePkgInfo(EA.Package pkg)
        {
        }

        public void NotUsedElements()
        {
            int iNumber = 1;
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "These entries are not found in the EA model:");
            foreach (LPSItem Element in m_LPSList)
            {
                m_BaseCommands.WriteToReportFile(m_ReportFileName, "(" + iNumber + ") " + Element.m_Value_COMPONENT_NAME + " " + Element.m_Value_EA_ELEMENT_GUID + ": " + Element.m_Value_Path);
                iNumber++;
            }

            if (m_LPSItem.m_CreateLPS_By_TaggedValue == false)
            {
                iNumber = 1;
                m_BaseCommands.WriteToReportFile(m_ReportFileName, "\nThese entries are in the diagram but not in the list:");
                foreach (LPSItem i1 in m_ExistInDiagram)
                {
                    foreach (LPSItem i2 in m_LPS_DiagramElementList)
                    {
                        if (i2.Equals(i1))
                        {
                            m_LPS_DiagramElementList.Remove(i2);
                            break;
                        }
                    }
                }
                foreach (LPSItem i2 in m_LPS_DiagramElementList)
                {
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "(" + iNumber + ") " + i2.m_Value_COMPONENT_NAME );
                    iNumber++;
                }


                iNumber = 1;
                m_BaseCommands.WriteToReportFile(m_ReportFileName, "\nThese entries are added to the diagram:");
                foreach (LPSItem Element in m_LPSFound)
                {
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "(" + iNumber + ") " + Element.m_Value_COMPONENT_NAME + ": " + Element.m_Value_Path);
                    iNumber++;
                }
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

        public void UpdateRootPkg(EA.Repository Repository)
        {
            // iterate over all pkg in that repository
            foreach (EA.Package model in Repository.Models)
            {
                // ToDo: not nice construct
                foreach (EA.Package pkg in model.Packages)
                {
                    pkg.Update();
                }
            }
        }

        public void UpdateElement(EA.Element elem, LPSItem i)
        {
            // update always tagged values
            if (i.m_ColumnTaggedLPS_ID == true)
            {
                TaggedVal.update(elem, i.m_CreateByTaggedValue_Tag, i.m_Value_LPS_ID, true, true);
            }

            //  string ProjectName = getProjectName();
            //                  if (ProjectName.Equals("GM-MY16"))
            {
                if (i.m_ColumnNotes == true)
                {
                    //                        elem.Notes = i.m_Value_NOTE;
                }
            }

            if (i.m_ColumnTaggedValue1 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText1_Tag, i.m_Value_TaggedValue1, true, true);
            }

            if (i.m_ColumnTaggedValue2 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText2_Tag, i.m_Value_TaggedValue2, true, true);
            }

            if (i.m_ColumnTaggedValue3 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText3_Tag, i.m_Value_TaggedValue3, true, true);
            }

            if (i.m_ColumnTaggedValue4 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText4_Tag, i.m_Value_TaggedValue4, true, true);
            }

            if (i.m_ColumnTaggedValue5 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText5_Tag, i.m_Value_TaggedValue5, true, true);
            }
            if (i.m_ColumnTaggedValue6 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText6_Tag, i.m_Value_TaggedValue6, true, true);
            }

            if (i.m_ColumnTaggedValue7 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText7_Tag, i.m_Value_TaggedValue7, true, true);
            }

            if (i.m_ColumnTaggedValue8 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText8_Tag, i.m_Value_TaggedValue8, true, true);
            }

            if (i.m_ColumnTaggedValue9 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText9_Tag, i.m_Value_TaggedValue9, true, true);
            }

            if (i.m_ColumnTaggedValue10 == true)
            {
                TaggedVal.update(elem, i.m_ColumnTaggedValueText10_Tag, i.m_Value_TaggedValue10, true, true);
            }
        }
    }
}