
using System;
using System.Drawing;
using System.Collections;
using System.Windows.Forms;
using System.IO;
using System.Text;
using System.Globalization;

namespace RB_EA_LPSGen
{

    public class EAElemetDescription
    {
        public string UsedPackage;
        public string UsedPath;

        public EA.Element EAElement;
        public EAElemetDescription(EA.Element elem)
        {
            EAElement = elem;
            EAElement.Update();
        }
    }


    /* Class to export an LPS from EA to CVS
     */
    public class ExportDiagramInfo : EATreeWalk 
    {
        ProgressForm m_ProgressForm; // a global used progress popup
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation
        private EAControl m_BaseCommands = new EAControl();

        private SortedList m_LinkList = new SortedList();
        private SortedList m_ComponentList = new SortedList();
        private ArrayList m_DiagramElementList = new ArrayList();

        string m_ReportFileName = null;

        bool m_IsPkgChecked = false;
         /* CTOR
         * Just to save the repository to work on.
         */
        public ExportDiagramInfo(EA.Repository Repository) 
        {
            curRepo = Repository;
            
            // get current selected pkg
            EA.Package pkg;
            pkg = this.curRepo.GetTreeSelectedPackage();

            m_BaseCommands.SetRepository(Repository);
            SetRepository(Repository);
        }

        /* Export an LPS from EA to CSV. The resulting csv will be saved as "LPS.csv" on desktop.
         */
        public void doIt()
        {
            m_ComponentList.Clear();
            m_DiagramElementList.Clear();

            // get current selected pkg
            EA.Package pkg;
            pkg = this.curRepo.GetTreeSelectedPackage();

             ExportDiagramInfoLayout InfoLayout = new ExportDiagramInfoLayout(pkg.Name.ToString());

             if (InfoLayout.ShowDialog() == DialogResult.OK)
             {

                 m_ReportFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\Report_ExportDiagramInfo" + ".txt";
                 m_BaseCommands.CreateReportFile(m_ReportFileName);

                 // raise progress popup
                 m_ProgressForm = new ProgressForm();
                 m_ProgressForm.vSetLineX(1, string.Format("Exporting diagram infos from \"{0}\"", pkg.Name));
                 m_ProgressForm.vSetLineX(2, "");
                 m_ProgressForm.vSetLineX(3, "");
                 m_ProgressForm.Update();
                 m_ProgressForm.Show();
                 m_ProgressForm.vUpdateProgress("Reading Diagrams: ", true);

                 // Iterate 
                 m_IsPkgChecked = false;
                 ProcessAllPkgs(pkg);
                 m_IsPkgChecked = true;

                 // Iterate over everything to found the path of the elements
                 ProcessCompleteRepository(curRepo);

                 // Write report
                 WriteReport();

                 // Messagebox finished
                 MessageBox.Show(string.Format("Exporting of diagram infos is finished!\n\nYou can found the report here:\n{0}", m_ReportFileName));

                 // close progress popup
                 m_ProgressForm.Dispose();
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
            m_BaseCommands.WriteToLog("doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", Type: " + elem.Type + ", locked: " +elem.Locked.ToString()+ "\n");
         //    m_BaseCommands.WriteToReportFile(m_ReportFileName, "doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", ElementID:" + elem.ElementID + ", Type: " + elem.Type + ", locked: " + elem.Locked.ToString());


            if (m_IsPkgChecked == false)
            {
                foreach (EA.Diagram diagram in elem.Diagrams)
                {
                    CheckDiagram CheckMyDiagram = new CheckDiagram();
                    DiagramDescription DiagramInfo = CheckMyDiagram.CheckNewDiagram(curRepo, diagram, elem.Name, getLevel_Path(2), m_LinkList, m_ComponentList);
                    m_DiagramElementList.Add(DiagramInfo);
                    m_ProgressForm.vUpdateProgress("Reading Diagrams: ", true);

                }
            }

            // reset lock mode
            elem.Locked = false;

   //         m_BaseCommands.WriteToReportFile(m_ReportFileName, "doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", Type: " + elem.Type + ", locked: " + elem.Locked.ToString());

            if (m_ComponentList.ContainsKey(elem.ElementID.ToString()) && (elem.Locked == false))
            {
                EAElemetDescription EAElement = new EAElemetDescription(elem);

                EAElement.UsedPath = getLevel_Path(2);
     //           m_BaseCommands.WriteToReportFile(m_ReportFileName, "  " + EAElement.UsedPath +  "Element: " + elem.Name );

                int iIndex = m_ComponentList.IndexOfKey(elem.ElementID.ToString());
                m_ComponentList.SetByIndex(iIndex, EAElement);
                
            }


            foreach (EA.Connector theConnector in elem.Connectors)
            {
        //        m_BaseCommands.WriteToReportFile(m_ReportFileName, "doWithElem: ConnectorID: " + theConnector.ConnectorID.ToString() + ", DiagrammID:" + theConnector.DiagramID.ToString() + ", ClientID:" + theConnector.ClientID.ToString() + ", SupplierID: " + theConnector.SupplierID.ToString());
                
                if (m_LinkList.ContainsKey(theConnector.ConnectorID.ToString()))
                {
                    int iIndex = m_LinkList.IndexOfKey(theConnector.ConnectorID.ToString());
                    m_LinkList.SetByIndex(iIndex, theConnector);
                }

            }

            m_ProgressForm.vUpdateProgress("Searching: ", true);


         }

        public override void doWritePkgInfo(EA.Package pkg)
        {
            int iLevel = getLevel();
            m_BaseCommands.WriteToLog("doWritePkgInfo " + pkg.Name + "at level " + iLevel + "\"");

            CheckDiagram CheckMyDiagram = new CheckDiagram();
            if (m_IsPkgChecked == false)
            {
                foreach (EA.Diagram diagram in pkg.Diagrams)
                {
                    DiagramDescription DiagramInfo = CheckMyDiagram.CheckNewDiagram(curRepo, diagram, pkg.Name, getLevel_Path(2), m_LinkList, m_ComponentList);
                    m_DiagramElementList.Add(DiagramInfo);
                    m_ProgressForm.vUpdateProgress("Reading Diagrams: ", true);
                }
            }
        }

 
        public bool IsComponentInList(String ComponentID)
        {
            if (m_ComponentList.ContainsKey(ComponentID)) 
            {
               return true;
            }
            return false;
        }


        public bool IsLinkInList(String ComponentID)
        {
            if (m_LinkList.ContainsKey(ComponentID))
            {
                return true;
            }
            return false;
        }

        // write report
        public void WriteReport()
        {

            foreach (DiagramDescription theDescription in m_DiagramElementList)
            {

                m_BaseCommands.WriteToReportFile(m_ReportFileName, "\n============================================================ ");
                m_BaseCommands.WriteToReportFile(m_ReportFileName, theDescription.Path + "->" + theDescription.Package + ": " + theDescription.DiagramName + ", Created: " + theDescription.DiagramCreated + ", Author: " + theDescription.DiagramAuthor + ", Modified " + theDescription.DiagramModified);
                m_BaseCommands.WriteToReportFile(m_ReportFileName, "============================================================ ");

                IList ComponentsList = theDescription.m_DiagramElementsList.GetKeyList();

                foreach (String ComponentID in ComponentsList)
                {

                    if (m_ComponentList.ContainsKey(ComponentID))
                    {

                        int iIndex = m_ComponentList.IndexOfKey(ComponentID);
                        EAElemetDescription EAElement = (EAElemetDescription)m_ComponentList.GetByIndex(iIndex);
                        
                        if (EAElement != null)
                        {
                            m_BaseCommands.WriteToReportFile(m_ReportFileName, "  " + EAElement.UsedPath + ": " + EAElement.EAElement.Name);

                            foreach (EA.Connector theConnector in EAElement.EAElement.Connectors)
                            {
                                if (theDescription.m_DiagramLinkList.ContainsKey(theConnector.ConnectorID.ToString()))
                                {

                                    EA.Element Client = (EA.Element)curRepo.GetElementByID(theConnector.ClientID);
                                    if (Client.ElementID.Equals(EAElement.EAElement.ElementID))
                                    {
                                        EA.Element Supplier = (EA.Element)curRepo.GetElementByID(theConnector.SupplierID);
                                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "  --> Link from " + Client.Name.ToString() + " to " + Supplier.Name.ToString());
                                    }
                                }
                            }
                        }
                    }

                    m_ProgressForm.vUpdateProgress("Writing report: ", true);
                }
                
            }
        }
    }
}