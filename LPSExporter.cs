/*
 * Created by SharpDevelop.
 * User: tob1lr
 * Date: 30.05.2006
 * Time: 08:47
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */

using System;
using System.Drawing;
using System.Collections;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace RB_EA_LPSGen
{
	/// <summary>
	/// Description of LPSExporter.
	/// </summary>
    public class LPSExporter : BOSCH_Plug_In
	{
		private 	EA.Repository					m_Repository				=null;
		private 	bool							m_RepositoryValid			=false;
		private		bool							m_DocumentAll				=false;
		private 	ArrayList						m_ProcessedIDs				=new ArrayList();		
		private		EAControl						m_BaseCommands				=new EAControl();
		private 	string							m_ExportFile				="C:\\LPS_Export_NextGen.txt";
		
		public LPSExporter()
		{
		}
		
		public void SetRepository(EA.Repository	Repository)
		{
			m_Repository		=Repository;
			m_RepositoryValid	=true;
			m_BaseCommands.SetRepository(m_Repository);
			//m_BaseCommands.CollectInterfaces();
		}	
		
		public void Run()
		{	
			if (m_RepositoryValid)
			{
                if (File.Exists(m_ExportFile))
                    File.Delete(m_ExportFile);

                WriteToFile("Object Identifier" + "\t" + "Object Heading" + "\t" + "BP_LPS-Description" + "\t" + "Supplier" + "\t" + "Licence" + "\t" + "Team" + "\t" + "Link-Node" + "\t" + "VOB" + "\t" + "Document Management link" + "\t" + "Shortname" + "\t" + "Stereotype");

				GenerateLPSOutput();
			}
		}
		
		private void GenerateLPSOutput()
		{	
			m_BaseCommands.WriteToLog("GenerateLPSOutput()");
			
			foreach (EA.Package Model in m_Repository.Models)
			{
				ProcessPackages(Model);
			}
		}
		
		private void ProcessPackages(EA.Package Package)
		{
			m_BaseCommands.WriteToLog("ProcessPackages("+Package.Name+")");
			
			foreach (EA.Package SubPackage in Package.Packages)
			{
				foreach (EA.Element ActualElement in SubPackage.Elements)
				{
                    ProcessElement(ActualElement);
				}
					
				ProcessPackages(SubPackage);
			}
		}

		private void ProcessElement(EA.Element ActualElement)
		{	
			m_BaseCommands.WriteToLog("ProcessElement("+ActualElement.Name+")");

            if (((ActualElement.Type == "Component") || (ActualElement.Type == "Interface") || (ActualElement.Type == "Class")) && (DisplayInLPS(ActualElement)) /*&& (GetLPSLevelFromNotes(ActualElement) <= m_LPSLevel)*/ && (!IsDocumented(ActualElement)))
			{
				m_BaseCommands.WriteToLog("+"+ActualElement.Name+":"+(DisplayInLPS(ActualElement)).ToString()+":"+(!IsDocumented(ActualElement)).ToString());
				
				string Notes=ActualElement.Notes;
                m_BaseCommands.WriteToLog("ProcessElement(" + ActualElement.Name + " ### " + Notes + ")");
				
				RemoveAllFormatSymbols(ref Notes);
				
				string DoorsID="";
                GetTag("[DOORSID:", ref DoorsID, ref Notes);
                //GetDoorsID(ref DoorsID, ref Notes);
				RemoveFormatSymbolsFromEnds(ref DoorsID);
                TaggedVal.update(ActualElement, "GMMY16_LPS_ID", DoorsID, true, true);
                

				string Supplier="";
                GetTag("[SUPPLIER:", ref Supplier, ref Notes);
				//GetSupplier(ref Supplier, ref Notes);
				RemoveFormatSymbolsFromEnds(ref Supplier);
                TaggedVal.update(ActualElement, "SUPPLIER", Supplier, true, true);
				
                string OSSLizenz="";
                GetTag("[LICENCE:", ref OSSLizenz, ref Notes);
                RemoveFormatSymbolsFromEnds(ref OSSLizenz);
                TaggedVal.update(ActualElement, "LICENCE", OSSLizenz, true, true);

                string Team = "";
                GetTag("[TEAM:", ref Team, ref Notes);
                RemoveFormatSymbolsFromEnds(ref Team);
                TaggedVal.update(ActualElement, "TEAM", Team, true, true);

                string LinkNode = "";
                GetTag("[LINKNODE:", ref LinkNode, ref Notes);
                RemoveFormatSymbolsFromEnds(ref LinkNode);
                TaggedVal.update(ActualElement, "LINKNODE", LinkNode, true, true);

                string Vob = "";
                GetTag("[VOB:", ref Vob, ref Notes);
                RemoveFormatSymbolsFromEnds(ref Vob);
                TaggedVal.update(ActualElement, "VOB", Vob, true, true);

                string DocMgmnt = "";
                GetTag("[CLEARCASE:", ref DocMgmnt, ref Notes);
                RemoveFormatSymbolsFromEnds(ref DocMgmnt);
                TaggedVal.update(ActualElement, "CLEARCASE", DocMgmnt, true, true);

                string ShortName = "";
                GetTag("[SHORTNAME:", ref ShortName, ref Notes);
                RemoveFormatSymbolsFromEnds(ref ShortName);
                TaggedVal.update(ActualElement, "SHORTNAME", ShortName, true, true);

                string SWName = "";
                GetTag("[SWNAME:", ref SWName, ref Notes);
                RemoveFormatSymbolsFromEnds(ref SWName);
                TaggedVal.update(ActualElement, "SWNAME", SWName, true, true);

                RemoveAllTags(ref Notes);
				RemoveFormatSymbolsFromEnds(ref Notes);

                m_BaseCommands.WriteToLog("-> write to file");

                WriteToFile("\"" + DoorsID + "\"" + "\t" + "\"" + ActualElement.Name + "\"" + "\t" + "\"" + Notes + "\"" + "\t" + "\"" + Supplier + "\"" + "\t" + "\"" + OSSLizenz + "\"" + "\t" + "\"" + Team + "\"" + "\t" + "\"" + LinkNode + "\"" + "\t" + "\"" + Vob + "\"" + "\t" + "\"" + DocMgmnt + "\"" + "\t" + "\"" + ShortName + "\"" + "\t" + "\"" + ActualElement.Stereotype + "\"");
                
                m_BaseCommands.WriteToLog("-> add ID");
                m_ProcessedIDs.Add(ActualElement.ElementID);

                ActualElement.Notes  = Notes;
                ActualElement.Update();
			}
			else
			{
                m_BaseCommands.WriteToLog("ProcessElement Else");
				if ((ActualElement.Type=="Class") && (m_DocumentAll) && (!IsDocumented(ActualElement)))
				{
					m_BaseCommands.WriteToLog("-"+ActualElement.Name+":"+(DisplayInLPS(ActualElement)).ToString()+":"+(!IsDocumented(ActualElement)).ToString());
					WriteToFile("NOT IN LPS!\t"+ActualElement.Name+"\t\t");
					m_ProcessedIDs.Add(ActualElement.ElementID);
				}
			}

            m_BaseCommands.WriteToLog("ProcessElement End");
		}	


		
		private void RemoveFormatSymbolsFromEnds(ref string Text)
		{
			Text=Text.TrimStart('\x0a');
			Text=Text.TrimEnd('\x0a');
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

                Notes = Notes.Remove(StartOfTag , EndOfTag - StartOfTag + 2);
            }

            m_BaseCommands.WriteToLog("Result: " + Result );
        }		

		

		private void GenerateSubcomponentList(ref string Subcomponents, EA.Element ActualElement, ref ArrayList ProcessedSubcomponentIDs)
		{
			foreach (EA.Element Subcomponent in ActualElement.Elements)
			{
				if ((DisplayInLPS(Subcomponent)) /*&& (GetLPSLevelFromNotes(Subcomponent)<=m_LPSLevel)*/ && (!IsDocumented(Subcomponent, ProcessedSubcomponentIDs)))
				{
					Subcomponents=Subcomponents+"\x0a"+"  -"+Subcomponent.Name;
					ProcessedSubcomponentIDs.Add(Subcomponent.ElementID);
				}
				
				GenerateSubcomponentList(ref Subcomponents, Subcomponent, ref ProcessedSubcomponentIDs);
			}
		}
		
		private void GenerateInterfaceList(ref string Interfaces, EA.Element ActualElement)
		{
			int 		ID				= 0;
			EA.Element	Destination		= null;
			ArrayList	ProcessedIDs	= new ArrayList();
			
			foreach (EA.Connector Link in ActualElement.Connectors)
			{
				ID	= Link.ClientID;
				if (ID==ActualElement.ElementID)
					ID	= Link.SupplierID;
				
				if (ID!=0)
				{
					Destination=m_Repository.GetElementByID(ID);
					
					if (Destination.Type=="Class")
					{
						if ((DisplayInLPS(ActualElement)) /*&& (GetLPSLevelFromNotes(ActualElement)<=m_LPSLevel)*/ && (!IsDocumented(ActualElement, ProcessedIDs)))
						{
							Interfaces=Interfaces+"\x0a"+"  -"+Destination.Name;
							ProcessedIDs.Add(Destination.ElementID);
						}
					}
				}
			}
			
			foreach (EA.Element Element in ActualElement.Elements)
			{
				m_BaseCommands.WriteToLog(ActualElement.Name);
				
				if (Element.Type=="Port")
				{
					foreach (EA.Element Interface in Element.Elements)
					{
						m_BaseCommands.WriteToLog(Interface.Type+":"+Interface.Name);
						ProcessInterface(Interface, ref Interfaces, ref ProcessedIDs);
					}
				}
				else
				{
					ProcessInterface(Element, ref Interfaces, ref ProcessedIDs);
				}
			}
		}
		
		private void ProcessInterface(EA.Element Interface, ref string Interfaces, ref ArrayList ProcessedIDs)
		{
			int 		ID				= 0;
			EA.Element	Destination		= null;
			
			if ((Interface.Type=="ProvidedInterface") || (Interface.Type=="RequiredInterface"))
			{		
				foreach (EA.Connector Link in Interface.Connectors)
				{
					ID	= Link.ClientID;
					if (ID==Interface.ElementID)
						ID	= Link.SupplierID;
		
					if (ID!=0)
					{
						do{
							Destination=m_Repository.GetElementByID(ID);
							ID=Destination.ParentID;
						}while ((ID!=0) && (Destination.Type!="Class"));
						
						if (Destination.Type=="Class")
						{
							if ((DisplayInLPS(Destination)) /*&& (GetLPSLevelFromNotes(Destination)<=m_LPSLevel)*/ && (!IsDocumented(Destination, ProcessedIDs)))
							{
								Interfaces=Interfaces+"\x0a"+"  -"+Destination.Name;
								ProcessedIDs.Add(Destination.ElementID);
							}
						}
					}
				}				
			}			
		}
		
		private void RemoveAllTags(ref string Text)
		{
			int		TagStart				=0;
            int TagEnd = 0;

            m_BaseCommands.WriteToLog("RemoveAllTags");

            while ((TagStart = Text.IndexOf("[")) >=0)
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
			Text=Text.Replace("\n", "\x0a");
			Text=Text.Replace("\r", "");
			Text=Text.Replace("\t", " ");
			Text=Text.Replace("\"", "");
		}		
		
		/*private int GetLPSLevelFromNotes(EA.Element Element)
		{	
			int		Count					=0;
			int		Result					=-1;
			int		LevelPosition			=0;
			string	Level					="";
			
			LevelPosition=Element.Notes.IndexOf("[IP:");
			if (LevelPosition>-1)
			{
				Count=LevelPosition+4;
				while ((Count<Element.Notes.Length) && (!Element.Notes[Count].Equals(']')))
				{
					Level=String.Concat(Level, Element.Notes[Count]);
					Count++;
				}
				try
				{
					Result=Int32.Parse(Level);
				}
				catch
				{
					m_BaseCommands.WriteToLog(Level);
					Result=-1;
				}
			}
			
			return Result;
		}	*/
		
		private bool DisplayInLPS(EA.Element Element)
		{
			if (Element.Notes.IndexOf("[DOORSID")>=0)
			{
				return true;
			}
			
			return false;
		}		
		
		private bool IsDocumented(EA.Element Element)
		{
			bool 	Found	=false;
			
			foreach(int ID in m_ProcessedIDs)
				if (Element.ElementID==ID)
					Found=true;
			
			return Found;
		}	
		
		private bool IsDocumented(EA.Element Element, ArrayList	ProcessedIDs)
		{
			bool 	Found	=false;
			
			foreach(int ID in ProcessedIDs)
				if (Element.ElementID==ID)
					Found=true;
			
			return Found;
		}		
		
		private void WriteToFile(string NewEntry)
		{	
			if (!File.Exists(m_ExportFile))
           		using (FileStream fs = File.Create(m_ExportFile)) {}

      		StreamWriter w = File.AppendText(m_ExportFile);
      		w.WriteLine(NewEntry);
      		w.Flush();
        	w.Close();
		}			
	}
}

/*
		private void GenerateLPSOutput()
		{		
			foreach (EA.DiagramObject Object in m_SelectedDiagram.DiagramObjects)
			{
				m_ActualElement=m_Repository.GetElementByID(Object.ElementID);
				ProcessAllParents(m_ActualElement);
			}
		}

		private void ProcessAllParents(EA.Element ActualElement)
		{			
			EA.Element Parent	=null;
			
			m_BaseCommands.WriteToLog(ActualElement.Name+":"+(DisplayInLPS(ActualElement)).ToString()+":"+(GetLPSLevelFromNotes(ActualElement)<=m_LPSLevel).ToString()+":"+(!IsDocumented(ActualElement)).ToString());
			
			if ((DisplayInLPS(ActualElement)) && (GetLPSLevelFromNotes(ActualElement)<=m_LPSLevel) && (!IsDocumented(ActualElement)))
			{
				string Notes=ActualElement.Notes;
				
				string DoorsID="";
				GetDoorsID(ref DoorsID, ref Notes);
				
				string Supplier="";
				GetSupplier(ref Supplier, ref Notes);
				
				RemoveAllFormatSymbols(ref Notes);
				RemoveAllTags(ref Notes);
				
				//string Interfaces="\x0a-INTERFACES:";
				//GenerateInterfaceList(ref Interfaces, ActualElement);
			
				//string Subcomponents="\x0a-SUBCOMPONENTS:";
				//ArrayList ProcessedSubcomponentIDs	=new ArrayList();
				//GenerateSubcomponentList(ref Subcomponents, ActualElement, ref ProcessedSubcomponentIDs);
				
			   	WriteToFile(DoorsID+"\t"+ActualElement.Name+"\t\t\""+Notes+"\x0a"+Interfaces+"\x0a"+Subcomponents+"\"");
			   	m_ProcessedIDs.Add(ActualElement.ElementID);
			}
			else
			{
				if ((ActualElement.Type=="Class") && (m_DocumentAll) && (!IsDocumented(ActualElement)))
				{
					WriteToFile("NOT IN LPS!\t"+ActualElement.Name+"\t\t");
					m_ProcessedIDs.Add(ActualElement.ElementID);
				}
			}
			
			if (ActualElement.ParentID!=0)
			{
				try
				{
					Parent=m_Repository.GetElementByID(ActualElement.ParentID);
				}
				catch
				{
					return;
				}
				ProcessAllParents(Parent);
			}
		}
*/
