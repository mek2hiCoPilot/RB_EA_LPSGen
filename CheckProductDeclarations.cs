using System.Windows.Forms;
using System;
using System.Globalization;
using System.IO;
using System.Xml;

using System.Collections;
using System.Collections.Generic;


namespace RB_EA_LPSGen
{
    public class ProductDescriptions
    {
        public string m_FileName;
        public string m_ProductName;
        public string m_ProductDeclarationName;
        public ArrayList m_LibraryList = new ArrayList();
    };

    public class CheckProductDeclarations : EATreeWalk
    {
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation
        ProgressForm m_ProgressForm; // a global used progress popup

        string m_ReportFileName = null;
        private EAControl m_BaseCommands = new EAControl();

        private SortedList m_ProductListConfigXML = new SortedList();
        private ArrayList m_ProductListConfigXML_all = new ArrayList();
        private ArrayList m_ProductListConfigXML_double = new ArrayList(); 
        private SortedList m_ProductListDiagrams = new SortedList();

        public enum enCurrentJob
        {
            Default = 0,
            FoundProducts_iMx = 1,
            FoundProducts_V850 = 2,

        }

        private SortedList m_LinkList = new SortedList();
        private SortedList m_ComponentList = new SortedList();

        private ArrayList m_DiagramList = new ArrayList();
      
        string m_Path;
        int m_CounterFiles = 1;
        int m_CounterNewProducts = 1;

        private bool m_FoundProducts_iMx = false;
        private bool m_FoundProducts_V850 = false;
        private bool m_CreateProductList_iMx = false;
        private bool m_CreateProductList_V850 = false;
        enCurrentJob m_CurrentJob = enCurrentJob.Default;
        string m_Compilerenvfilter = null;
        string m_Customerprojectfilter = null;


        WriteExcelFile_ProductDeclarations m_WriteExcelFile = new WriteExcelFile_ProductDeclarations();
        int m_FileLineNumer = 1;

        public CheckProductDeclarations(EA.Repository Repository)
        {
            this.curRepo = Repository;
            m_CounterFiles = 0;
        }
        /* Maintain tagged values.
         * This function offers to create, update, delete and rename tagged values.
         * 
         * @param Repository: the EA repository to work on.
         */
        public void doIt()
        {
            m_ReportFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\Report_CheckProductDeclaration" + ".txt";
            m_BaseCommands.CreateReportFile(m_ReportFileName);

            // get current selected pkg
            EA.Package pkg;
            pkg = this.curRepo.GetTreeSelectedPackage();

            if (pkg != null)
            {
                FolderBrowserDialog fDialog = new FolderBrowserDialog();
                fDialog.Description = "Set Path of config files  ... like ...\\di_projects\\config\\xml\\";
                fDialog.SelectedPath = @"C:\";
                
                if (fDialog.ShowDialog() != DialogResult.OK)
                {
                    MessageBox.Show(string.Format("Error opening: {0}", fDialog.SelectedPath.ToString()));
                    return;
                }
                m_Path = fDialog.SelectedPath.ToString();
                // show tag maintenance dialog
                CheckProductDeclartionsForm dialog = new CheckProductDeclartionsForm();
                dialog.setPathConfigFiles(m_Path);
                dialog.setPathDiagrams(pkg.Name);
    

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    // read selected options
                    m_FoundProducts_iMx = dialog.getChecked_FoundProducts_iMx();
                    m_FoundProducts_V850 = dialog.getChecked_FoundProducts_V850();
                    m_CreateProductList_iMx = dialog.getChecked_CreateProductList_iMx();
                    m_CreateProductList_V850 = dialog.getChecked_CreateProductList_V850();

                    // raise progress popup
                    m_ProgressForm = new ProgressForm();
                    m_ProgressForm.vSetLineX(1, string.Format("Reading files and check diagrams in {0}", pkg.Name));
                    m_ProgressForm.vSetLineX(2, "");
                    m_ProgressForm.vSetLineX(3, "");
                    m_ProgressForm.Update();
                    m_ProgressForm.Show();

                    if (m_FoundProducts_iMx == true)
                    {
                        m_CurrentJob = enCurrentJob.FoundProducts_iMx;
                        m_Compilerenvfilter = "Gen3ArmMake";
                        m_Customerprojectfilter = "G3G";

                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "\nFound i.Mx Products");

                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Path: " + m_Path);
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Package: " + pkg.Name);
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "");

                        // check xml config files
                        DirSearch(m_Path);

                        // check selected Diagrams
                        ProcessAllPkgs(pkg);

                        // write reports for info
                        AnalyseDiagrams_Report();
                        WriteXMLConfigurationFilesReport();

                        // compare Diagrams and XML ConfigFiles
                        CompareDiagramsAndXMLConfigFiles();

                        Write_ProductListConfigXML_all();

                        // write doubled found products
                        Write_ProductListConfigXML_double();
                        MessageBox.Show(string.Format("Finished!\n\nYou can found the report here:\n{0}", m_ReportFileName));
                    }

                    if (m_CreateProductList_iMx == true)
                    {
                        string ExcelFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\ProductDeclarationList_iMx" + ".xls";
                        m_FileLineNumer = 1;
                        m_WriteExcelFile.OpenFile(ExcelFileName);

                        m_CurrentJob = enCurrentJob.FoundProducts_iMx;
                        m_Compilerenvfilter = "Gen3ArmMake";
                        m_Customerprojectfilter = "G3G";

                        // check xml config files
                        DirSearch(m_Path);

                        WriteExcelProductList_Result();

                        // close the file
                        m_WriteExcelFile.SaveFile();

                    }
                    if (m_FoundProducts_V850 == true)
                    {
                        m_CurrentJob = enCurrentJob.FoundProducts_V850;

                        m_Compilerenvfilter = "G3CDGBMake";
                        m_Customerprojectfilter = "G3G";
                        
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "\nFound V850 Products");

                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Path: " + m_Path);
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Package: " + pkg.Name);
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "");

                        // check xml config files
                        DirSearch(m_Path);

                        // check selected Diagrams
                        ProcessAllPkgs(pkg);

                        // write reports for info
                        AnalyseDiagrams_Report();
                        WriteXMLConfigurationFilesReport();

                        // compare Diagrams and XML ConfigFiles
                        CompareDiagramsAndXMLConfigFiles();

                        Write_ProductListConfigXML_all();

                        // write doubled found products
                        Write_ProductListConfigXML_double();
                        MessageBox.Show(string.Format("Finished!\n\nYou can found the report here:\n{0}", m_ReportFileName));
                    }

                    // close progress popup
                    m_ProgressForm.Dispose();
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
                 String[] FileList = Directory.GetFiles(sDir);

                 // first found all used products
                 foreach (string f in FileList)
                 {
                     // check only prj_gmge_pack.xml -> all other files in this file are included
                     CreateProductlist(f);
                 }

                 // second found all used productsdeclaration 
                 foreach (string f in FileList)
                 {
                     // 
                     CheckXML_File(f);
                 }
            }
            catch (System.Exception excpt)
            {
                m_BaseCommands.WriteToReportFile(m_ReportFileName, " !!!!! Exeption -------------------------------------");
                m_BaseCommands.WriteToReportFile(m_ReportFileName, " Message" + excpt.Message);
                m_BaseCommands.WriteToReportFile(m_ReportFileName, " !!!!! Exeption -------------------------------------");
                Console.WriteLine(excpt.Message);
            }
        }


        void CreateProductlist(string f)
        {
            //     m_BaseCommands.WriteToReportFile(m_ReportFileName, m_CounterFiles + ", " + f);
            m_CounterFiles++;

            string fNamePackageFile = null;
            // check only this file -> all other files in this file are included
            if (m_CurrentJob == enCurrentJob.FoundProducts_iMx)
            {
                fNamePackageFile = "prj_gmge_pack.xml";
            }
            else if (m_CurrentJob == enCurrentJob.FoundProducts_V850)
            {
                fNamePackageFile = "ai_projects_pack.xml";
            }

            if (fNamePackageFile != null)
            {
                if (f.Contains(fNamePackageFile))
                {
                    XmlDocument xmlDoc = new XmlDocument(); // Create an XML document object
                    xmlDoc.Load(f); // Load the XML document from the specified file

                    // Get elements
                    XmlNodeList propertys = xmlDoc.GetElementsByTagName("productgroup");
                    foreach (XmlNode node in propertys)
                    {
                        ProductDescriptions NewProductGroup = new ProductDescriptions();
                        NewProductGroup.m_ProductDeclarationName = FoundValue(node, "name");
                        if (NewProductGroup.m_ProductDeclarationName != null)
                        {

                            // check for productdeclaration's
                            foreach (XmlNode child in node.ChildNodes)
                            {
                                if (child.Name.Equals("product"))
                                {
                                    ProductDescriptions NewProduct = new ProductDescriptions();
                                    NewProduct.m_ProductDeclarationName = FoundValue(child, "name");
                                    NewProduct.m_ProductName = NewProductGroup.m_ProductDeclarationName;
                                    NewProduct.m_FileName = f;

                                    string NewProductString = NewProduct.m_ProductDeclarationName.ToLower() + ", " + NewProduct.m_ProductName + ", " + NewProduct.m_FileName;

                                    string NewProductAll = m_CounterNewProducts.ToString() + ": " + NewProductString;
                                    m_CounterNewProducts++;
                                    m_ProductListConfigXML_all.Add(NewProductAll);

                                    // add new Productgroup to ProductList
                                    if (m_ProductListConfigXML.ContainsKey(NewProduct.m_ProductDeclarationName.ToLower()))
                                    {
                                        // for reporting add always found product to this list
                                        if (!m_ProductListConfigXML_double.Contains(NewProductString))
                                        {
                                            m_ProductListConfigXML_double.Add(NewProductString);
                                        }
                                    }
                                    else
                                    {
                                        m_ProductListConfigXML.Add(NewProduct.m_ProductDeclarationName.ToLower(), NewProduct);
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }


        void CheckXML_File(string f)
        {
            //     m_BaseCommands.WriteToReportFile(m_ReportFileName, m_CounterFiles + ", " + f);
            m_CounterFiles++;
            string fNameProductsFile = null;
            // check only this file -> all other files in this file are included
            if (m_CurrentJob == enCurrentJob.FoundProducts_iMx)
            {
                fNameProductsFile = "prj_gmge_prod.xml";
            }
            else if (m_CurrentJob == enCurrentJob.FoundProducts_V850)
            {
                fNameProductsFile = "ai_projects_prod.xml";
            }

            if (fNameProductsFile != null)
            {
                if (f.Contains(fNameProductsFile))
                {
                    XmlDocument xmlDoc = new XmlDocument(); // Create an XML document object
                    xmlDoc.Load(f); // Load the XML document from the specified file

                    // open productgroups
                    XmlNodeList propertys = xmlDoc.GetElementsByTagName("productgroup");
                    foreach (XmlNode node in propertys)
                    {
                        // get the name
                        ProductDescriptions NewProductGroup = new ProductDescriptions();
                        NewProductGroup.m_ProductDeclarationName = FoundValue(node, "name");
                        if (NewProductGroup.m_ProductDeclarationName != null)
                        {
                            //        m_BaseCommands.WriteToReportFile(m_ReportFileName, "ProductGroup: " + NewProductGroup.m_ProductName);

                            // found dependencies of the productgroup to add these dependencies to products
                            FoundDependencies(node, "dependencies", "library", "name", NewProductGroup);

                            // check for productdeclaration's
                            foreach (XmlNode child in node.ChildNodes)
                            {
                                if (child.Name.Equals("productdeclaration"))
                                {
                                    string NameProductdeclaration = FoundValue(child, "name");

                                    if (m_ProductListConfigXML.ContainsKey(NameProductdeclaration.ToLower()))
                                    {
                                        int iIndex = m_ProductListConfigXML.IndexOfKey(NameProductdeclaration.ToLower());
                                        ProductDescriptions NewProductDeclaration = (ProductDescriptions)m_ProductListConfigXML.GetByIndex(iIndex);
                                        if (NewProductDeclaration.m_ProductName.Equals(NewProductGroup.m_ProductDeclarationName))
                                        {
                                            //       m_BaseCommands.WriteToReportFile(m_ReportFileName, "ProductDeclaration: " + NewProductDeclaration.m_ProductName);
                                            FoundDependencies(child, "dependencies", "library", "name", NewProductDeclaration);

                                            // Lips from ProductGroup to ProductDeclaration
                                            if (NewProductGroup.m_LibraryList.Count > 0)
                                            {
                                                foreach (String LibraryName in NewProductGroup.m_LibraryList)
                                                {
                                                    if (!(NewProductDeclaration.m_LibraryList.Contains(LibraryName)))
                                                    {
                                                        // add the correct names to the list (use not Normelize(...))
                                                        NewProductDeclaration.m_LibraryList.Add(LibraryName);
                                                    }
                                                }
                                            }

                                            m_ProductListConfigXML.Remove(NameProductdeclaration.ToLower());
                                            m_ProductListConfigXML.Add(NameProductdeclaration.ToLower(), NewProductDeclaration);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private string  FoundValue(XmlNode node , string NameAttribute)
        {
            string RetString = null;
            bool fFilter = true;
            foreach (XmlAttribute attribute in node.Attributes)
            {
               if (attribute.Name.Equals(NameAttribute))
               {
                   RetString = attribute.Value; 
               }

               if (attribute.Name.Equals("compilerenvfilter") && ( m_Compilerenvfilter != null)) 
               {
                   if(!( attribute.Value.Equals(m_Compilerenvfilter)))
                   {
                       fFilter = false;
                   }
               }

               if (attribute.Name.Equals("customerprojectfilter") && (m_Customerprojectfilter != null ))
               {
                   if(!( attribute.Value.Equals(m_Customerprojectfilter)))
                   {
                       fFilter = false;
                   }
               }
            }

            
            if(fFilter == true)
            {
                return RetString;
            }
            return null;
        }

        private bool fCheckEnviroment(XmlNode node)
        {
            bool fRet = true;
            foreach (XmlAttribute attribute in node.Attributes)
            {
                if (attribute.Name.Equals("compilerenvfilter") && (m_Compilerenvfilter != null)) 
                {
                    if (!(attribute.Value.Equals(m_Compilerenvfilter)))
                    {
                        fRet = false;
                    }
                }

                if (attribute.Name.Equals("customerprojectfilter") && (m_Customerprojectfilter != null))
                {
                    if (!(attribute.Value.Equals(m_Customerprojectfilter)))
                    {
                        fRet = false;
                    }
                }
            }
            return fRet;
        }

        private void FoundDependencies(XmlNode node, string ChildName, string NodeName, string ValueName, ProductDescriptions NewProductGroup)
        {

            // found libs which defind in the product group
            foreach (XmlNode child in node.ChildNodes)
            {
 //   m_BaseCommands.WriteToReportFile(m_ReportFileName, "FoundDependencies 1: " + child.Name);
                 if (child.Name.Equals(ChildName))
                 {
                    if ((child.ChildNodes != null) && fCheckEnviroment(child))
                    {
                        foreach (XmlNode childnode in child.ChildNodes)
                        {
 //   m_BaseCommands.WriteToReportFile(m_ReportFileName, "FoundDependencies 2: " + childnode.Name);

                            if ((childnode.Attributes != null) && (childnode.Name.Equals(NodeName)))
                            {

                                String Library = FoundValue(childnode, ValueName); ;

                                if (Library != null)
                                {
                                    if (!(NewProductGroup.m_LibraryList.Equals(Library)))
                                    {
//            m_BaseCommands.WriteToReportFile(m_ReportFileName, "FoundDependencies add -->: " + Library);
                                        NewProductGroup.m_LibraryList.Add(Library);
                                    }
                                }
                            }
                        }
                    }
                }
                m_ProgressForm.vUpdateProgress("Reading Files: ", true);
            }
        }

        private void AnalyseDiagrams_Report()
        {
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "\n-----------------------------------------------------");         
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found in Diagrams ");
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "-----------------------------------------------------");
   
            foreach (DiagramDescription Diagram in m_DiagramList)
            {
                m_BaseCommands.WriteToReportFile(m_ReportFileName, "Diagramm: " + Diagram.DiagramName + ", " + Diagram.Path);

                IList ComponentsList = Diagram.m_DiagramElementsList.GetKeyList();
       
                foreach (String ComponentID in ComponentsList)
                {
                    EA.Element MyEAElement = (EA.Element)curRepo.GetElementByID(Convert.ToInt32(ComponentID));

                    // if is the component a valid product (links from the component) 
                    // or is only one element in the diagram
                    if (fCheckIfElementIsProduct(MyEAElement, ComponentsList) || (ComponentsList.Count == 1))
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "    Product: " + MyEAElement.Name + " (" + MyEAElement.Type + ")");
                        
                        ProductDescriptions NewProduct = null;
                        if (m_ProductListDiagrams.ContainsKey(NormelizeName(MyEAElement.Name.ToLower())))
                        {
                            int iIndex = m_ProductListDiagrams.IndexOfKey(NormelizeName(MyEAElement.Name.ToLower()));
                            NewProduct = (ProductDescriptions)m_ProductListDiagrams.GetByIndex(iIndex);
                        }
                        else
                        {                           
                            NewProduct = new ProductDescriptions();
                            NewProduct.m_ProductDeclarationName = NormelizeName(MyEAElement.Name.ToLower());
                        }
                        
                        foreach (EA.Connector theConnector in MyEAElement.Connectors)
                        {
                            EA.Element client = (EA.Element)curRepo.GetElementByID(theConnector.ClientID);
                            EA.Element supplier = (EA.Element)curRepo.GetElementByID(theConnector.SupplierID);

                            if( fCheckIfElementIsValidComponent(MyEAElement, client, supplier, ComponentsList))
                            {
                                m_BaseCommands.WriteToReportFile(m_ReportFileName, "        used Component: " + supplier.Name);
                                if(!(NewProduct.m_LibraryList.Contains(NormelizeName(supplier.Name.ToLower()))))
                                {
                                    NewProduct.m_LibraryList.Add(NormelizeName(supplier.Name.ToLower()));
                                }
                            }
                        }

                        if (m_ProductListDiagrams.ContainsKey(NormelizeName(MyEAElement.Name.ToLower())))
                        {
                            m_ProductListDiagrams.Remove(NormelizeName(MyEAElement.Name.ToLower()));
                        }
                        // always
                        m_ProductListDiagrams.Add(NormelizeName(NewProduct.m_ProductDeclarationName.ToLower()), NewProduct);

                    }

                    m_ProgressForm.vUpdateProgress("Writing Report: ", true);
                }
            }
        }

        private bool fCheckIfElementIsProduct(EA.Element MyEAElement, IList ComponentsList)
        {
            bool fRet = false;
             foreach (EA.Connector theConnector in MyEAElement.Connectors)
            {
                EA.Element client = (EA.Element)curRepo.GetElementByID(theConnector.ClientID);
                EA.Element supplier = (EA.Element)curRepo.GetElementByID(theConnector.SupplierID);

                bool Condition_1 = client.Name.Equals(MyEAElement.Name);
                bool Condition_2 = false;

                if (Condition_1 == true)
                {
                    foreach (String ComponentID in ComponentsList)
                    {
                        if (ComponentID.Equals(supplier.ElementID.ToString()))
                        {
                            Condition_2 = true;
                            break;
                        }
                    }

                    if (Condition_1 && Condition_2)
                    {
                        //             m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found Product : " + MyEAElement.Name + ", client: "  + client.Name + ", supplier : " + supplier.Name);
                        fRet = true;
                        break;
                    }
                }
            }
            return fRet;
        }


        private bool fCheckIfElementIsValidComponent(EA.Element MyEAElement, EA.Element client , EA.Element supplier, IList ComponentsList)
        {
            bool fRet = false;

            bool Condition_1 = client.Name.Equals(MyEAElement.Name);
            bool Condition_2 = false;

            if (Condition_1 == true)
            {
                foreach (String ComponentID in ComponentsList)
                {
                    if (ComponentID.Equals(supplier.ElementID.ToString()))
                    {
                        Condition_2 = true;
                        break;
                    }
                }

                if (Condition_1 && Condition_2)
                {
            //        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found Connection : " + MyEAElement.Name + ", client: " + client.Name + ", supplier : " + supplier.Name);
                    fRet = true;
                }
            }

            return fRet;
        }


        private void WriteXMLConfigurationFilesReport()
        {
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "\n-----------------------------------------------------");         
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "Found in XML configuration files " );
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "-----------------------------------------------------");   
            
            {
                int Index = m_ProductListConfigXML.IndexOfKey("prj_overall");
                if (Index >= 0)
                {
                    ProductDescriptions NewProduct = (ProductDescriptions)m_ProductListConfigXML.GetByIndex(Index);
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "NewProduct: " + NewProduct.m_ProductDeclarationName + ", " + NewProduct.m_ProductName + ", " + NewProduct.m_FileName);

                    foreach (String child in NewProduct.m_LibraryList)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "Product: " + child);

                        fFoundInList(child, "    Used LIB: ");
                        m_ProgressForm.vUpdateProgress("Writing Report: ", true);
                    }
                }
            }
        }

  
        private bool fFoundInList(String child, String space)
        {
            bool fRet = false;
            String ProductName = NormelizeName(child);

            if (m_ProductListConfigXML.ContainsKey(ProductName))
            {
                int IndexChild = m_ProductListConfigXML.IndexOfKey(ProductName);
                if (IndexChild >= 0)
                {
                    ProductDescriptions NewChildProduct = (ProductDescriptions)m_ProductListConfigXML.GetByIndex(IndexChild);
      //    m_BaseCommands.WriteToReportFile(m_ReportFileName, "Product: " + NewChildProduct.m_ProductDeclarationName + ", " + NewChildProduct.m_ProductName + ", " + NewChildProduct.m_FileName);

                    foreach (String ChildProduct in NewChildProduct.m_LibraryList)
                    {
                        String LibName = NormelizeName(ChildProduct);
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, space + LibName);
                        String mySpace = "    " + space;
                        fFoundInList(ChildProduct, mySpace);

                        m_ProgressForm.vUpdateProgress("Writing Report: ", true);
                    }
                    fRet = true;
                }
            }
            return fRet;
        }

        private String NormelizeName(String Name)
        {

            String ChangedName = Name.Replace("_so.so", "");
            ChangedName = ChangedName.Replace("_a.a", "");
            ChangedName = ChangedName.Replace("_out.out", "");
            ChangedName = ChangedName.Replace("-gm_my16", "");
            ChangedName = ChangedName.Replace("-gmg2", "");
            ChangedName = ChangedName.Replace("-GMG2", "");

            ChangedName = Normelize("_a", ChangedName);
            ChangedName = Normelize("_so", ChangedName);
            ChangedName = Normelize("_lib", ChangedName);
            ChangedName = Normelize("-gm", ChangedName);
     //       ChangedName = Normelize(".a", ChangedName);

            return ChangedName.ToLower();
        }
        
        private String Normelize(String ReplaceString, String Name)
        {
            String NormelizedName = Name;
            if (NormelizedName.EndsWith(ReplaceString))
            {
                NormelizedName = NormelizedName.TrimEnd(ReplaceString.ToCharArray());
            }
            return NormelizedName;
        }


        private void CompareDiagramsAndXMLConfigFiles()
        {
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "\n-----------------------------------------------------");
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "Compare XML configuration files and diagrams");
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "-----------------------------------------------------");
            if (m_ProductListConfigXML.ContainsKey("prj_overall"))
            {
                int Index = m_ProductListConfigXML.IndexOfKey("prj_overall");
                if(Index >= 0)
                {
                    ProductDescriptions NewProduct = (ProductDescriptions)m_ProductListConfigXML.GetByIndex(Index);

                    // found all Libs from product prj_overall -> this is the entry point of compare
                    foreach (String child in NewProduct.m_LibraryList)
                    {
                        fCompareList(child, "    ", false);
                        m_ProgressForm.vUpdateProgress("Comparing: ", true);
                    }
                }
            }
            IList DiagramsList = m_ProductListDiagrams.GetKeyList();
            foreach (String Diagram in DiagramsList)
            {
                int Index = m_ProductListConfigXML.IndexOfKey(Diagram);

                if (Index < 0)
                {
                    m_BaseCommands.WriteToReportFile(m_ReportFileName, "\nProduct is not in xml configuration: " + Diagram);
                }
            }
        }


        private bool fCompareList(String child, String space, bool fSubList)
        {
            bool fRet = false;
            String ProductName = NormelizeName(child);
           
            if (m_ProductListConfigXML.ContainsKey(ProductName))
            {
                int IndexChildXML = m_ProductListConfigXML.IndexOfKey(ProductName);
                int IndexChildDiag = m_ProductListDiagrams.IndexOfKey(ProductName);

                if ((IndexChildXML >= 0) && (IndexChildDiag >= 0))
                {
                    ProductDescriptions NewChildXML = (ProductDescriptions)m_ProductListConfigXML.GetByIndex(IndexChildXML);
                    ProductDescriptions NewChildDiag = (ProductDescriptions)m_ProductListDiagrams.GetByIndex(IndexChildDiag);

                    m_BaseCommands.WriteToReportFile(m_ReportFileName, space + "\nProduct found in both: " + ProductName);

                    // take XML file and check diagram
                    foreach (String CheckProduct in NewChildXML.m_LibraryList)
                    {
                        String DiagramProductName = NormelizeName(CheckProduct);
                        int IndexDiagramProduct = NewChildDiag.m_LibraryList.IndexOf(DiagramProductName);
                        if (IndexDiagramProduct >= 0)
                        {
                            //         m_BaseCommands.WriteToReportFile(m_ReportFileName, space + "Found in both " + CheckProduct);
                        }
                        else
                        {
                            m_BaseCommands.WriteToReportFile(m_ReportFileName, space + "!!! not found in Diagram " + CheckProduct + " !!!");
                        }
                    }

                    // take diagram and check xml file
                    foreach (String CheckProduct in NewChildDiag.m_LibraryList)
                    {
                        String XMLProductName = NormelizeName(CheckProduct);
                        int IndexXMLProduct = NewChildXML.m_LibraryList.IndexOf(XMLProductName);
                        if (IndexXMLProduct < 0)
                        {
                            m_BaseCommands.WriteToReportFile(m_ReportFileName, space + "!!! only in Diagram: " + CheckProduct + " !!!");
                        }
                    }

                    // check sub libs ...
                    foreach (String CheckProduct in NewChildXML.m_LibraryList)
                    {
                        String MySpace = "    ";
                        fCompareList(CheckProduct, MySpace, true);
                    }

                    /*
                    foreach (String ChildProduct in NewChildXML.m_LibraryList)
                    {
                        String LibName = ChangeName(ChildProduct);
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, space + LibName);

                        m_ProgressForm.vUpdateProgress("Comparing: ", true);
                    }
                     */
                    fRet = true;
                }
                else if (IndexChildXML <  0) 
                {
                    if (fSubList == false)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, space + "\n !!! Product not found in Diagram: " + ProductName + " !!!");
                    }
                }
                else if (IndexChildDiag < 0)
                {
                    if (fSubList == false)
                    {
                        m_BaseCommands.WriteToReportFile(m_ReportFileName, space + "\n !!! Product not found in Diagram: " + ProductName + " !!!");
                    }
                }

            }
            return fRet;
        }
        

        private void Write_ProductListConfigXML_all()
        {
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "\n-----------------------------------------------------");
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "ProductListConfigXML_all");
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "-----------------------------------------------------");

            foreach (String AllProducts in m_ProductListConfigXML_all)
            {
                m_BaseCommands.WriteToReportFile(m_ReportFileName, AllProducts);
            }
        }

        private void Write_ProductListConfigXML_double()
        {
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "\n-----------------------------------------------------");
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "ProductListConfigXML_double");
            m_BaseCommands.WriteToReportFile(m_ReportFileName, "-----------------------------------------------------");

            int iCounter = 1;
            foreach (String DoubleProduct in m_ProductListConfigXML_double)
            {
                m_BaseCommands.WriteToReportFile(m_ReportFileName, iCounter + ": " + DoubleProduct);
                iCounter++;
            }
        }

        private void WriteExcelProductList_Result()
        {
            int Index = m_ProductListConfigXML.IndexOfKey("prj_overall");
            if (Index >= 0)
            {

                // write headline: all products
                ProductDescriptions NewProduct = (ProductDescriptions)m_ProductListConfigXML.GetByIndex(Index);
                m_BaseCommands.WriteToReportFile(m_ReportFileName, "NewProduct: " + NewProduct.m_ProductDeclarationName + ", " + NewProduct.m_ProductName + ", " + NewProduct.m_FileName);
                int iRow = 2;
                foreach (String child in NewProduct.m_LibraryList)
                {
                    
                    m_WriteExcelFile.WriteToFile(m_FileLineNumer, iRow, child);
                    iRow++;

               //     fFoundInList(child, "    Used LIB: ");
                    m_ProgressForm.vUpdateProgress("Writing Report: ", true);
                }
                m_FileLineNumer++;

                IList ProductList = m_ProductListConfigXML.GetKeyList();

                foreach (String MyProduct in ProductList)
                {
                    iRow = 1;
                    string Product = NormelizeName(MyProduct.ToLower());
                    if(!(Product.Contains("prj_overall")) && (!(NewProduct.m_LibraryList.Contains(Product))))
                    {
 
                        bool fIsLibInList = false;

                        // check if child / lib in list of progs
                        foreach (String child in NewProduct.m_LibraryList)
                        {
                            int ChildIndex = m_ProductListConfigXML.IndexOfKey(NormelizeName(child.ToLower()));
                            if (ChildIndex >= 0)
                            {
                                ProductDescriptions ChildProduct = (ProductDescriptions)m_ProductListConfigXML.GetByIndex(ChildIndex);
                                foreach (String Library in ChildProduct.m_LibraryList)
                                {
                                    if (NormelizeName(Library.ToLower()).Contains(NormelizeName(Product.ToLower())))
                                    {
                                        fIsLibInList = true;
                                        break;
                                    }
                                }

                                if (fIsLibInList == true)
                                {
                                    break;
                                }
                            }
                        }

                        // print out line with product
                        if (fIsLibInList == true)
                        {
                            m_WriteExcelFile.WriteToFile(m_FileLineNumer, iRow, MyProduct);
                            iRow++;

                            foreach (String child in NewProduct.m_LibraryList)
                            {
                                int ChildIndex = m_ProductListConfigXML.IndexOfKey(NormelizeName(child.ToLower()));
                                if (ChildIndex >= 0)
                                {
                                    bool fFound = false;

                                    ProductDescriptions ChildProduct = (ProductDescriptions)m_ProductListConfigXML.GetByIndex(ChildIndex);
                                    foreach (String Library in ChildProduct.m_LibraryList)
                                    {
                                        if (NormelizeName(Library.ToLower()).Contains(NormelizeName(Product.ToLower())))
                                        {
                                            m_WriteExcelFile.WriteToFile(m_FileLineNumer, iRow, "X");
                                            fFound = true;
                                            break;
                                        }
                                     }

                                     if (fFound == false)
                                     {
                                         m_WriteExcelFile.WriteToFile(m_FileLineNumer, iRow, "-");
                                     }
                                }
                                iRow++;
                            }

                            m_FileLineNumer++;
                        }
                    }
                }
            }
        }

        public override void doWithConnector(EA.Connector theConnector)
        {
        }

        public override void doWithPkg(EA.Package pkg)
        {     // nothing to do here ...
        }

        /* This is the overriden virtual from EATreeWalker. It is called on each element found during walk.
          * It will export the element to csv if it is an LPS component.
          */
        public override void doWithElem(EA.Element elem)
        {
            m_BaseCommands.WriteToLog("doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", Type: " + elem.Type + ", locked: " + elem.Locked.ToString() + "\n");
            //    m_BaseCommands.WriteToReportFile(m_ReportFileName, "doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", ElementID:" + elem.ElementID + ", Type: " + elem.Type + ", locked: " + elem.Locked.ToString());


            foreach (EA.Diagram diagram in elem.Diagrams)
            {
                CheckDiagram CheckMyDiagram = new CheckDiagram();
                DiagramDescription DiagramInfo = CheckMyDiagram.CheckNewDiagram(curRepo, diagram, elem.Name, getLevel_Path(2), m_LinkList, m_ComponentList);
                m_DiagramList.Add(DiagramInfo);
                m_ProgressForm.vUpdateProgress("Reading Diagrams: ", true);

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
            foreach (EA.Diagram diagram in pkg.Diagrams)
            {
                DiagramDescription DiagramInfo = CheckMyDiagram.CheckNewDiagram(curRepo, diagram, pkg.Name, getLevel_Path(2), m_LinkList, m_ComponentList);
                m_DiagramList.Add(DiagramInfo);
                m_ProgressForm.vUpdateProgress("Reading Diagrams: ", true);
            }
        }
    }
}