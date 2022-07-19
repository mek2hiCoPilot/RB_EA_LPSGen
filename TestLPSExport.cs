using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RB_EA_LPSGen
{
    class TestLPSExport
    {
        /*
         * 
         * New Essential found the EA Control can be used to create Objects so it is not needed to have a ready made Repository but everating can be created up on an Empty EA project
         * This is mujch better because every needed thing can be created from the test class so no direct dependency to an existing model 
         * 
         
         */
        WriteExcelFile m_WriteTestReportExcelFile = new WriteExcelFile();
        int m_FileLineNumer = 1;
        
        private EA.Repository m_Repository;
        LpsExport_2 m_lpsExport_2;

        
        private EAControl m_EAControl = new EAControl();

        static void Main(string[] args)
        {
            TestLPSExport test = new TestLPSExport();          
        }

        public TestLPSExport()
        {
            EA.Repository r = new EA.Repository();
        }
        
        
        public TestLPSExport(EA.Repository Repository)
        {
            // TODO: Complete member initialization

            EA.Repository r = new EA.Repository();
            m_EAControl.SetRepository(r);
            r.AddPerspective("Mine", 0);
            r.ActivatePerspective("Mine", 0);




            /*
            this.m_Repository = Repository;
            m_EAControl.SetRepository(Repository);
            m_lpsExport_2 = new LpsExport_2(Repository);
            DateTime dateTime = DateTime.Now;
            string dt = dateTime.ToString("yyyy.MM.dd.H.mm_");
            string ExcelFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\" + dt + "LPSExportToolTestReport" + ".xls";
            m_WriteTestReportExcelFile.OpenFile(ExcelFileName);
             */ 
        }
        
        internal void startTestFlow()
        {
            m_EAControl.WriteToLog("TEST__TestLPSExport started");
            if (checkPassword())
            {
                EA.Package p = m_Repository.GetTreeSelectedPackage();
                EA.Package rootpackage = p;

                EA.Element e = createInterface_AStructureAndProvideInterfaceWithoutLPS_ID(ref p);

                testCheckIfLPS_ID_isSet_NoLPS_ID_Existing(e);

                m_EAControl.AddTaggedValue(e, "GMVCU_LPS_ID", "");

                testCheckIfLPS_ID_isSet_LPS_ID_Existing(e);



                e = createInterface_ESO_Test_Structure(ref rootpackage);

                LPSItem_2 l = createLPSItem2FforEsoInterfaceExportTest();
                m_lpsExport_2.setLPSItem(l);
                testExportInterfaceInformationOnESO_Element(e);



                m_WriteTestReportExcelFile.SaveFile();

            }

        }

        private void testExportInterfaceInformationOnESO_Element(EA.Element e)
        {

            Mock_WriteToFileClass mwftc = new Mock_WriteToFileClass();
            m_lpsExport_2.exportInterfaceInformation(e, mwftc);
            m_FileLineNumer++;
            m_FileLineNumer++;
            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_ExportInterfaceInformationOnESO_Element");
            m_FileLineNumer++;
            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_FileWriterMock should be " + mwftc.toString());
            
            m_EAControl.WriteToLog("Test");

        }

        private LPSItem_2 createLPSItem2FforEsoInterfaceExportTest()
        {
            LPSItem_2 l = new LPSItem_2();
            l.m_Main_LPS_Content = "BASESW_LP_ID";
            l.m_CreateLPS_By_TaggedValue = true;
            l.m_Filter_LPS_Content = "GMVCU_LPS_ID";
            l.m_Filter_LPS_CheckBox = true;
            return l;
        }

        private void testCheckIfLPS_ID_isSet_LPS_ID_Existing(EA.Element e)
        {
            
            m_FileLineNumer++;
            m_FileLineNumer++;
            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__testCheckIfLPS_ID_isSet_LPS_ID_Existing");
            m_FileLineNumer++;
            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__Should be True :" + m_lpsExport_2.isLPS_ID_Set(e));
            m_FileLineNumer++;
            if (m_lpsExport_2.isLPS_ID_Set(e))
            {
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__PASSED");
            }
            else
            {
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "FAILED");
            }
            m_FileLineNumer++;
            m_FileLineNumer++;
        }

        private void testCheckIfLPS_ID_isSet_NoLPS_ID_Existing(EA.Element e)
        {
            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__testCheckIfLPS_ID_isSet_NoLPS_ID_Existing");
            m_FileLineNumer++;
            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__Should be False :" + m_lpsExport_2.isLPS_ID_Set(e));
            m_FileLineNumer++;
            if (!m_lpsExport_2.isLPS_ID_Set(e))
            {
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__PASSED");
            }
            else
            {
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "FAILED");
            }
        }

  

        private EA.Element createInterface_AStructureAndProvideInterfaceWithoutLPS_ID(ref EA.Package p)
        {
            p = m_EAControl.CreatePackage(p, "RB_EA_LPS_Gen_TEST");
            p = m_EAControl.CreatePackage(p, "Interfaces");
            p = m_EAControl.CreatePackage(p, "Domain_A");
            p = m_EAControl.CreatePackage(p, "Team A");
            EA.Element e = m_EAControl.AddModelElement(p, "Interface_AA", "Interface");
            return e;
        }
        private EA.Element createInterface_ESO_Test_Structure(ref EA.Package p)
        {
            EA.Package rootpackage; 
            p = m_EAControl.CreatePackage(p, "ESO_Interface_Eport_TEST");
            rootpackage = p; 
            
            p = m_EAControl.CreatePackage(p, "Interfaces");
            p = m_EAControl.CreatePackage(p, "ESO_Domain_A");
            p = m_EAControl.CreatePackage(p, "ESO_Team A");
            EA.Element eso_interface = m_EAControl.AddModelElement(p, "ESOIInterface_AA", "Interface");
            m_EAControl.AddMethod(eso_interface, "function A");
            m_EAControl.AddMethod(eso_interface, "function B");
            m_EAControl.AddMethod(eso_interface, "function C");
            m_EAControl.AddTaggedValue(eso_interface, "BASESW_LPS_ID", "");
            m_EAControl.AddTaggedValue(eso_interface, "GMVCU_LPS_ID", ""); // This is a use case becasue ESO uses the project LPS ID to check which components are used in which project

            EA.Element eso_interface2 = m_EAControl.AddModelElement(p, "ESOIInterface_AB", "Interface");
            m_EAControl.AddMethod(eso_interface2, "function A");
            m_EAControl.AddMethod(eso_interface2, "function B");
            m_EAControl.AddMethod(eso_interface2, "function C");
            m_EAControl.AddTaggedValue(eso_interface2, "BASESW_LPS_ID", "");
            m_EAControl.AddTaggedValue(eso_interface2, "GMVCU_LPS_ID", ""); // This is a use case becasue ESO uses the project LPS ID to check which components are used in which project

            EA.Element eso_interface3 = m_EAControl.AddModelElement(p, "ESOIInterface_AC", "Interface");
            m_EAControl.AddMethod(eso_interface3, "function A");
            m_EAControl.AddMethod(eso_interface3, "function B");
            m_EAControl.AddMethod(eso_interface3, "function C");
            m_EAControl.AddTaggedValue(eso_interface3, "BASESW_LPS_ID", "");
            m_EAControl.AddTaggedValue(eso_interface3, "GMVCU_LPS_ID", ""); // This is a use case becasue ESO uses the project LPS ID to check which components are used in which project



            p = m_EAControl.CreatePackage(rootpackage, "ESO_LogicalProjectStructure");
            p = m_EAControl.CreatePackage(p, "ESO_Domain_A");
            p = m_EAControl.CreatePackage(p, "ESO_Team A");
            EA.Element eso = m_EAControl.AddModelElement(p, "ESO_Component", "Component");
            m_EAControl.AddTaggedValue(eso, "BASESW_LPS_ID", "");


            m_EAControl.AddConnector(eso_interface, eso, "Realization", ""); // Element Connection Inversion also needs to be tested and implemented correctly
            m_EAControl.AddConnector(eso, eso_interface2, "Realization", ""); // Element Inversion is tested here and implemented correctly           
            m_EAControl.AddConnector(eso, eso_interface3, "Realization", ""); // now we want to check that interfaces only connected ESO Components get filtered out 

            p = m_EAControl.CreatePackage(rootpackage, "LogicalProjectStructure");
            p = m_EAControl.CreatePackage(p, "Domain_A");
            p = m_EAControl.CreatePackage(p, "Team A");

            EA.Element gm = m_EAControl.AddModelElement(p, "GM_Component", "Component");
            m_EAControl.AddTaggedValue(gm, "GMVCU_LPS_ID", "");
            m_EAControl.AddTaggedValue(gm, "GMVCU_Supplier", "Project");
            m_EAControl.AddTaggedValue(gm, "GMVCU_Team", "Audio");
            m_EAControl.AddConnector(eso_interface, gm, "Usage", ""); // Element Inversion also needs to be tested and implemented correctly
            m_EAControl.AddConnector(gm, eso_interface2, "Usage", ""); // Element Inversion is tested here and implemented correctly 
            return eso_interface;
        }


        private bool checkPassword()
        {
            PasswordForm pf = new PasswordForm();
            pf.Update();
            if (pf.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                m_EAControl.WriteToLog("Password ==" + pf.getPasswordInput());
                if (pf.getPasswordInput().Equals("BinaSWCalni22!"))
                { 
                    return true;
                }

            }
            return false;
        }


             
    }
}
