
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
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation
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
            curRepo = Repository;
            m_BaseCommands.SetRepository(Repository);
            SetRepository(Repository);
 
            m_FileLineNumer = 1;
            m_UsedLevel = 0;
        }

        /* Export an LPS from EA to CSV. The resulting csv will be saved as "LPS.csv" on desktop.
         */
        public void doExport(LPSItem_2 LPSSItem_2)
        {

            
            EA.Package export_package = curRepo.GetTreeSelectedPackage();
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
                LpsForm = new LPSLayoutFormWrite_2(LPSSItem_2, export_package.Name.ToString());
            }else{
               // show diagram modifications dialog with diagram
                LpsForm = new LPSLayoutFormWrite_2(LPSSItem_2, null);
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
                    m_WriteExcelFile.WriteToFile(m_FileLineNumer, true, m_LPSItem_2);
                    m_FileLineNumer++;

                    //inizializzazione nodi
                    //  Collection nodeCollection = maindiagram.DiagramObjects;

                    m_LPS_DiagramElementList.Clear();
                    /*
                    int iCounterLink = 0;

                    // check if the user selected to create LPS by Diagram value -> mek2hi removed from latest Version 2 
                    
                    if ((m_LPSItem.m_CreateLPS_By_TaggedValue == false) && (export != null))
                    {
                        foreach (EA.DiagramLink edge in export.DiagramLinks)
                        {
                            iCounterLink++;
                            m_BaseCommands.WriteToLog("DiagramLink: " + edge.ToString() + ", " + edge.Path.ToString());
                        }

                        foreach (EA.DiagramObject diagram in export.DiagramObjects)
                        {
                            m_LPS_DiagramElementList.Add(diagram.ElementID.ToString());
                        }
                        ProcessCompleteRepository(curRepo); //added this here becasue this was always executed in the former implementation 
                    }
                    */
                    // check if the user selected to create LPS by tagged value
                    if (m_LPSItem_2.m_CreateLPS_By_TaggedValue)
                    {
                        // check if the user selected to create LPS starting from the current Diagram
                        /*
                        if (m_LPSItem.m_radioButtonFromCurrentDiagram)
                        
                        { 
                            // the current implementation checks if a diagram is selected if not the selection should not be possible but better check here again 
                            if (export != null)
                            {
                                export.Name.ToString(); 
                                export.PackageID.ToString();
                                EA.Package package = curRepo.GetPackageByID(export.PackageID);
                                package.Name.ToString();
                                m_PackageToStartLPSExportFrom = package;
                                //* mek2hi if we don't want to do the complete Repository
                                //* we have to call this method 
                                ProcessAllPkgs(m_PackageToStartLPSExportFrom);
                                // and the package we takte from the one where the current Diagram is 
                            }
                        } */
                         // check if the user selected to create LPS starting from  EA GUID package
                        if (m_LPSItem_2.m_radioButtonFromCurrentPackage)
                        {
                            ProcessAllPkgs(export_package);
                            /*
                            if (m_LPSItem_2.m_textBoxEAGUID!="")
                           {
                               EA.Package package1 = curRepo.GetPackageByGuid(m_LPSItem_2.m_textBoxEAGUID);
                               if (package1 != null)
                               {
                                   m_PackageToStartLPSExportFrom = package1;
                                   ProcessAllPkgs(m_PackageToStartLPSExportFrom);
                               }
                               else
                               {
                                   // show Popup ("The select GUID must be a package");
                                            
                               }
                               
                           }
                           else
                           {
                               // show Popup EAGUID must not be empty
                           }    
                                
                            */
                            
                            }
                        if (m_LPSItem_2.m_radioButtonFromRoot)
                        {
                            ProcessCompleteRepository(curRepo);   
                        
                        }
                        }
                    }




                    // close the file
                    m_WriteExcelFile.SaveFile();

                    // close progress popup
                    m_ProgressForm.Dispose();

                    NotUsedElements();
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

        public void printInterfaceInformation(EA.Element elem)
        {

            
            //if (elem.Name == "IoHwAb_AncMic")
            //{
            //    m_BaseCommands.WriteToLog("Breakpoint");
            //}


            // we want to print the interface information  
            // Name Of the Interface + GUID  
            // List of the Components + Metatype (Realization / Usage) + GUID 
            // List of functions returnvalue and parameters 
            // all standard LPS Items 
            
            String s= "'"+elem.Notes; // if the note has an "=" in the beginning this leads to a crash so this improvement here is needed
            m_WriteExcelFile.WriteToFile((m_FileLineNumer - 1), 9, s); 
            //elem.Notes writing lead to an exception on "IoHwAb_AncMic" Interface 
            // the note content is this ============================================================================= =======                       CONSTANTS  &  TYPES                       ======= =============================================================================
            // no clue at the moment what is the issue, I guess it is the "=" this is critical to add to an Excel cell, since note is not used at the moment I remove the feature here


            System.Diagnostics.Debug.WriteLine(elem.Name + "," + elem.ElementGUID);
            m_BaseCommands.WriteToLog("Exporting Interface:" + elem.Name);
            
            // get the links to the components 

            EA.Collection connectorcollection = elem.Connectors;
            EA.Connector connector;
            EA.Element classNome;
            for (short c = 0; c < connectorcollection.Count; c++)
            {
                connector = (EA.Connector)connectorcollection.GetAt(c);
                classNome = curRepo.GetElementByID(connector.ClientID);

                System.Diagnostics.Debug.WriteLine(connector.MetaType);
                //m_BaseCommands.WriteToLog("ComponentName: " + classNome.Name);
                //m_BaseCommands.WriteToLog("ConnectorType: "+ connector.MetaType);





                System.Diagnostics.Debug.WriteLine((connector.MetaType == "Realisation") | (connector.MetaType == "Usage"));
                // if (classNome.Name != elem.Name) This does not work because sometimes the Interface has the same name as the Component e.g. IoHwAb, IoHwAb_PVTest_Dio, SERVICE.VariantHandler
                 
                {

                    if (((connector.MetaType == "Realisation") | (connector.MetaType == "Usage")) && classNome.Type == "Component") 
                    {

                        m_BaseCommands.WriteToLog("Export Interface Component user oder realizer "+connector.MetaType + "," + classNome.Name + "," + classNome.ElementGUID + " Type " + classNome.Type);
                        
                        m_WriteExcelFile.WriteToFile(m_FileLineNumer, 2, classNome.Name);
                        m_WriteExcelFile.WriteToFile(m_FileLineNumer, 3, connector.MetaType);
                        m_WriteExcelFile.WriteToFile(m_FileLineNumer, 4, (classNome.ElementGUID + elem.ElementGUID));
                        //m_WriteExcelFile.WriteToFile(m_FileLineNumer, 5, elem.ElementGUID);
                        m_FileLineNumer++;
                      





                        int methodcount = elem.MethodsEx.Count;
                        int parametercount;
                        EA.Method method;
                        EA.Collection collection;
                        EA.Parameter parameter;
                        // get the methods
                        for (short i = 0; i < methodcount; i++)
                        {
                            method = (EA.Method)elem.Methods.GetAt(i);
                            System.Diagnostics.Debug.WriteLine(method.Name + " ");
                            collection = method.Parameters;
                            parametercount = collection.Count;
                            m_WriteExcelFile.WriteToFile(m_FileLineNumer, 3, "method " + (i + 1));
                            m_WriteExcelFile.WriteToFile(m_FileLineNumer, 2, method.Name);
                            m_WriteExcelFile.WriteToFile(m_FileLineNumer, 4, (method.MethodGUID + classNome.ElementGUID));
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

        
        /* This is the overriden virtual from EATreeWalker. It is called on each element found during walk.
         * It will export the element to csv if it is an LPS component.
         */
        public override void doWithElem(EA.Element elem)
        {
            bool fTaggedValueFound = false;
            bool fDiagramListFound = false;
            m_BaseCommands.WriteToLog("doWithElem: Level: " + m_level + ", Name:" + elem.Name + ", Type: " + elem.Type + "\n");



            if ((elem.Type == "Component") || (elem.Type == "Artifact") || (elem.Type == "ExecutionEnvironment") || (elem.Type == "Interface"))
                //*|| (elem.Type == "Interface") || (elem.Type == "Class")) )//&& (DisplayInLPS(ActualElement)) /*&& (GetLPSLevelFromNotes(ActualElement) <= m_LPSLevel)*/ && (!IsDocumented(elem)))
            {



                    // check if have element the tag GMMY16_LPS_ID
                if (m_LPSItem_2.m_CreateLPS_By_TaggedValue == true)
                {
                    foreach (EA.TaggedValue theTags in elem.TaggedValues)
                    {
                        if (String.Equals(theTags.Name, m_LPSItem_2.m_CreateByTaggedValue_Tag))
                        {
                            fTaggedValueFound = true;
                            break;
                        }
                    }
                }
                //check if element in diagram list
                else 
                {
                    foreach (String ElementID in m_LPS_DiagramElementList)
                    {
                        if (String.Equals(ElementID, elem.ElementID.ToString()))
                        {
                            fDiagramListFound = true;
                            m_LPS_DiagramElementList.Remove(ElementID);
                            break;
                        }
                    }
                }
                
                // if elememt have tagged value or is in diagram list
                if ((fTaggedValueFound == true) || (fDiagramListFound == true))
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
                        printInterfaceInformation(elem);
                           
                    
                    
                    
                }

                m_ProcessedIDs.Add(elem.ElementID);
            }

            m_ProgressForm.vUpdateProgress("Exporting: ", true);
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
    }
}