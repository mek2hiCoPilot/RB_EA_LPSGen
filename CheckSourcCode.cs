using System.Windows.Forms;
using System;
using System.Globalization;
using System.IO;
using System.Xml;

namespace RB_EA_LPSGen
{
    public class CheckSourceCode : EATreeWalk
    {
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation
        ProgressForm m_ProgressForm; // a global used progress popup

        public enum enChoice
        {
            Default = 0,
            Interfaces = 1,
            ProductDescriptions = 2,

            FoundText = 5,
        }
        string m_ReportFileName = null;
        private EAControl m_BaseCommands = new EAControl();

        string m_Path;
        string m_Check;

        enChoice m_Selected = enChoice.Default;
       
        public CheckSourceCode(EA.Repository Repository)
        {
            this.curRepo = Repository;
        }
        /* Maintain tagged values.
         * This function offers to create, update, delete and rename tagged values.
         * 
         * @param Repository: the EA repository to work on.
         */
        public void doIt()
        {
            m_ReportFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\Report_Check_Source_Code" + ".txt";
            m_BaseCommands.CreateReportFile(m_ReportFileName);

            // get current selected pkg
            EA.Package pkg;
            pkg = this.curRepo.GetTreeSelectedPackage();

            if (pkg != null)
            {
                FolderBrowserDialog fDialog = new FolderBrowserDialog();
                fDialog.Description = "Get Path ...";
                fDialog.SelectedPath = @"C:\";
                
                if (fDialog.ShowDialog() != DialogResult.OK)
                {
                    MessageBox.Show(string.Format("Error opening: {0}", fDialog.SelectedPath.ToString()));
                    return;
                }
                m_Path = fDialog.SelectedPath.ToString();
                // show tag maintenance dialog
                CheckSourceCodeForm dialog = new CheckSourceCodeForm();
                dialog.setPath(m_Path);
                dialog.setCheck("..." );

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    m_Selected = dialog.getChecked();
                    m_Check = dialog.getCheck();

                    // raise progress popup
                    m_ProgressForm = new ProgressForm();
                    m_ProgressForm.vSetLineX(1, string.Format("Searching last changes in {0}", pkg.Name));
                    m_ProgressForm.vSetLineX(2, "");
                    m_ProgressForm.vSetLineX(3, "");
                    m_ProgressForm.Update();
                    m_ProgressForm.Show();

                    if (m_Selected == enChoice.Interfaces)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found Interfaces");
                    }
                    else if (m_Selected == enChoice.ProductDescriptions)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found ProductDescriptions");
                    }
                    else if (m_Selected == enChoice.FoundText)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Check " + m_Check);
                    }

                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "Path: " + m_Path);
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "Package: " + pkg.Name);
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "");

                    DirSearch(m_Path);
     //               ProcessAllPkgs(pkg);

                    // close progress popup
                    m_ProgressForm.Dispose();
                    MessageBox.Show(string.Format("Searching of last changes is finished!\n\nYou can found the report here:\n{0}", m_ReportFileName)); 
                }
            }
            else
            {
                MessageBox.Show("Please select a package as start!");
            }
        }

        void DirSearch(string sDir)
        {
            try
            {
                foreach (string f in Directory.GetFiles(sDir))
                {
                    CheckXML_File(f);
                }
                
                foreach (string d in Directory.GetDirectories(sDir))
                {
                    foreach (string f in Directory.GetFiles(d))
                    {
                        CheckXML_File(f);
                    }
                    DirSearch(d);
                }
            }
            catch (System.Exception excpt)
            {
                Console.WriteLine(excpt.Message);
            }
        }

        void CheckXML_File(string f)
        {
            if (f.Contains(".xml"))
            {
                m_BaseCommands.WriteToReportFile(m_ReportFileName, f);

                XmlDocument xmlDoc = new XmlDocument(); // Create an XML document object
                xmlDoc.Load(f); // Load the XML document from the specified file

                // Get elements
                XmlNodeList propertys = xmlDoc.GetElementsByTagName("property");
                foreach (XmlNode node in propertys)
                {
                    m_BaseCommands.WriteToReportFile(m_ReportFileName,"(1) node:" + node.Name);
                    foreach (XmlAttribute attribute in node.Attributes)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "(1) Attribute Name: " + attribute.Name + ", Value: "+attribute.Value);
                    }
                    
                     foreach (XmlNode function in node.ChildNodes)
                     {
                        // found function name
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "(2) function:" + function.Name + ", " + function.InnerXml);
                        if (function.Attributes != null)
                        {
                            foreach (XmlAttribute attributeChild in function.Attributes)
                            {
                                m_BaseCommands.WriteToReportFile(m_ReportFileName, "(3) Child Attribute Name:" + attributeChild.Name + ", Value: " + attributeChild.Value);
                            }
                        }
                        if(function.ChildNodes != null )
                        {
                            foreach (XmlNode child in function.ChildNodes)
                            {
                                // found parameter and description

                                m_BaseCommands.WriteToReportFile(m_ReportFileName, "(3) child:" + child.Name);
                                if (child.Attributes != null)
                                {
                                    foreach (XmlAttribute attributeChild2 in child.Attributes)
                                    {
                                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "(4) Child Attribute Name:" + attributeChild2.Name + ", Value: " + attributeChild2.Value);
                                    }
                                }

                                if (child.ChildNodes != null)
                                {
                                    foreach (XmlNode attributeChild3 in child.ChildNodes)
                                    {
                                        // found parameter and description

                                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "(5) child:" + attributeChild3.Name);

                                        if(attributeChild3.Name.Equals("description"))
                                        {
                                            m_BaseCommands.WriteToReportFile(m_ReportFileName, "(6) Child description:" + attributeChild3.InnerText);
                                        }
                                    }
                                }

                            }
                         }
                    }
                }
            }
        }

        public override void doWithConnector(EA.Connector theConnector)
        {
        }

        public override void doWithElem(EA.Element elem)
        {
        }

        public override void doWritePkgInfo(EA.Package pkg)
        {
        }

        public override void doWithPkg(EA.Package pkg)
        {     // nothing to do here ...
        }
    }
}