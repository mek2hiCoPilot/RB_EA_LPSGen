using System;
using System.Windows.Forms;
using System.IO;
using System.Collections;

namespace RB_EA_LPSGen
{

    public class Main
    {
        private EA.Repository m_Repository = null;

        private bool m_ShowFullMenus = false;
        private EAControl m_BaseCommands = new EAControl();

        private LPSItem m_LPSItem = new LPSItem();
        private LPSItem_2 m_LPSItem_2 = new LPSItem_2();

        //Called Before EA starts to check Add-In Exists
        public String EA_Connect(EA.Repository Repository)
        {
            //No special processing required.
            return "a string";
        }

        public void EA_FileOpen(EA.Repository Repository)
        {
            m_Repository = Repository;
            m_BaseCommands.SetRepository(m_Repository);
        }		

        //Called when user Click Add-Ins Menu item from within EA.
        //Populates the Menu with our desired selections.
        public object EA_GetMenuItems(EA.Repository Repository, string Location, string MenuName)
        {
            EA.Package aPackage = Repository.GetTreeSelectedPackage();
            switch (MenuName)
            {
                case "":
                    return "-&RB_EA_LPSGen";
                case "-&RB_EA_LPSGen":
                    //string[] ar = { "&Export LPS", "&Import LPS", "&Report Diagram Info",/*"&Compare Data", "&Create new Elements",*/ "-", "Check database", "Check product declarations", "Check source code", "Found last changes", "Tag maintenance", "Color Diagram", "-", "About..." };
                    string[] ar = { /*"&Export LPS",*/ "&Export LPS V2.5", "About...", "Create Teststructure 2.5", "Test LPS Export 2.5"}; // mek2hi: improved Interface Export corrected Headerline and added supplier and Team from the components into the interface Export

                    return ar;
            }
            return "";
        }

        //Sets the state of the menu depending if there is an active project or not
        bool IsProjectOpen(EA.Repository Repository)
        {
            try
            {
                EA.Collection c = Repository.Models;
                return true;
            }
            catch
            {
                return false;
            }
        }

        //Called once Menu has been opened to see what menu items are active.
        public void EA_GetMenuState(EA.Repository Repository, string Location, string MenuName, string ItemName, ref bool IsEnabled, ref bool IsChecked)
        {
            if (IsProjectOpen(Repository))
            {
                if (ItemName == "&Export LPS")
                    IsChecked = m_ShowFullMenus;
                else if (ItemName == "&Import LPS")
                    IsEnabled = true;
            }
            else
                // If no open project, disable all menu options
                IsEnabled = false;
        }

        //Called when user makes a selection in the menu.
        //This is your main exit point to the rest of your Add-in
        public void EA_MenuClick(EA.Repository Repository, string Location, string MenuName, string ItemName)
        {
         
            switch (ItemName)
            {
                case "Test LPS Export 2.5":
                    TestLPSExport testLPSExport = new TestLPSExport(Repository);
                    testLPSExport.checkGeneratedStructure();
                    break;

                case "Create Teststructure 2.5":
                    TestLPSExport testLPSExport2 = new TestLPSExport(Repository);
                    testLPSExport2.generateTestStructure();
                    break;
                
                
                case "&Export LPS":
                    LpsExport lpsexp = new LpsExport(Repository); 
                    lpsexp.doExport(m_LPSItem);
                    break;

                case "&Export LPS V2.5":
                    LpsExport_2 lpsexp_2 = new LpsExport_2(Repository); //mek2hi: this is the only existing entry in the new list 
                    //lpsexp_2.setLPSItem(m_LPSItem_2);
                    lpsexp_2.doExport();
                    break;

                case "&Import LPS":
                    LpsImport lpsimp = new LpsImport(Repository);
                    lpsimp.doImport(m_LPSItem);
                    break;

                case "&Report Diagram Info":
                    ExportDiagramInfo ExpDiagramInfo = new ExportDiagramInfo(Repository);
                    ExpDiagramInfo.doIt();
                    break;
                  
                case "Check database":
                    CheckDatabase CheckDatabase = new CheckDatabase(Repository);
                    CheckDatabase.doIt();
                    break;

                case "Check product declarations":
                    CheckProductDeclarations ProductDeclarations = new CheckProductDeclarations(Repository);
                    ProductDeclarations.doIt();
                    break;

                case "Check source code":
                    CheckSourceCode CheckCode = new CheckSourceCode(Repository);
                    CheckCode.doIt();
                    break;

                case "Found last changes":
                    FoundLastChanges Changes = new FoundLastChanges(Repository);
                    Changes.doIt();
                    break;
                                       
                /*
                                case "&Compare Data":
                                    CompareData compare_data = new CompareData(Repository);
                                    compare_data.doCompare();
                                    break;
  
                                case "&Create new Elements":
                                    CreateNewElements create_new_elements = new CreateNewElements(Repository);
                                    create_new_elements.doCreate();
                                    break;
                */
                case "Color Diagram":
                    //ColorDiagram(Repository);
                    DiagramModifications diagram  = new DiagramModifications( Repository);
                    diagram.color();
                    break;
                case "Tag maintenance":
                    MaintainTags tags = new MaintainTags(Repository);
                    tags.doIt();
                    break;

                case "About...":
                    AboutForm anAbout = new AboutForm();
                    // get major and minor version from assembly file. Note, this code does not show correctly in debugger
                    System.Version version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                    anAbout.version.Text = string.Format("{0}.{1} Build {2}", version.Major, version.Minor, version.Build);
                    
                    // the revision is the build time in sec's and devided by 2.
                    int revision = version.Revision;
                    DateTime buildDateTime = new DateTime(2000, 1, 1).Add(new TimeSpan(TimeSpan.TicksPerDay * version.Build + // days since 1 January 2000
                                TimeSpan.TicksPerSecond * 2 * version.Revision)); // seconds since midnight, (multiply by 2 to get original)
                                                                                  // a valid date-string can now be constructed like this
                    anAbout.version_date.Text = buildDateTime.ToString();
                    anAbout.ShowDialog();
                    break;
            }
        }
    }
}	

		
	

