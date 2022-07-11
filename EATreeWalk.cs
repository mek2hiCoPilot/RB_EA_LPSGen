using System.Collections;
using System;
using System.Collections.Generic;

namespace RB_EA_LPSGen
{
    /* This class allows to recusrsively travel through an EA model and do actions on elements and pkg's.
    *  Each elemet or package will cause a call to a virtual function which can be overriden.
    */
    public class EATreeWalk
    {
        public int m_level = 0;     // counter for hierachy level
        private EAControl m_BaseCommands = new EAControl();
        private SortedList m_Level_Name = new SortedList();

        private bool fDeleteElement = false;
       /* This will process a complete repository.
         * @param: Repository: the EA repository to walk trhough
        */
        
        public void SetRepository(EA.Repository Repository){
            m_BaseCommands.SetRepository(Repository);
        }

        public void ProcessCompleteRepository(EA.Repository Repository)
        {
            // iterate over all pkg in that repository
            foreach (EA.Package pkg in Repository.Models)
            {

                
                ProcessAllPkgs(pkg);
            }
        }

        /* Process Packages
         * This funktion will recursively recall itself, if a pkg is in a pkg
         * @param: pkg: the EA package to process
         */
        public void ProcessAllPkgs(EA.Package pkg )
        {

            // inc level, because we entered a new pkg
            m_level++;

            setLevel_Path(m_level, pkg.Name);
            m_BaseCommands.WriteToLog("ProcessAllPkgs: level ++:" + m_level + ", Name:" + pkg.Name + ", Path: " + getLevel_Path(2) +"\n");

            doWritePkgInfo(pkg);


            
            // process elements in this package
            ProcessAllElem(pkg);

            // walk through all sub packages in here
            foreach (EA.Package thePkg in pkg.Packages)
            {
                m_BaseCommands.WriteToLog("ProcessAllPkgs: loop:" + thePkg.Name + "\n");

                 // don't enter packages starting with "_"
                // Todo: this needs to be handled by e.g. a class configuration, as some users (not export) may
                // be interested in accessing.
                if (!thePkg.Name.StartsWith("_"))
                {
                    ProcessAllPkgs(thePkg);
                }
            }
            // dec level as we left pkg
            m_level--;
        }

        /* Process all elements in a pkg
         * @param: pkg: the EA package to process the elements from
         */
        public void ProcessAllElem(EA.Package pkg)
        {
            m_BaseCommands.WriteToLog("ProcessAllElem:" + pkg.Name + "\n");

            Console.WriteLine(pkg.Name.ToString());

            // inc level, as we export the elements of that pkg
            m_level++;

            short sIndex1 = 0;

            // export this package information
            // walk through each element in the pkg
            foreach (EA.Element theElem in pkg.Elements)
            {
                m_BaseCommands.WriteToLog("ProcessAllElem: loop:" + theElem.Name + "\n");
                // process the elemnt
               
                
                doWithElem(theElem);

                if(fDeleteElement == true)
                {
                    pkg.Elements.Delete(sIndex1);
                    fDeleteElement = false;
                }
                else 
                {
                    short sIndex2 = 0;
                    // iterate over sub elements (composit components)
                    foreach (EA.Element subElem in theElem.Elements)
                    {
                        // process the sub elemnt 
                        doWithElem(subElem);
                        if (fDeleteElement == true)
                        {
                            theElem.Elements.Delete(sIndex2);
                            fDeleteElement = false;
                        }
                        sIndex2++;
                    }
                }
                sIndex1++;
            }

            foreach (EA.Connector theConnector in pkg.Connectors)
            {
                doWithConnector(theConnector);
            }

            //dec level, because we left pkg
            m_level--;
        }

        public void setLevel_Path(int iLevel, string Name)
        {
            if (!m_Level_Name.ContainsKey(iLevel)) {
                m_Level_Name.Add(iLevel, Name);
            } else {
                int Index = m_Level_Name.IndexOfKey(iLevel);
                m_Level_Name.SetByIndex(Index, Name);
            }
        }

        public string getLevel_Path(int iStartLevel) {
            
            string Path = "";
            for (int iLoop = iStartLevel; iLoop < m_level; iLoop++)
            {
                if (m_Level_Name.ContainsKey(iLoop)) {
                    int Index = m_Level_Name.IndexOfKey(iLoop);
                    if (iLoop > iStartLevel)
                    {
                        Path += "->";
                    }
                   //Path += "(" + iLoop.ToString() + ")";
                    Path += m_Level_Name.GetByIndex(Index);
                }
            }
            return Path;
         }

        public string getProjectName()
        {
            int Index = m_Level_Name.IndexOfKey(2);
            string ProjectName = "";
            ProjectName += m_Level_Name.GetByIndex(Index);
            return ProjectName;
        }

        public int getLevel()
        {
            return m_level;
        }

        public void setDeleteElement(bool fDelete)
        {
            fDeleteElement = fDelete;
        }
        
        
        /* virtual function. 
          */
        public virtual void doWritePkgInfo(EA.Package pkg)
        {
        }

        /* virtual function. Called for each element, found on walk
         * This should be overriden and implement dedicated logic.
         * @param: elem: the current element of model tree
         */
        public virtual void doWithElem( EA.Element elem)
        {
        }


        /* virtual function. Called for each element, found on walk
         * This should be overriden and implement dedicated logic.
         * @param: elem: the current element of model tree
         */
        public virtual void doWithConnector(EA.Connector theConnector)
        {
        }

        /* virtual function. Called for each package, found on walk
         * This should be overriden and implement dedicated logic.
         * @param: pkg: the current package of model tree
         */
        public virtual void doWithPkg(EA.Package pkg)
        {
        }
    }
}