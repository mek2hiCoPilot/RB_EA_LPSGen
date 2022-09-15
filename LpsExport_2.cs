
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
    public class LpsExport_2 : EATreeWalk 
    {
        ProgressForm m_ProgressForm; // a global used progress popup
        EA.Repository m_curRepo;      // the repo to work on. Needs to be given on instanciation
        private EAControl m_BaseCommands = new EAControl();
        private ArrayList m_ProcessedIDs = new ArrayList();

        private SortedList m_ActualPkgPath = new SortedList();
        private SortedList m_UsedPkgPath = new SortedList();
        private SortedList m_Numeration  = new SortedList();

        private int m_UsedLevel = 0;
        private LPSItem_2 m_LPSItem_2 = new LPSItem_2();
                

        public const string SEPARTOR = ";";
  
        WriteExcelFile m_WriteExcelFile = new WriteExcelFile();
 
        private ArrayList m_LPS_ComponentList = new ArrayList();
        private ArrayList m_LPS_FoundComponent = new ArrayList();

        private ArrayList m_LPS_DiagramElementList = new ArrayList();

        private int m_FileLineNumer;

        public EA.Package m_PackageToStartLPSExportFrom;


        /* CTOR
         * Just to save the repository to work on.
         */
        public LpsExport_2(EA.Repository Repository) 
        {
            m_curRepo = Repository;
            m_BaseCommands.SetRepository(Repository);
            SetRepository(Repository);
 
            m_FileLineNumer = 1;
            m_UsedLevel = 0;
        }
            
        /*
         * Needed for (unit) testing 
        */
        public LpsExport_2()
        {
            m_FileLineNumer = 1;
        
        }



        /* Export an LPS from EA to CSV. The resulting csv will be saved as "LPS.csv" on desktop.
         */
        //public void doExport(LPSItem_2 LPSSItem_2)
        public void doExport()
        {

            //testDiagramInfo();
            EA.Package export_package = m_curRepo.GetTreeSelectedPackage();
            Console.WriteLine(export_package.Name.ToString());
            
            // Tasks
            // - Start the tool from the current Package to improve runtime performance -> done 
            // - cut the LPS Export from the other tools -> done 
            // - make the tool available to everyone and provide some info in a Wiki 
            // - add an error view output to the tool   
            // - make the settings load / writeable  
            // - make it non modal 
            // - add unit tests 


            LPSLayoutFormWrite_2 LpsForm;

            if (export_package != null)
            {
                // show diagram modifications dialog with diagram
                LpsForm = new LPSLayoutFormWrite_2(m_LPSItem_2, export_package.Name.ToString());
            }else{
               // show diagram modifications dialog with diagram
                LpsForm = new LPSLayoutFormWrite_2(m_LPSItem_2, null);
            }

            if (LpsForm != null)
            {
                // forward diagram name to dialog
                if (LpsForm.ShowDialog() == DialogResult.OK)
                {
                    m_LPSItem_2 = LpsForm.Get_LPSLayoutData();

                    m_level = 0;    //init hierachy level
                    DateTime dateTime = DateTime.Now;
                    string dt = dateTime.ToString("yyyy.MM.dd.H.mm_");
                    string ExcelFileName = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\" + dt + "LPS" + ".xls";

                    // raise progress popup
                    m_ProgressForm = new ProgressForm();
                    m_ProgressForm.vSetLineX(1, string.Format("Creating LPS: {0}", ExcelFileName));
                    m_ProgressForm.vSetLineX(2, "");
                    m_ProgressForm.vSetLineX(3, "");
                    m_ProgressForm.Update();
                    m_ProgressForm.Show();

                    // m_WriteExcelFile.OpenFile(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\LPS" + ".xls");
                    m_WriteExcelFile.OpenFile(ExcelFileName, m_LPSItem_2);

                    // write Headline
                    if (export_package.Name.ToString().Equals("Interfaces"))
                    {
                        writeInterfaceHeadline(m_WriteExcelFile);

                    }
                    else
                    {
                     
                    m_WriteExcelFile.WriteToFile(m_FileLineNumer, true, m_LPSItem_2);
                    }
                     m_FileLineNumer++;

                    //inizializzazione nodi
                    //  Collection nodeCollection = maindiagram.DiagramObjects;

                    m_LPS_DiagramElementList.Clear();

                    // check if the user selected to create LPS by tagged value
                    // should be removed see RB_EA_LPS_GEN Plans_CU1 
                    //if (m_LPSItem_2.m_CreateLPS_By_TaggedValue)
                    {

                         // check if the user selected to create LPS starting from  EA GUID package
                        if (m_LPSItem_2.m_radioButtonFromCurrentPackage)
                        {
                            ProcessAllPkgs(export_package);

                            
                            }
                        if (m_LPSItem_2.m_radioButtonFromRoot)
                        {
                            ProcessCompleteRepository(m_curRepo);   
                        
                        }
                        }
                    }




                    // close the file
                    m_WriteExcelFile.SaveFile();

                    // close progress popup
                    m_ProgressForm.Dispose();

                //NotUsedElements();
                }
            }

        private void writeInterfaceHeadline(WriteToFile writeToFile)
        {
            writeToFile.WriteToFile(m_FileLineNumer, 1, "Interface");
            writeToFile.WriteToFile(m_FileLineNumer, 2, "Components");
            writeToFile.WriteToFile(m_FileLineNumer, 3, "Methods");
            writeToFile.WriteToFile(m_FileLineNumer, 4, "Component + Interface GUID");
            writeToFile.WriteToFile(m_FileLineNumer, 5, "Interface GUID");
            writeToFile.WriteToFile(m_FileLineNumer, 6, "GMVCU_Supplier");
            writeToFile.WriteToFile(m_FileLineNumer, 7, "GMVCU_Team");
            writeToFile.WriteToFile(m_FileLineNumer, 8, "Connection Type");
        }

        private void testDiagramInfo()
        {
            EA.Diagram export;


            //* mek2hi: direct search of the Info package seems to be difficult so we check of the position of the current Diagram as first workaround
            //*  

            export = m_curRepo.GetCurrentDiagram();
            String name = export.Name;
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


        public bool filterOnTagBase(EA.Element interfaceComponent)
        {
            foreach (EA.TaggedValue theTags in interfaceComponent.TaggedValues)
            {
                if (theTags.Name.Equals("GMVCU_Team"))
                {
                   if ( theTags.Value.Equals("Audio"))
                    {
                        return false;
                    }
            }


            }
            return true;
        }
        
        


        public void exportInterfaceInformation(EA.Element a_interface, WriteToFile wtf)
        {
            /*
             * Safe Guard
             * */

            if (!a_interface.Type.Equals("Interface")) // if it is not an interface go home 
            {
                m_BaseCommands.WriteToLog("ERROR:" + a_interface.Name + " is NOT AN INTERFACE");
                return; 
            }



            System.Diagnostics.Debug.WriteLine(a_interface.Name + "," + a_interface.ElementGUID);
            m_BaseCommands.WriteToLog("Exporting Interface:" + a_interface.Name);
            
            EA.Collection connectorcollection = a_interface.Connectors;
            EA.Connector connector;
            

            EA.Element interfaceComponent;
            for (short c = 0; c < connectorcollection.Count; c++)
            {
                connector = (EA.Connector)connectorcollection.GetAt(c);


                /**
                 * The next part is not sufficient depending on from which Element to which Element the connection is done the roles are changing
                 * Means it depeneds on if the connection is done from Component to Interface or from interface to Component
                 * The better way is to get the client and the server and then to check which one is the interface and which one is the component and only the component should be used further
                */
                interfaceComponent=getTheComponentFromTheInterfaceConnector(connector);
                
                System.Diagnostics.Debug.WriteLine(connector.MetaType);
                
                System.Diagnostics.Debug.WriteLine((connector.MetaType == "Realisation") | (connector.MetaType == "Usage"));
                // if (classNome.Name != elem.Name) This does not work because sometimes the Interface has the same name as the Component e.g. IoHwAb, IoHwAb_PVTest_Dio, SERVICE.VariantHandler

                {
                    m_BaseCommands.WriteToLog("Current Checked Interface Component user oder realizer " + connector.MetaType + "," + interfaceComponent.Name + "," + interfaceComponent.ElementGUID + " Type " + interfaceComponent.Type);

                    if (((connector.MetaType == "Realisation") 
                        |(connector.MetaType == "Usage")) 
                        && interfaceComponent.Type == "Component"
                        && isfLPS_ID_Filter_ActivatedAndMatchesAndNoTwoDifferentLPS_IDS_AreIn(interfaceComponent)/*&& filterOnTagBase(interfaceComponent)*/)
                        //&& checkIfLPS_ID_Filter_isActivatedAndMatches(interfaceComponent)/*&& filterOnTagBase(interfaceComponent)*/)

                    {

                        m_BaseCommands.WriteToLog("Export Interface Component user oder realizer " + connector.MetaType + "," + interfaceComponent.Name + "," + interfaceComponent.ElementGUID + " Type " + interfaceComponent.Type);

                        wtf.WriteToFile(m_FileLineNumer, 2, interfaceComponent.Name);
                        wtf.WriteToFile(m_FileLineNumer, 3, connector.MetaType);
                        wtf.WriteToFile(m_FileLineNumer, 4, (interfaceComponent.ElementGUID + a_interface.ElementGUID));
                        wtf.WriteToFile(m_FileLineNumer, 5, a_interface.ElementGUID);

                        m_BaseCommands.WriteToLog("ClassifierID for component " + interfaceComponent.Name + " is " + interfaceComponent.ClassifierID);

                        ruleCheckAndHandle_isInterfaceComponentAnInstance(interfaceComponent);

                        if (interfaceComponent.Name.Equals("SERVICE.InternalAmpHandler"))
                        {
                            m_BaseCommands.WriteToLog("Found");
                        }
 

                        exportTagInfo(interfaceComponent, "GMVCU_Supplier", 6, wtf);
                        exportTagInfo(interfaceComponent, "GMVCU_Team", 7, wtf);


                        m_FileLineNumer++;

                        int methodcount = a_interface.Methods.Count;
                        
                        int parametercount;
                        EA.Method method;
                        EA.Collection collection;

                        // get the methods
                        for (short i = 0; i < methodcount; i++)
                        {
                            method = (EA.Method)a_interface.Methods.GetAt(i);
                            System.Diagnostics.Debug.WriteLine(method.Name + " ");
                            collection = method.Parameters;
                            parametercount = collection.Count;
                            wtf.WriteToFile(m_FileLineNumer, 3, "method " + (i + 1));
                            wtf.WriteToFile(m_FileLineNumer, 2, method.Name);
                            wtf.WriteToFile(m_FileLineNumer, 4, (method.MethodGUID + interfaceComponent.ElementGUID));
                            wtf.WriteToFile(m_FileLineNumer, 8, connector.MetaType);
                            //m_WriteExcelFile.WriteToFile(m_FileLineNumer, 5, classNome.ElementGUID);
                            m_FileLineNumer++;
                            // get the method parameters 
                            /*
                            for (short j = 0; j < parametercount; j++)
                            {
                                parameter = (EA.Parameter)collection.GetAt(j);
                                System.Diagnostics.Debug.Write(parameter.Name + " ");
                                System.Diagnostics.Debug.Write(parameter.Type);
                                System.Diagnostics.Debug.WriteLine("");
                            }
                            */

                        }
                    }
                }
            }
        }
         /**
         * The next part is not sufficient depending on from which Element to which Element the connection is done the roles are changing
         * Means it depeneds on if the connection is done from Component to Interface or from interface to Component
         * The better way is to get the client and the server and then to check which one is the interface and which one is the component and only the component should be used further
         */
        public EA.Element getTheComponentFromTheInterfaceConnector(EA.Connector connector)
        {
            EA.Element interfaceComponentTemp;
            EA.Element interfaceComponent;
            interfaceComponentTemp = m_curRepo.GetElementByID(connector.ClientID);
            if (interfaceComponentTemp.Type.Equals("Component"))
            {
                interfaceComponent = interfaceComponentTemp;
            }
            else
            {
                interfaceComponent = m_curRepo.GetElementByID(connector.SupplierID);
            }
            return interfaceComponent;
        }

        public bool exportTagInfo(EA.Element interfaceComponent, String tagname, int tagPosition,  WriteToFile wtf)
        {
            
            foreach (EA.TaggedValue theTags in interfaceComponent.TaggedValues)
            {
                if (theTags.Name.Equals(tagname))
                {
                    if (theTags.Value.Equals(""))
                    {
                        m_BaseCommands.WriteToLog("Error empty tag value found in " + interfaceComponent +" for the tag: "+theTags.Name);
                    }
                    else
                    {
                        wtf.WriteToFile(m_FileLineNumer, tagPosition, theTags.Value);
                        m_BaseCommands.WriteToLog("INTERFACEClient" + tagname + " = " + theTags.Value);
                        return true;
                    }
                }
            }
            return false;
        }

        private void ruleCheckAndHandle_isInterfaceComponentAnInstance(EA.Element interfaceComponent)
        {
                                if (interfaceComponent.ClassifierID != 0)
                                {
                                    m_WriteExcelFile.WriteToFile(m_FileLineNumer, 8, "No Component but an Instance please check ");
                                }
        }

     

        
        /* This is the overriden virtual from EATreeWalker. It is called on each element found during walk.
         * It will export the element to csv if it is an LPS component.
         */
        public override void doWithElem(EA.Element elem)
        {


                m_BaseCommands.WriteToLog("doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", Type: " + elem.Type + "\n");

                

                
            
                if (filterOutSupplierInterfacesThatHaveNoConnectionToProjectComponent(elem))
                {
                    return;
                }
            

            if (isElementSupported(elem))
            {

 
                if (isLPS_ID_Set(elem))
                {
                    m_LPS_FoundComponent.Add(elem.Name.ToLower());
                    // add numeration and currend used path/package
                    while (!CheckUsedPackage(getLevel()-1))
                    {
 
                        EA.Package pkg = GetUsedEAPackage();

                        if (pkg != null)
                        {
                            EA.Element EAElement = pkg.Element;
                            LPSItem_2 LPSPkgData = new LPSItem_2();
                            LPSPkgData.Copy(m_LPSItem_2);

                            if (EAElement != null)
                            {
                                LPSPkgData.AddValue_Numbering(GetNumeration());
                                foreach (EA.TaggedValue theTag in EAElement.TaggedValues)
                                {
                                    LPSPkgData.AddValue_TaggedValue(theTag);
                                }
                                LPSPkgData.AddValue_EA_Element(EAElement, null);
                                m_WriteExcelFile.WriteToFile(m_FileLineNumer, false, LPSPkgData);
                                m_FileLineNumer++;
                            }
                        }
                    }

                    LPSItem_2 LPSData = new LPSItem_2();
                    LPSData.Copy(m_LPSItem_2);
               
   
                    // iterate over all tagged values for this element
                    foreach (EA.TaggedValue theTag in elem.TaggedValues)
                    {
                        LPSData.AddValue_TaggedValue(theTag);
                    }
                    LPSData.AddValue_Numbering(GetComponentNumeration());

                    LPSData.AddValue_EA_Element(elem, getLevel_Path(2));
                    
                    m_WriteExcelFile.WriteToFile(m_FileLineNumer, false, LPSData);
                    m_FileLineNumer++;
                    //print Interface Infos
                    if (elem.Type == "Interface")
                    {
                        exportInterfaceInformation( elem, m_WriteExcelFile);
                    }     
                    
                    
                    
                }

                m_ProcessedIDs.Add(elem.ElementID);
            }

            m_ProgressForm.vUpdateProgress("Exporting: ", true);
        }
        /**
        * In case of ESO Interface export it can happen, that an interface exists but has no connections to an GMVCU Component
        * So if the Radio Button "ProjectInterfaceExportOnSupplierInterfaceFolder" is not selected we just return false   
        * If it is we go though the list of connectors and check the components on both ends if we find out 
        *   - that the interface has no connectors -> return true 
        *   - that there is only one connector that points to a Supplier component -> return true 
        *   - that there are several connectors but none of them points to a Project Component -> return false   
        *   - that no connector has a connection to a project Component -> retrun true 
         * We have to find at least one component that have the Filter LPS set but not the Main LPS set 
         * 
         * So the Main LPS_ID  is the Supplier LP ID  (for example "BASESW_LPS_ID") and it is an "Project export on a Supplier Interface folder"
        * That means if we find a component that has the Main LPS_ID set that means this is an Supplier component and needed to be sorted out 
        * 
        * */

        private bool filterOutSupplierInterfacesThatHaveNoConnectionToProjectComponent(EA.Element elem)
        {
            /**
             *  safe Guard
             * 
             */
            if (!elem.Type.Equals("Interface"))
            {
                m_BaseCommands.WriteToLog("Error the Element: " + elem.Name + " is not an interface"); 
               return false; // means we don't filter it out it stays in the loop 
            }   
            else if (!m_LPSItem_2.m_ProjectInterfaceExportOnSupplierInterfaceFolder)
            {
                return false;
            }
            else
            {
                EA.Collection connectorcollection = elem.Connectors;
                if (connectorcollection.Count==0)
                {
                    return true; // means we do filter it out 
                }
                EA.Connector connector;
                EA.Element interfaceComponent;
                for (short c = 0; c < connectorcollection.Count; c++)
                {
                    connector = (EA.Connector)connectorcollection.GetAt(c);
                    interfaceComponent=getTheComponentFromTheInterfaceConnector(connector);
                    /**
                     * Now we run through all tags and check if the Filter LPS ID is set on the component and not both IDS are set (that can happen only in ESO components)
                     * No this can also happen if  we  do the interface export where we filter out all non LPS Components 
                     * So we need teh information if this is an ESO export which is available 
                     */
                    bool filter_LPS_ID_Found = false;
                    bool main_LPS_ID_Found = false; 
                    
                    foreach (EA.TaggedValue theTags in interfaceComponent.TaggedValues)
                    {
                        if (theTags.Name.Equals(m_LPSItem_2.m_Main_LPS_Content))
                        {
                            main_LPS_ID_Found=true;
                        }
                        if (theTags.Name.Equals(m_LPSItem_2.m_Filter_LPS_Content))
                        {
                            filter_LPS_ID_Found=true;
                        }
                    }
                
                    if (main_LPS_ID_Found == false && filter_LPS_ID_Found == true)
                    {
                        return false;// means we don't filter it out it stays in the loop 
                    }
                }
                // all conectros checked no porject component found 
                return true; // means we filter it out 
           }
        }


        public bool isLPS_ID_Set(EA.Element elem )
        {
            
            foreach (EA.TaggedValue theTags in elem.TaggedValues)
            {
                if (String.Equals(theTags.Name, m_LPSItem_2.m_Main_LPS_Content))
                {
                    return true;
                    
                }
            }
            return false;
        }

        /**
         * Deprecated 
         *
         **/
        public bool isLPS_ID_Filter_isActivatedAndMatches(EA.Element elem)
        {
            if (!m_LPSItem_2.m_Filter_LPS_CheckBox) // if the filter is deactivated "!" everything should pass through thats why we return true here 
            {
                return true;
            }


            foreach (EA.TaggedValue theTags in elem.TaggedValues)
            {
                if (String.Equals(theTags.Name, m_LPSItem_2.m_Filter_LPS_Content))
                {
                    return true;

                }
            }
            return false;
        }
        public bool isfLPS_ID_Filter_ActivatedAndMatchesAndNoTwoDifferentLPS_IDS_AreIn(EA.Element elem)
        {
            
            if (!m_LPSItem_2.m_Filter_LPS_CheckBox) // if the filter is deactivated "!" everything should pass through thats why we return true here 
            {
                return true;
            }

            bool LPS_FilterContentSame = false; // the LPS ID is the same as the one in te Filter LPS Field Form 
            bool LPS_ContentSame = false; // the LPS ID is the same as the one in te general LPS Field Form 

            
            foreach (EA.TaggedValue theTags in elem.TaggedValues)
            {
                m_BaseCommands.WriteToLog("");
                if (String.Equals(theTags.Name, m_LPSItem_2.m_Filter_LPS_Content))
                {
                    
                    LPS_FilterContentSame = true;

                }
                if (String.Equals(theTags.Name, m_LPSItem_2.m_Main_LPS_Content))
                {
                    
                    LPS_ContentSame = true;
                
                }

            }
            /*
             * This one filters All Components out that don't have the MainPS ID set in the case Main and Filter are the same 
             *  This one is for the Project Interface Export 
             * */

             
            
              
             if (m_LPSItem_2.m_Filter_LPS_Content.Equals(m_LPSItem_2.m_Main_LPS_Content) && LPS_ContentSame == true && LPS_FilterContentSame == true)
            {
                return true;
            }
            // This one filters All Components out that have the not 
            if (LPS_ContentSame == false && LPS_FilterContentSame == true)
            {
                return true;
            }
            else 
            {
                return false;
            }
        }

        public bool isElementSupported(EA.Element elem)
        {
            return (elem.Type == "Component") || (elem.Type == "Artifact") || (elem.Type == "ExecutionEnvironment") || (elem.Type == "Interface");
        }


        public override void doWritePkgInfo(EA.Package pkg)
        {
            int iLevel = getLevel();
            m_BaseCommands.WriteToLog("doWritePkgInfo " + pkg.Name + "at level " +iLevel +"\"");
            
            EA.Element EAElement = pkg.Element;
            
            EA.Package pkgnew = pkg;
            EA.Element EAElementnew = pkgnew.Element;

            if (!m_ActualPkgPath.ContainsKey(iLevel)) {
                m_ActualPkgPath.Add(iLevel, pkg);
            } else {
                int Index = m_ActualPkgPath.IndexOfKey(iLevel);
                m_ActualPkgPath.SetByIndex(Index, pkg);
            }
 
        }

        private bool DisplayInLPS(EA.Element Element)
        {
            if (Element.Notes.IndexOf("[DOORSID") >= 0) {
                return true;
            }
            return false;
        }

        private bool IsDocumented(EA.Element Element) {
            bool Found = false;

            foreach (int ID in m_ProcessedIDs)
                if (Element.ElementID == ID)
                    Found = true;

            return Found;
        }	
        
        private void CheckElement(EA.Element ActualElement)
        {
            m_BaseCommands.WriteToLog("CheckElement(" + ActualElement.Name + ")");

            if (((ActualElement.Type == "Component") || (ActualElement.Type == "Interface") || (ActualElement.Type == "Class") || (ActualElement.Type == "DataStore")) /*&& (DisplayInLPS(ActualElement)) /*&& (GetLPSLevelFromNotes(ActualElement) <= m_LPSLevel) && (!IsDocumented(ActualElement)) */ )
            {
                m_BaseCommands.WriteToLog("+" + ActualElement.Name + ":" + (DisplayInLPS(ActualElement)).ToString() + ":" + (!IsDocumented(ActualElement)).ToString());

                string Notes = ActualElement.Notes;
                m_BaseCommands.WriteToLog("ProcessElement(" + ActualElement.Name + " ### " + Notes + ")");

                RemoveAllFormatSymbols(ref Notes);

                string DoorsID = "";
                GetTag("[DOORSID:", ref DoorsID, ref Notes);
                //GetDoorsID(ref DoorsID, ref Notes);
                RemoveFormatSymbolsFromEnds(ref DoorsID);
                TaggedVal.update(ActualElement, "GMMY16_LPS_ID", DoorsID, true, false);


                string Supplier = "";
                GetTag("[SUPPLIER:", ref Supplier, ref Notes);
                //GetSupplier(ref Supplier, ref Notes);
                RemoveFormatSymbolsFromEnds(ref Supplier);
                TaggedVal.update(ActualElement, "SUPPLIER", Supplier, true, false);

                string OSSLizenz = "";
                GetTag("[LICENCE:", ref OSSLizenz, ref Notes);
                RemoveFormatSymbolsFromEnds(ref OSSLizenz);
                TaggedVal.update(ActualElement, "LICENCE", OSSLizenz, true, false);

                string Team = "";
                GetTag("[TEAM:", ref Team, ref Notes);
                RemoveFormatSymbolsFromEnds(ref Team);
                TaggedVal.update(ActualElement, "TEAM", Team, true, false);

                string LinkNode = "";
                GetTag("[LINKNODE:", ref LinkNode, ref Notes);
                RemoveFormatSymbolsFromEnds(ref LinkNode);
                TaggedVal.update(ActualElement, "LINKNODE", LinkNode, true, false);

                string Vob = "";
                GetTag("[VOB:", ref Vob, ref Notes);
                RemoveFormatSymbolsFromEnds(ref Vob);
                TaggedVal.update(ActualElement, "VOB", Vob, true, false);

                string DocMgmnt = "";
                GetTag("[CLEARCASE:", ref DocMgmnt, ref Notes);
                RemoveFormatSymbolsFromEnds(ref DocMgmnt);
                TaggedVal.update(ActualElement, "CLEARCASE", DocMgmnt, true, false);

                string ShortName = "";
                GetTag("[SHORTNAME:", ref ShortName, ref Notes);
                RemoveFormatSymbolsFromEnds(ref ShortName);
                TaggedVal.update(ActualElement, "SHORTNAME", ShortName, true, false);

                string SWName = "";
                GetTag("[SWNAME:", ref SWName, ref Notes);
                RemoveFormatSymbolsFromEnds(ref SWName);
                TaggedVal.update(ActualElement, "SWNAME", SWName, true, false);

                RemoveAllTags(ref Notes);
                RemoveFormatSymbolsFromEnds(ref Notes);

                m_BaseCommands.WriteToLog("-> write to file");

     //           WriteToFile("\"" + DoorsID + "\"" + "\t" + "\"" + ActualElement.Name + "\"" + "\t" + "\"" + Notes + "\"" + "\t" + "\"" + Supplier + "\"" + "\t" + "\"" + OSSLizenz + "\"" + "\t" + "\"" + Team + "\"" + "\t" + "\"" + LinkNode + "\"" + "\t" + "\"" + Vob + "\"" + "\t" + "\"" + DocMgmnt + "\"" + "\t" + "\"" + ShortName + "\"" + "\t" + "\"" + ActualElement.Stereotype + "\"");

                m_BaseCommands.WriteToLog("-> add ID");
                m_ProcessedIDs.Add(ActualElement.ElementID);

                ActualElement.Notes = Notes;
                ActualElement.Update();
            }
            else
            {
                m_BaseCommands.WriteToLog("ProcessElement Else");
                if ((ActualElement.Type == "Class") &&  (!IsDocumented(ActualElement)))
                {
                    m_BaseCommands.WriteToLog("-" + ActualElement.Name + ":" + (DisplayInLPS(ActualElement)).ToString() + ":" + (!IsDocumented(ActualElement)).ToString());
      //              WriteToFile("NOT IN LPS!\t" + ActualElement.Name + "\t\t");
                    m_ProcessedIDs.Add(ActualElement.ElementID);
                }
            }

            m_BaseCommands.WriteToLog("ProcessElement End");
        }

        private void GetTag(string SearchString, ref string Result, ref string Notes)
        {
            int StartOfTag = 0;
            int EndOfTag = 0;

            Result = "";

            m_BaseCommands.WriteToLog("GetTag(" + SearchString + ")");

            StartOfTag = Notes.IndexOf(SearchString);
            if (StartOfTag >= 0)
            {
                EndOfTag = Notes.IndexOf(']', StartOfTag);
                if (EndOfTag >= 0)
                {
                    Result = Notes.Substring(StartOfTag + SearchString.Length, EndOfTag - StartOfTag - SearchString.Length);
                }

                int iLength = EndOfTag - StartOfTag + 2;
                if (iLength > Notes.Length){
                    iLength = Notes.Length;
                }
                Notes = Notes.Remove(StartOfTag, iLength);
            }

            m_BaseCommands.WriteToLog("Result: " + Result);
        }

        private void RemoveFormatSymbolsFromEnds(ref string Text)
        {
            Text = Text.TrimStart('\x0a');
            Text = Text.TrimEnd('\x0a');
        }

        private void RemoveAllTags(ref string Text)
        {
            int TagStart = 0;
            int TagEnd = 0;

            m_BaseCommands.WriteToLog("RemoveAllTags");

            while ((TagStart = Text.IndexOf("[")) >= 0)
            {
                if ((TagEnd = Text.IndexOf("]")) >= 0)
                {
                    //RemoveAllFormatSymbols tag
                    m_BaseCommands.WriteToLog("remove: " + Text.Substring(TagStart, TagEnd - TagStart + 1));
                    Text = Text.Remove(TagStart, TagEnd - TagStart + 1);
                }
                else
                {
                    //delete until end of text
                    m_BaseCommands.WriteToLog("remove: " + Text.Substring(TagStart, Text.Length - TagStart));
                    Text = Text.Remove(TagStart, Text.Length - TagStart);
                }
            }
            m_BaseCommands.WriteToLog("RemoveAllTags End");

        }

        private void RemoveAllFormatSymbols(ref string Text)
        {
            //       Text = Text.Replace("\n", "\x0a"); // Line Feed
          //  Text = Text.Replace("\n", "\x0d"); // Carriage Return
         //   Text = Text.Replace("\n", "\x06"); // Carriage Return
            Text = Text.Replace("\n", "& # 1 0"); // Carriage Return
            Text = Text.Replace("\r", "");
            Text = Text.Replace("\t", " ");
            Text = Text.Replace("\"", "");
        }


        public bool IsComponentInList(String Component)
        {
            bool fFound = false;
            foreach (String i2 in m_LPS_ComponentList)
            {
                if (i2.Equals(Component))
                {
                   fFound = true;
                   break;
                }
            }
            return fFound;
        }



        public void NotUsedElements()
        {
            foreach (String i1 in m_LPS_FoundComponent)
            {
                foreach (String i2 in m_LPS_ComponentList)
                {
                    if (i1.Equals(i2))
                    {
                        m_LPS_ComponentList.Remove(i2);
                        break;
                    }
                }
            }

            m_BaseCommands.WriteToLog("CheckList: Not found elements:\n");
            int iCounter = 1;
            foreach (String i2 in m_LPS_ComponentList)
            {
                m_BaseCommands.WriteToLog("not found (" + iCounter + "): " + i2);
                iCounter++;
            }

            m_BaseCommands.WriteToLog("CheckList: Found elements:\n");
            iCounter = 1;
            foreach (String i2 in m_LPS_FoundComponent)
            {
                m_BaseCommands.WriteToLog("found (" + iCounter + "): " + i2);
                iCounter++;
            }
        }

        public bool CheckUsedPackage(int iCurrentLevel)
        {
            m_BaseCommands.WriteToLog("CheckComponentPath \n");
            bool retEqual = true;
            bool fPkgIsChanged = false;

            EA.Package ActualPkg = null;
            EA.Package UsedPkg = null;

            if (iCurrentLevel >= 0)
            {
                int iFoundlevel = 0;

                // found actual level
                for (int iLoop = 1; iLoop <= iCurrentLevel; iLoop++)
                {
                
                    String ActualPath = "";
                    String UsedPath = "";

                    if (m_ActualPkgPath.ContainsKey(iLoop)) {
                        int Index = m_ActualPkgPath.IndexOfKey(iLoop);
                        ActualPkg = (EA.Package)m_ActualPkgPath.GetByIndex(Index);
                        if (ActualPkg != null)
                        {
                            ActualPath = ActualPkg.Name;
                        }
                    }

                    if (m_UsedPkgPath.ContainsKey(iLoop)) {
                        int Index = m_UsedPkgPath.IndexOfKey(iLoop);
                        UsedPkg = (EA.Package)m_UsedPkgPath.GetByIndex(Index);
                        if (UsedPkg != null)
                        {
                            UsedPath = UsedPkg.Name;
                        }
                    }

                    // set found level always
                    iFoundlevel = iLoop;

                    // check if the pkg is changed or lenght == 0 -> leave the loop
                    if (!(ActualPath.Equals(UsedPath)) || (UsedPath.Length == 0))
                    {
                        if (!m_UsedPkgPath.ContainsKey(iLoop))
                        {
                            m_UsedPkgPath.Add(iLoop, ActualPkg);
                        }
                        else
                        {
                            int Index = m_UsedPkgPath.IndexOfKey(iLoop);
                            m_UsedPkgPath.SetByIndex(Index, ActualPkg);
                        }

                        fPkgIsChanged = true;
                        break;
                    }
                }

                // check found level
                if (iFoundlevel > m_UsedLevel)
                {

                    m_UsedLevel++;
                    int iNumeration = 1;
                    if (!m_Numeration.ContainsKey(m_UsedLevel))
                    {
                        m_Numeration.Add(m_UsedLevel, iNumeration);
                    }
                    else
                    {
                        int iIndex = m_Numeration.IndexOfKey(m_UsedLevel);
                        iNumeration = (int)m_Numeration.GetByIndex(iIndex);
                        iNumeration++;
                        m_Numeration.SetByIndex(iIndex, iNumeration);
                    }

                    
                    if (m_ActualPkgPath.ContainsKey(m_UsedLevel))
                    {
                        int Index = m_ActualPkgPath.IndexOfKey(m_UsedLevel);
                        ActualPkg = (EA.Package)m_ActualPkgPath.GetByIndex(Index);
                    }

                    if (!m_UsedPkgPath.ContainsKey(m_UsedLevel))
                    {
                        m_UsedPkgPath.Add(m_UsedLevel, ActualPkg);
                    }
                    else
                    {
                        int Index = m_UsedPkgPath.IndexOfKey(m_UsedLevel);
                        m_UsedPkgPath.SetByIndex(Index, ActualPkg);
                    }

                    retEqual = false;
                }
                else if (iFoundlevel == m_UsedLevel)
                {
                    int IndexUsedPkg = -1;

                    // if a other package is changed: write package and restet numbering
                    if (fPkgIsChanged == true)
                    {
                        if ((IndexUsedPkg >= 0) && (ActualPkg != null))
                        {
                            m_UsedPkgPath.SetByIndex(IndexUsedPkg, ActualPkg);
                            retEqual = false;
                        }

                        // reset the numbering of sub elements
                        int iIndex = m_Numeration.IndexOfKey(m_UsedLevel + 1);
                        if (iIndex >= 0)
                        {
                            m_Numeration.SetByIndex(iIndex, 0);
                        }
                        // count the current level
                        iIndex = m_Numeration.IndexOfKey(m_UsedLevel );
                        if (iIndex >= 0)
                        {
                            int iNumeration = (int)m_Numeration.GetByIndex(iIndex);
                            iNumeration++;
                            m_Numeration.SetByIndex(iIndex, iNumeration);
                        }

                        retEqual = false;
                    }
                    else
                    {

                        int iNumeration = 1;
                        if (!m_Numeration.ContainsKey(m_UsedLevel + 1))
                        {
                            m_Numeration.Add(m_UsedLevel + 1, iNumeration);
                        }
                        else
                        {
                            int iIndex = m_Numeration.IndexOfKey(m_UsedLevel + 1);
                            iNumeration = (int)m_Numeration.GetByIndex(iIndex);
                            iNumeration++;
                            m_Numeration.SetByIndex(iIndex, iNumeration);
                        }
                    }
                }
                else
                {
                    // count found level
                    if (!m_Numeration.ContainsKey(iFoundlevel))
                    {
                        m_Numeration.Add(m_UsedLevel, 1);
                    }
                    else
                    {
                        int iIndex = m_Numeration.IndexOfKey(iFoundlevel);
                        int iNumeration = (int)m_Numeration.GetByIndex(iIndex);
                        iNumeration++;
                        m_Numeration.SetByIndex(iIndex, iNumeration);
                    }


                    // reset all others
                    for (int iLoop2 = iFoundlevel + 1; iLoop2 < 20; iLoop2++)
                    {
                        if (m_Numeration.ContainsKey(iLoop2))
                        {
                            int iIndex = m_Numeration.IndexOfKey(iLoop2);
                            m_Numeration.SetByIndex(iIndex, 0);
                        }

                        if (m_UsedPkgPath.ContainsKey(iLoop2))
                        {
                            int Index = m_UsedPkgPath.IndexOfKey(iLoop2);

                            UsedPkg = (EA.Package)m_UsedPkgPath.GetByIndex(Index);
                            if (UsedPkg != null)
                            {
                                UsedPkg.Name += iLoop2.ToString();
                                m_UsedPkgPath.SetByIndex(Index, UsedPkg);
                            }
                        }

                    }
                    m_UsedLevel = iFoundlevel;
                    retEqual = false;
                }
            } 

            return retEqual;
        }
        
 
        public string GetNumeration()
        {
            string retNumeration = "";

            for (int iLoop = 2; iLoop <=  m_UsedLevel; iLoop++)
            {
                if (m_Numeration.ContainsKey(iLoop))
                {
                    int iIndex = m_Numeration.IndexOfKey(iLoop);
                    int iNumeration = (int)m_Numeration.GetByIndex(iIndex);

                    retNumeration += iNumeration.ToString();
                    retNumeration += ".";
                }
            }
            return retNumeration;
        }


        public string GetComponentNumeration()
        {
            string retNumeration = "";

            for (int iLoop = 2; iLoop <= (m_UsedLevel +1) ; iLoop++)
            {

                if (m_Numeration.ContainsKey(iLoop))
                {
                    int iIndex = m_Numeration.IndexOfKey(iLoop);
                    int iNumeration = (int)m_Numeration.GetByIndex(iIndex);

                    retNumeration += iNumeration.ToString();
                    retNumeration += ".";
                }
            }
            return retNumeration;
        }


        public string GetUsedPackage()
        {
            string retUsedPath = "";
            if (m_UsedPkgPath.ContainsKey(m_UsedLevel))
            {
                int Index = m_UsedPkgPath.IndexOfKey(m_UsedLevel);
                EA.Package UsedPkg = (EA.Package)m_UsedPkgPath.GetByIndex(Index);
                if (UsedPkg != null)
                {
                    retUsedPath = UsedPkg.Name;
                    m_UsedLevel++;
                }
            }
            return retUsedPath;
        }


        public EA.Package GetUsedEAPackage()
        {
            EA.Package pgk = null;
            if (m_UsedPkgPath.ContainsKey(m_UsedLevel))
            {
                int Index = m_UsedPkgPath.IndexOfKey(m_UsedLevel);
                pgk = (EA.Package)m_UsedPkgPath.GetByIndex(Index);
            }
            return pgk;
        }

        public void setLPSItem(LPSItem_2 LPSItem_2)
        {
            m_LPSItem_2 = LPSItem_2;
        }
    }
}