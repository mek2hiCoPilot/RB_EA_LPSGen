
using System;
using System.Drawing;
using System.Collections;
using System.Windows.Forms;
using System.IO;
using System.Text;
using System.Globalization;

namespace RB_EA_LPSGen
{

    public class CheckDatabaseDescription
    {
        public bool fReportCheckedDiagrams = true;
        public bool fReportUnusedElements = true;
        public bool fDeleteUnusedElements = true;
        public bool fReportUnusedConnectors = true;
        public bool fDeleteUnusedConnectors = true;
    }

    /* Class to export an LPS from EA to CVS
     */
    public class CheckDatabase : EATreeWalk 
    {
        ProgressForm m_ProgressForm; // a global used progress popup
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation
        private EAControl m_BaseCommands = new EAControl();

        private SortedList m_LinkList = new SortedList();
        private SortedList m_ComponentList = new SortedList();
        private ArrayList m_FoundUnusedLinkList = new ArrayList();

        private CheckDatabaseDescription m_CheckDatabaseDescription = null;
     
        string m_ReportFileName = null;

        bool m_CheckDiagrams = false;
        bool m_CheckElements = false;
        int m_NumberFoundDiagram;
        int m_NumberFoundUnusedElements;
        int m_NumberFoundDeletedElements;
        int m_NumberFoundUnusedConnectors;

        /* CTOR
         * Just to save the repository to work on.
         */
        public CheckDatabase(EA.Repository Repository) 
        {
            curRepo = Repository;
            
            // get current selected pkg
            EA.Package pkg;
            pkg = this.curRepo.GetTreeSelectedPackage();

            m_BaseCommands.SetRepository(Repository);
            SetRepository(Repository);
            
            m_CheckDiagrams = false;
            m_CheckElements = false;
            
            m_NumberFoundDiagram = 1;
            m_NumberFoundUnusedElements = 1;
            m_NumberFoundDeletedElements = 1;
            m_NumberFoundUnusedConnectors = 1;
            
            m_CheckDatabaseDescription = new CheckDatabaseDescription();

        }

        /* Export an LPS from EA to CSV. The resulting csv will be saved as "LPS.csv" on desktop.
         */
        public void doIt()
        {

            m_LinkList.Clear();
            m_ComponentList.Clear();
            m_FoundUnusedLinkList.Clear();

            // get current selected pkg
            EA.Package pkg;
            pkg = this.curRepo.GetTreeSelectedPackage();


            CheckDatabaseLayout Layout = new CheckDatabaseLayout(pkg.Name.ToString());

            // forward diagram name to dialog
            if (Layout.ShowDialog() == DialogResult.OK)
            {
                m_CheckDatabaseDescription = Layout.GetDatabaseLayoutData();

                m_ReportFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\Report_CheckDatabase" + ".txt";
                m_BaseCommands.CreateReportFile(m_ReportFileName);

                // raise progress popup
                m_ProgressForm = new ProgressForm();
                m_ProgressForm.vSetLineX(1, string.Format("Check database in \"{0}\"", pkg.Name));
                m_ProgressForm.vSetLineX(2, "");
                m_ProgressForm.vSetLineX(3, "");
                m_ProgressForm.Update();
                m_ProgressForm.Show();
                m_ProgressForm.vUpdateProgress("Reading all Diagramms: ", true);

                // Iterate over everything to found elements in diagramms
                if (m_CheckDatabaseDescription.fReportCheckedDiagrams == true)
                {
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "Overview checked Diagrams\n");
                }
                m_CheckDiagrams = true;
                m_CheckElements = false;
             //  ProcessAllPkgs(pkg);
                ProcessCompleteRepository(curRepo);
        
                if ((m_CheckDatabaseDescription.fReportUnusedElements == true) || (m_CheckDatabaseDescription.fReportUnusedConnectors == true))
                {
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "\nOverview unused Elements / Connectors\n");
                }
               
                // Iterate 
                m_CheckDiagrams = false;
                m_CheckElements = true;
                ProcessAllPkgs(pkg);

                // Messagebox finished
                MessageBox.Show(string.Format("Checking database is finished!\n\nYou can found the report here:\n{0}", m_ReportFileName));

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

            if (m_CheckDiagrams == true)
            {
                foreach (EA.Diagram diagram in elem.Diagrams)
                {
                    CheckDiagram CheckMyDiagram = new CheckDiagram();
                    DiagramDescription  DiagramInfo = CheckMyDiagram.CheckNewDiagram(curRepo, diagram, elem.Name, getLevel_Path(2), m_LinkList, m_ComponentList);
                    if (m_CheckDatabaseDescription.fReportCheckedDiagrams == true)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "(" + m_NumberFoundDiagram + ") Diagram: " + DiagramInfo.Path + "->" + diagram.Name + ", DiagramID: " + diagram.DiagramID + ", Created: " + DiagramInfo.DiagramCreated + ", Author: " + diagram.Author + ", Modified " + DiagramInfo.DiagramModified);
                        m_NumberFoundDiagram++;
                    }

                    m_ProgressForm.vUpdateProgress("Reading Diagrams: ", true);
                }
            }
            
            if (m_CheckElements == true)
            {
                m_BaseCommands.WriteToLog("doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", Type: " + elem.Type + ", locked: " + elem.Locked.ToString() + "\n");
                //    m_BaseCommands.WriteToReportFile(m_ReportFileName, "doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", ElementID:" + elem.ElementID + ", Type: " + elem.Type + ", locked: " + elem.Locked.ToString());

                // reset lock mode
                elem.Locked = false;

                //         m_BaseCommands.WriteToReportFile(m_ReportFileName, "doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", Type: " + elem.Type + ", locked: " + elem.Locked.ToString());



                if (!m_ComponentList.ContainsKey(elem.ElementID.ToString()))
                {
                    if (m_CheckDatabaseDescription.fReportUnusedElements == true)
                    {
                        if ((m_CheckDatabaseDescription.fDeleteUnusedElements == true) && (elem.Type != "Component") && (elem.Type != "Interface") && (elem.Type != "UMLDiagram"))
                        {
                            m_BaseCommands.WriteToReportFile(m_ReportFileName, "  Remove element (" + m_NumberFoundDeletedElements + "): " + getLevel_Path(2) + "->" + elem.Name + "(" + elem.Type.ToString() + ")");
                            m_NumberFoundDeletedElements++;
                        }
                        else
                        {
                            m_BaseCommands.WriteToReportFile(m_ReportFileName, "  Unused element (" + m_NumberFoundUnusedElements + "): " + getLevel_Path(2) + "->" + elem.Name + "(" + elem.Type.ToString() + ")");
                            m_NumberFoundUnusedElements++;
                        }


                        if ((m_CheckDatabaseDescription.fDeleteUnusedElements == true) && (elem.Type != "Component") && (elem.Type != "Interface") && (elem.Type != "UMLDiagram") && (elem.Type != "Requirement")) 
                        {
                            setDeleteElement(true);
                        }
                    }
                }

                bool fElementIsWritten = false;
                SortedList ConnectorList = new SortedList();
                short iIndex = 0;

                foreach (EA.Connector theConnector in elem.Connectors)
                {
                    //        m_BaseCommands.WriteToReportFile(m_ReportFileName, "doWithElem: ConnectorID: " + theConnector.ConnectorID.ToString() + ", DiagrammID:" + theConnector.DiagramID.ToString() + ", ClientID:" + theConnector.ClientID.ToString() + ", SupplierID: " + theConnector.SupplierID.ToString());
                    if (!m_LinkList.ContainsKey(theConnector.ConnectorID.ToString()))
                    {
                        if (fElementIsWritten == false)
                        {
                            if ((m_CheckDatabaseDescription.fReportUnusedConnectors == true) && (!m_FoundUnusedLinkList.Contains(theConnector.ConnectorID)))
                            {
                                m_BaseCommands.WriteToReportFile(m_ReportFileName, "  Element with unused connectors: " + getLevel_Path(2) + "->" + elem.Name + "(" + elem.Type.ToString() + ")" );
                            }
                            fElementIsWritten = true;
                        }

                        if ((m_CheckDatabaseDescription.fReportUnusedConnectors == true) && (!m_FoundUnusedLinkList.Contains(theConnector.ConnectorID)))
                        {
                            EA.Element client = (EA.Element)curRepo.GetElementByID(theConnector.ClientID);
                            EA.Element supplier  = (EA.Element)curRepo.GetElementByID(theConnector.SupplierID);

                            if (m_CheckDatabaseDescription.fDeleteUnusedConnectors == true) 
                            {
                                m_BaseCommands.WriteToReportFile(m_ReportFileName, "  --> Remove Connector (" + m_NumberFoundUnusedConnectors + "): " + theConnector.ConnectorID.ToString() + ", ClientID:" + theConnector.ClientID.ToString() + " (" + client.Name + "), SupplierID: " + theConnector.SupplierID.ToString() + "(" + supplier.Name + ")");
                            }
                            else
                            {
                                m_BaseCommands.WriteToReportFile(m_ReportFileName, "  --> Found unused Connector (" + m_NumberFoundUnusedConnectors + "): " + theConnector.ConnectorID.ToString() + ", ClientID:" + theConnector.ClientID.ToString() + " (" + client.Name + "), SupplierID: " + theConnector.SupplierID.ToString() + "(" + supplier.Name + ")");
                            }
                            m_NumberFoundUnusedConnectors++;
                            m_FoundUnusedLinkList.Add(theConnector.ConnectorID);
                        }

                        if (m_CheckDatabaseDescription.fDeleteUnusedConnectors == true)
                        {
                            DeleteConnector(theConnector);
                        }
                    }
                    iIndex++;
                }

                elem.Update();
               
                m_ProgressForm.vUpdateProgress("Searching: ", true);

            }
         }

        public override void doWritePkgInfo(EA.Package pkg)
        {
            int iLevel = getLevel();
            m_BaseCommands.WriteToLog("doWritePkgInfo " + pkg.Name + "at level " + iLevel + "\"");

            if (m_CheckDiagrams == true)
            {
                foreach (EA.Diagram diagram in pkg.Diagrams)
                {
                    CheckDiagram CheckMyDiagram = new CheckDiagram();
                    DiagramDescription DiagramInfo = CheckMyDiagram.CheckNewDiagram(curRepo, diagram, pkg.Name, getLevel_Path(2), m_LinkList, m_ComponentList);

                    if (m_CheckDatabaseDescription.fReportCheckedDiagrams == true)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "(" + m_NumberFoundDiagram + ") Diagram: " + DiagramInfo.Path + "->" + diagram.Name + ", DiagramID: " + diagram.DiagramID + ", Created: " + DiagramInfo.DiagramCreated + ", Author: " + diagram.Author + ", Modified " + DiagramInfo.DiagramModified);
                        m_NumberFoundDiagram++;
                    }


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


        public void DeleteConnector(EA.Connector con)
        {
            EA.Element client = (EA.Element)curRepo.GetElementByID(con.ClientID);
          
            short i = 0;
            foreach (EA.Connector actLink in client.Connectors)
            {
                if (actLink.ConnectorID == con.ConnectorID)
                {
                    client.Connectors.Delete(i);
                }
                i++;
            }
        }
    }
}