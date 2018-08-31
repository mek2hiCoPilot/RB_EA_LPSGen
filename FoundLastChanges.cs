using System.Windows.Forms;
using System;
using System.Globalization;


namespace RB_EA_LPSGen
{
    public class FoundLastChanges : EATreeWalk
    {
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation
        ProgressForm m_ProgressForm; // a global used progress popup

        public enum enChoice
        {
            Default = 0,
            All = 1,
            Today = 2,
            LastWeek = 3,
            LastMonth = 4,
            Date = 5,
        }
        string m_ReportFileName = null;
        private EAControl m_BaseCommands = new EAControl();


        DateTime m_CurrentDateTime ;
        DateTime m_SelectedDateTime ;

        string m_Year;
        string m_Month;
        string m_Day;

        enChoice m_Selected = enChoice.Default;
        string[] m_SelectedDate;
        
        public FoundLastChanges(EA.Repository Repository)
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
            m_ReportFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\Report_Last_Changes" + ".txt";
            m_BaseCommands.CreateReportFile(m_ReportFileName);

            m_CurrentDateTime = DateTime.Now; // Or whatever
            m_Year = m_CurrentDateTime.ToString("yyyy");
            m_Month = m_CurrentDateTime.ToString("MM");
            m_Day = m_CurrentDateTime.ToString("dd");

            // get current selected pkg
            EA.Package pkg;
            pkg = this.curRepo.GetTreeSelectedPackage();

            if (pkg != null)
            {
                // show tag maintenance dialog
                FoundLastChangesForm dialog = new FoundLastChangesForm();
                dialog.setStart(pkg.Name);
                dialog.setDate(m_Day + "." + m_Month + "." + m_Year);
                string Date = "";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    m_Selected = dialog.getChecked();
                    Date = dialog.getDate();
                    m_SelectedDate = Date.Split('.');
                    if (m_SelectedDate.Length < 3)
                    {
                        m_SelectedDate[0] = m_Day;
                        m_SelectedDate[1] = m_Month;
                        m_SelectedDate[2] = m_Year;
                    }
                    int iDay = Convert.ToInt32(m_SelectedDate[0]);
                    int iMonth = Convert.ToInt32(m_SelectedDate[1]);
                    int iYear = Convert.ToInt32(m_SelectedDate[2]);

                    m_SelectedDateTime = new DateTime(iYear, iMonth, iDay);
 
                    // raise progress popup
                    m_ProgressForm = new ProgressForm();
                    m_ProgressForm.vSetLineX(1, string.Format("Searching last changes in {0}", pkg.Name));
                    m_ProgressForm.vSetLineX(2, "");
                    m_ProgressForm.vSetLineX(3, "");
                    m_ProgressForm.Update();
                    m_ProgressForm.Show();

                    if (m_Selected ==  enChoice.All)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found all changes");
                    }
                    else if (m_Selected ==  enChoice.Today)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found changed elements from today");
                    }
                    else if (m_Selected ==  enChoice.LastWeek)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found changed elements from last week");
                    }
                    else if (m_Selected ==  enChoice.LastMonth)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found changed elements from last month");
                    }
                    else if (m_Selected ==  enChoice.Date)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found changed elements since " + m_SelectedDateTime.ToShortDateString());
                    }

                    CultureInfo ci = new CultureInfo("de-DE");
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "Date: " + m_CurrentDateTime.ToString("d", ci));
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "Package: " + pkg.Name);
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "");

                    ProcessAllPkgs(pkg);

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

        private bool getPrint(DateTime Modified)
        {
            bool bPrint = false;

            string ModifiedYear = Modified.ToString("yyyy");
            string ModifiedMonth = Modified.ToString("MM");
            string ModifiedDay = Modified.ToString("dd");
            DateTime UseedDateTime = m_CurrentDateTime;


            if (m_Selected == enChoice.LastWeek)
            {
                UseedDateTime = m_CurrentDateTime.AddDays(-5);
                if (UseedDateTime < Modified)
                {
                    bPrint = true;
                }
            }

            if (m_Selected == enChoice.LastMonth)
            {
                UseedDateTime = m_CurrentDateTime.AddDays(-30);
                if (UseedDateTime < Modified)
                {
                    bPrint = true;
                }
            }

            if (m_Selected == enChoice.Date)
            {
                if (m_SelectedDateTime < Modified)
                {
                    bPrint = true;
                }
            }

            if ((m_Selected == enChoice.All) ||
               (m_Selected == enChoice.Today) && m_Year.Equals(ModifiedYear) && m_Month.Equals(ModifiedMonth) && m_Day.Equals(ModifiedDay) ||
               (bPrint == true))
            {
                return true;
            }
            return false;
        }

        public override void doWithConnector(EA.Connector theConnector)
        {
        }


        public override void doWithElem(EA.Element elem)
        {
            
            DateTime Created = elem.Created;

            string CreatedYear = Created.ToString("yyyy");
            string CreatedMonth = Created.ToString("MM");
            string CreatedDay = Created.ToString("dd");

            String Author = elem.Author;
            DateTime Modified = elem.Modified;
            string ModifiedYear = Modified.ToString("yyyy");
            string ModifiedMonth = Modified.ToString("MM");
            string ModifiedDay = Modified.ToString("dd");
            
            CultureInfo ci = new CultureInfo("de-DE");
            if(getPrint(elem.Modified))
            {
                m_BaseCommands.WriteToReportFile(m_ReportFileName, elem.Type + ": " + elem.Name + ", Created: " + Created.ToString("d", ci) + ", Author: " + elem.Author + ", Modified " + Modified.ToString("d", ci));
                foreach (EA.Element elements in elem.Elements)
                {
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, elements.Type + ": " + elements.Name + ", Created: " + elem.Created.ToString("d", ci) + ", Author: " + elements.Author + ", Modified " + elem.Modified.ToString("d", ci));
                }

                if (elem.Type == "Interface")
                {
                    foreach (EA.Method method in elem.Methods)
                    {
                        string strParamter = "(";
                        int iCount = 0;
                        foreach (EA.Parameter parameter in method.Parameters)
                        {
                            if (iCount > 0)
                            {
                                strParamter += ", ";
                            }
                            iCount++;
                            strParamter += parameter.Type + " " + parameter.Name;
                        }
                        strParamter += ")";
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "  Method: " + method.ReturnType + " " + method.Name + strParamter);
                    }

                }
            }
        }

        public override void doWritePkgInfo(EA.Package pkg)
        {
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "\nCheck Package: " + pkg.Name);

            foreach (EA.Diagram diagram in pkg.Diagrams)
            {
                DateTime Created = diagram.CreatedDate;
                DateTime Modified = diagram.ModifiedDate;
                CultureInfo ci = new CultureInfo("de-DE");

                if (getPrint(diagram.ModifiedDate))
                {
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "Diagram: " + diagram.Name + ", Created: " + Created.ToString("d", ci) + ", Author: " + diagram.Author + ", Modified " + Modified.ToString("d", ci));
                }
            }
            m_ProgressForm.vUpdateProgress("Searching ... ", true);
        }

        public override void doWithPkg(EA.Package pkg)
        {     // nothing to do here ...
        }
    }
}