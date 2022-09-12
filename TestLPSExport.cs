using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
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

        Mock_WriteToFileClass m_mwftc;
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
            this.m_Repository = Repository;
            m_EAControl.SetRepository(Repository);
            m_lpsExport_2 = new LpsExport_2(Repository);
            DateTime dateTime = DateTime.Now;
            string dt = dateTime.ToString("yyyy.MM.dd.H.mm_");
            string ExcelFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\" + dt + "LPSExportToolTestReport" + ".xls";
            m_WriteTestReportExcelFile.OpenFile(ExcelFileName);
       }
        
        internal void startTestFlow()
        {
            checkGeneratedStructure();
            //testMock_WriteToFileClass();
            //m_WriteTestReportExcelFile.SaveFile();
        }

 

        public void generateTestStructure()
        {
            if (checkPassword())
            {
                
                EA.Package p = m_Repository.GetTreeSelectedPackage();
                EA.Package rootpackage = p;
                

                EA.Element e = createInterface_StructureAndProvideInterfaceWithoutLPS_ID(ref p);
                testCheckIfLPS_ID_isSet_NoLPS_ID_Existing(e);

                m_EAControl.AddTaggedValue(e, "GMVCU_LPS_ID", "");
                testCheckIfLPS_ID_isSet_LPS_ID_Existing(e);

                createInterface_ESO_Test_Structure(ref rootpackage);

                m_Repository.RefreshModelView(rootpackage.PackageID);
                m_Repository.Models.Refresh();              
                
                
                LPSItem_2 l = createLPSItem2FforEsoInterfaceExportTest();
                m_lpsExport_2.setLPSItem(l);




               

            }
        }

        public void checkGeneratedStructure()
        {
            
            m_EAControl.WriteToLog("TEST__TestLPSExport started");
            
            {

                m_EAControl.WriteToLog("Test");
                EA.Package p  = m_EAControl.GetPackageByName("Model");

                //EA.Package p = m_Repository.GetTreeSelectedPackage();
                 
                    p = getPackageByName(p, "ESO_Interface_Eport_TEST");
                p = getPackageByName(p, "Interfaces");
                p = getPackageByName(p, "ESO_Domain_A");
                p = getPackageByName(p, "ESO_Team A");
                EA.Element e = (EA.Element)p.Elements.GetAt(0);
                Mock_WriteToFileClass mwtf_exported = new Mock_WriteToFileClass();
                m_lpsExport_2.exportInterfaceInformation(e, mwtf_exported);
                String exported = mwtf_exported.ToString();
                String s = @"C:\F\RB_EA_LPSGen\1.txt";
                string expected = File.ReadAllText(s);
                bool b = exported.Equals(expected);
                m_FileLineNumer++;
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_ExportInterfaceInformationOnESO_Interface without GMVCU LPS ID");
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_FileWriterMock should be\n" + expected);
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_FileWriterMock is \n" + mwtf_exported.ToString());
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_PASSED = " + b);
                m_FileLineNumer++;


                e = (EA.Element)p.Elements.GetAt(1);
                mwtf_exported = new Mock_WriteToFileClass();
                m_lpsExport_2.exportInterfaceInformation(e, mwtf_exported);
                exported = mwtf_exported.ToString();
                s = @"C:\F\RB_EA_LPSGen\2.txt";
                expected = File.ReadAllText(s);
                b = exported.Equals(expected);

                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_ExportInterfaceInformationOnESO_Interface with GMVCU LPS ID Connector inverted ");
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_FileWriterMock should be\n" + expected);
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_FileWriterMock is\n" + mwtf_exported.ToString());
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_PASSED = " + b);
                m_FileLineNumer++;

                e = (EA.Element)p.Elements.GetAt(2);
                mwtf_exported = new Mock_WriteToFileClass();
                m_lpsExport_2.exportInterfaceInformation(e, mwtf_exported); 
                exported = mwtf_exported.ToString();
;
                b = exported.Equals("");

                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_ExportInterfaceInformationOnESO_Interface with No connection to GMVCU Component");
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_FileWriterMock should be empty" );
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_FileWriterMock is\n " + mwtf_exported.ToString());
                m_FileLineNumer++;
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST_PASSED = " + b);
                m_FileLineNumer++;
                
                
                
                m_EAControl.WriteToLog("TEST WITH LOADING FILE WORKED : " + b);

                m_WriteTestReportExcelFile.SaveFile(); 

            }
            return;
        }
       private void createInterface_ESO_Test_Structure(ref EA.Package p)
        {
            EA.Package rootpackage;
            
            p = m_EAControl.CreatePackage(p, "ESO_Interface_Eport_TEST");
            rootpackage = p; 
            
            p = m_EAControl.CreatePackage(p, "Interfaces");
            p = m_EAControl.CreatePackage(p, "ESO_Domain_A");
            p = m_EAControl.CreatePackage(p, "ESO_Team A");
            EA.Package ESOInterfacePackage = p;

            EA.Element eso_interface = m_EAControl.AddModelElement(p, "ESOIInterface_AA", "Interface");
            EA.Method m1_1 = m_EAControl.AddMethod(eso_interface, "function A");
            EA.Method m1_2 = m_EAControl.AddMethod(eso_interface, "function B");
            EA.Method m1_3= m_EAControl.AddMethod(eso_interface, "function C");
            m_EAControl.AddTaggedValue(eso_interface, "BASESW_LPS_ID", "");
            //m_EAControl.AddTaggedValue(eso_interface, "GMVCU_LPS_ID", ""); // This is a use case becasue ESO uses the project LPS ID to check which components are used in which project
                                   
            EA.Element eso_interface2 = m_EAControl.AddModelElement(p, "ESOIInterface_AB", "Interface");
            EA.Method m2_1 = m_EAControl.AddMethod(eso_interface2, "function A");
            EA.Method m2_2 = m_EAControl.AddMethod(eso_interface2, "function B");
            EA.Method m2_3 = m_EAControl.AddMethod(eso_interface2, "function C");
            m_EAControl.AddTaggedValue(eso_interface2, "BASESW_LPS_ID", "");
            m_EAControl.AddTaggedValue(eso_interface2, "GMVCU_LPS_ID", ""); // This is a use case becasue ESO uses the project LPS ID to check which components are used in which project

            EA.Element eso_interface3 = m_EAControl.AddModelElement(p, "ESOIInterface_AC", "Interface");
            EA.Method m3_1 = m_EAControl.AddMethod(eso_interface3, "function A");
            EA.Method m3_2 = m_EAControl.AddMethod(eso_interface3, "function B");
            EA.Method m3_3 = m_EAControl.AddMethod(eso_interface3, "function C");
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
            m_EAControl.AddConnector(eso_interface, gm, "Usage", ""); 
            m_EAControl.AddConnector(gm, eso_interface2, "Usage", ""); // Element Inversion is tested here and implemented correctly 
            Mock_WriteToFileClass expectedOutput = new Mock_WriteToFileClass();
            expectedOutput.WriteToFile(1, 2, gm.Name);
            expectedOutput.WriteToFile(1, 3, "Usage");
            expectedOutput.WriteToFile(1, 4, gm.ElementGUID + eso_interface.ElementGUID);
            expectedOutput.WriteToFile(1, 5, eso_interface.ElementGUID);
            expectedOutput.WriteToFile(1, 6, "Project");
            expectedOutput.WriteToFile(1, 7, "Audio");
            expectedOutput.WriteToFile(2, 3, "method 1");
            expectedOutput.WriteToFile(2, 2, "function A");
            expectedOutput.WriteToFile(2, 4, m1_1.MethodGUID + gm.ElementGUID);
            expectedOutput.WriteToFile(2, 8, "Usage");
            expectedOutput.WriteToFile(3, 3, "method 2");
            expectedOutput.WriteToFile(3, 2, "function B");
            expectedOutput.WriteToFile(3, 4, m1_2.MethodGUID + gm.ElementGUID);
            expectedOutput.WriteToFile(3, 8, "Usage");
            expectedOutput.WriteToFile(4, 3, "method 3");
            expectedOutput.WriteToFile(4, 2, "function C");
            expectedOutput.WriteToFile(4, 4, m1_3.MethodGUID + gm.ElementGUID);
            expectedOutput.WriteToFile(4, 8, "Usage");

            m_EAControl.WriteToLog(expectedOutput.ToString());
            String s = @"C:\F\RB_EA_LPSGen\1.txt";
            File.WriteAllText(s, expectedOutput.ToString());

            Mock_WriteToFileClass expectedOutput2 = new Mock_WriteToFileClass();
            expectedOutput2.WriteToFile(5, 2, gm.Name);
            expectedOutput2.WriteToFile(5, 3, "Usage");
            expectedOutput2.WriteToFile(5, 4, gm.ElementGUID + eso_interface2.ElementGUID);
            expectedOutput2.WriteToFile(5, 5, eso_interface2.ElementGUID);
            expectedOutput2.WriteToFile(5, 6, "Project");
            expectedOutput2.WriteToFile(5, 7, "Audio");
            expectedOutput2.WriteToFile(6, 3, "method 1");
            expectedOutput2.WriteToFile(6, 2, "function A");
            expectedOutput2.WriteToFile(6, 4, m2_1.MethodGUID + gm.ElementGUID);
            expectedOutput2.WriteToFile(6, 8, "Usage");
            expectedOutput2.WriteToFile(7, 3, "method 2");
            expectedOutput2.WriteToFile(7, 2, "function B");
            expectedOutput2.WriteToFile(7, 4, m2_2.MethodGUID + gm.ElementGUID);
            expectedOutput2.WriteToFile(7, 8, "Usage");
            expectedOutput2.WriteToFile(8, 3, "method 3");
            expectedOutput2.WriteToFile(8, 2, "function C");
            expectedOutput2.WriteToFile(8, 4, m2_3.MethodGUID + gm.ElementGUID);
            expectedOutput2.WriteToFile(8, 8, "Usage");
           s = @"C:\F\RB_EA_LPSGen\2.txt";
            File.WriteAllText(s, expectedOutput2.ToString());
            
           
           
           
           
           
           
           
           return;


            // we have to als exclude ESO Interfaces where GMVCÚ has no connections to
        }


        private static EA.Package getPackageByName(EA.Package p, String name)
        {
            foreach (EA.Package thePkg in p.Packages)
            {
                if (thePkg.Name.Equals(name))
                {
                    p=thePkg;

                }

            }
            return p;
        }

        private Mock_WriteToFileClass testExportInterfaceInformationOnESO_Element(EA.Element e)
        {

            m_mwftc= new Mock_WriteToFileClass();
            m_lpsExport_2.exportInterfaceInformation(e, m_mwftc);

 
            return m_mwftc;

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

  

        private EA.Element createInterface_StructureAndProvideInterfaceWithoutLPS_ID(ref EA.Package p)
        {
            p = m_EAControl.CreatePackage(p, "RB_EA_LPS_Gen_TEST");
            p = m_EAControl.CreatePackage(p, "Interfaces");
            p = m_EAControl.CreatePackage(p, "Domain_A");
            p = m_EAControl.CreatePackage(p, "Team A");
            EA.Element e = m_EAControl.AddModelElement(p, "Interface_AA", "Interface");
            return e;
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
       private void testMock_WriteToFileClass()
        {
            m_FileLineNumer++;
            m_FileLineNumer++;
            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__Mock_WriteToFileClass.Tostring 1 entry");
            m_FileLineNumer++;
            Mock_WriteToFileClass mwtfc = new Mock_WriteToFileClass();

            mwtfc.WriteToFile(1, 1, "Test");

            String s = mwtfc.ToString();
            bool b = s.Equals("1,1,Test\r\n");

            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__Should be 1,1,Test\r\n: " + s);
            m_FileLineNumer++;
            if (b)
            {
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__PASSED");
            }
            else
            {
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "FAILED");
            }
            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__Mock_WriteToFileClass.Tostring 2 entries");
            

            m_FileLineNumer++;
            m_FileLineNumer++;

            mwtfc.WriteToFile(2, 2, "Test2");
            s = mwtfc.ToString();
            m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__Should be 1,1,Test\r\n2,2,Test2\r\n: " + s);
            
            b = s.Equals("1,1,Test\r\n2,2,Test2\r\n");
            m_FileLineNumer++;
            if (b)
            {
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "TEST__PASSED");
            }
            else
            {
                m_WriteTestReportExcelFile.WriteToFile(m_FileLineNumer, 1, "FAILED");
            }
            
       

        }

             
    }
}
