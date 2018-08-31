
using System;
using System.Drawing;
using System.Collections;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace RB_EA_LPSGen
{
    /* Class to export an LPS from EA to CVS
     */
    public class CreateNewElements : EATreeWalk 
    {
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation
        private EAControl m_BaseCommands = new EAControl();
        private ArrayList m_ProcessedIDs = new ArrayList();

        private SortedList m_ActualPkgPath = new SortedList();
        private SortedList m_UsedPkgPath = new SortedList();
        private SortedList m_Numeration  = new SortedList();

 
        private String m_PkgName = "Missing Adit";    // the name of the LPS view
  
        public const string SEPARTOR = ";";

        ReadExcelFile m_ReadExcelFile = new ReadExcelFile();
 
        private ArrayList m_LPS_ComponentList = new ArrayList();
        
        /* CTOR
         * Just to save the repository to work on.
         */
        public CreateNewElements(EA.Repository Repository) 
        {
            curRepo = Repository;
            m_BaseCommands.SetRepository(Repository);
            SetRepository(Repository);

        }

        /* Export an LPS from EA to CSV. The resulting csv will be saved as "LPS.csv" on desktop.
         */
        public void doCreate()
        {
            OpenFileDialog fDialog = new OpenFileDialog();

            fDialog.Title = "Import LPS ...";
            fDialog.Filter = "xls Files|*.xls";
            fDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            fDialog.CheckFileExists = true;
            fDialog.CheckPathExists = true;

 
            if (fDialog.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show(string.Format("Error opening: {0}", fDialog.FileName.ToString()));
                return;
            }

            m_ReadExcelFile.OpenFile(fDialog.FileName);
            int iMaxRows = m_ReadExcelFile.GetMaxRows();
            int iMaxColums = m_ReadExcelFile.GetMaxColums();

       //     for (int iLoop = 2; iLoop <= iMaxRows; iLoop++)
        //    {

                string Colum1 = m_ReadExcelFile.ReadFromFile(1, 1);
/*
                string Colum2 = m_ReadExcelFile.ReadFromFile(iLoop, 2);
                string Colum3 = m_ReadExcelFile.ReadFromFile(iLoop, 3);

                string Colum5 = m_ReadExcelFile.ReadFromFile(iLoop, 5);
  
 
           if (( (Colum2.Length == 0) &&  (Colum3.Length == 0)) && (Colum5.Length == 0))
*/
                {
                    m_LPS_ComponentList.Add(Colum1);
                }
      //      }



            // Iterate and export
            ProcessCompleteRepository(curRepo);
  
            m_ReadExcelFile.CloseFile();
          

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
 
        }

        public override void doWritePkgInfo(EA.Package pkg)
        {
            int iLevel = getLevel();
            m_BaseCommands.WriteToLog("doWritePkgInfo " + pkg.Name + "at level " +iLevel +"\"");

            if (pkg.Name.Equals(m_PkgName))
            {
                foreach (string i in m_LPS_ComponentList)
                {
        //           pkg.Elements.AddNew(i, "Component");
                }

                pkg.Update();

                foreach (EA.Element theElem in pkg.Elements)
                {
                    foreach (string i in m_LPS_ComponentList)
                    {
                        if (theElem.Name.Equals(i))
                        {
                            LPSItem LPSItem = new LPSItem();

                            TaggedVal.update(theElem, LPSItem.m_CreateByTaggedValue_Tag, "-199", true, true);
                            TaggedVal.update(theElem, LPSItem.m_ColumnTaggedValueText3_Tag, "", true, true);
                            TaggedVal.update(theElem, LPSItem.m_ColumnTaggedValueText6_Tag, "", true, true);
                            TaggedVal.update(theElem, LPSItem.m_ColumnTaggedValueText4_Tag, "false", true, true);
                            TaggedVal.update(theElem, LPSItem.m_ColumnTaggedValueText7_Tag, i, true, true);
                            TaggedVal.update(theElem, LPSItem.m_ColumnTaggedValueText2_Tag, "ADIT", true, true);
                            TaggedVal.update(theElem, LPSItem.m_ColumnTaggedValueText1_Tag, "", true, true);
                            TaggedVal.update(theElem, LPSItem.m_ColumnTaggedValueText5_Tag, "", true, true);
                           
                            theElem.Update();
                            break;

                         }
                    }
                }
            }
        }
    }
}