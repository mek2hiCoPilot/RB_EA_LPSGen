/*
 * 
 * Created by Oliver Alt and Boris Tolg
 * 
 */

using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Text;

//namespace BOSCH_Tools
//{
/// <summary> A control is a utility class for Enterprise Architect plug-in. It stores the 
/// repository the plugin currently works on. It provides functionality for all plugin-in.
/// especially operations on the stored repository. </summary>
public class EAControl
{
	/// <summary> Repository on which the object operates. Has to be set at start </summary>
	private EA.Repository m_Repository;
	private	ArrayList     m_Interfaces = new ArrayList();
	/// <summary> Path for the logfile </summary>
    private string m_LogFile;
    public string m_matrixfile;
   
	public EAControl()
	{
        m_LogFile = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory) + "\\BOSCH_Log" + ".txt";
	}

    public void sendingstring(string ww)
    {
        m_matrixfile = ww;
        using (FileStream fs = File.Create(m_matrixfile)) { }

        StreamWriter w = File.AppendText(m_matrixfile);
        w.WriteLine("Interface classifier" + "\t" + "Type" + "\t" + "Package");
        w.WriteLine("");
        w.Flush();
        w.Close();
        
    }
	public EAControl(EA.Repository Repository)
	{
 		m_Repository = Repository;
	}
	
	public void SetRepository(EA.Repository Repository)
	{
		m_Repository = Repository;
	}
	
	public void SetElementColor(EA.Element element, int color)
	{
		element.SetAppearance(1, 0, color);
		element.Update();
	}
	
	public void SetElementBorderColor(EA.Element element, int color)
	{
		element.SetAppearance(1, 2, color);
		element.Update();
	}
	
	public void AddMOSTParameter(EA.Package parent, string parameterName)
	{
		//Console.WriteLine(parent.Elements.Count);
		
		for(int i=0; i < parent.Elements.Count; i++)
		{
			EA.Element parameter = (EA.Element) parent.Elements.GetAt((short)i);
			
			//Console.WriteLine(parameter.Name);
			
			if(parameter.Name.Equals(parameterName))
			{
				return;
			}
			
		}
		
		AddModelElement(parent, parameterName, "Object");
	}
	
	public EA.Element AddEmbeddedElement(EA.Element parent, string name, string type)
	{
		
		if(name.Equals(""))
		{
			name = "empty";
		}
		//Console.WriteLine("Füge Embedded element ein: "+name+" "+type);
		EA.Element newEl = (EA.Element) parent.Elements.AddNew(name, type);
		if(!newEl.Update())
		{
			Console.WriteLine(newEl.GetLastError());
		}
		parent.Elements.Refresh();
		//parent.Update();
		
		//Console.WriteLine(newEl.Name);
		//Console.WriteLine(parent.Elements.Count);
		
		
		return newEl;
	}
	
	public void OpenReposiory(string filename)
	{
		m_Repository = new EA.RepositoryClass();
		m_Repository.OpenFile(filename);
	}
	
	public EA.Package CreateModel(string name)
	{
		EA.Package model;
		model = (EA.Package)m_Repository.Models.AddNew(name, "");
		
		if(!model.Update())
		{
			Console.WriteLine(model.GetLastError());
		}
		
		m_Repository.Models.Refresh();
		
		return model;
	}
	
	public EA.Package CreatePackage(EA.Package parent, string name)
	{
		EA.Package package = (EA.Package) parent.Packages.AddNew(name, "Nothing");
		
		if(!package.Update())
		{
			Console.WriteLine(package.GetLastError());
		}
		
		if(!parent.Update())
		{
			Console.WriteLine(parent.GetLastError());
		}

		parent.Packages.Refresh();

		return package;
	}
	
	public EA.Element AddModelElement(EA.Package parent, string name, string type)
	{
		EA.Element el = (EA.Element) parent.Elements.AddNew(name, type);
		
		el.Update();
		parent.Elements.Refresh();
		parent.Update();
		return el;
	}
	
	public EA.Method AddMethod(EA.Element parent, string name)
	{
		EA.Method m = (EA.Method) parent.Methods.AddNew(name, "int"); // 2nd parameter == return type
		m.Update();
		parent.Refresh();
        parent.Update();
		return m;
	}
	
	public EA.Attribute AddAttribute(EA.Element parent, string name, string type)
	{
		EA.Attribute attr = (EA.Attribute) parent.Attributes.AddNew(name, type);
		attr.Update();
		parent.Attributes.Refresh();
		
		return attr;
	}
	
	public void AddTaggedValue(EA.Element el, string tagname, string value)
	{
		EA.TaggedValue tv = (EA.TaggedValue) el.TaggedValues.AddNew(tagname, value);
		tv.Update();
		el.TaggedValues.Refresh();
		el.Update();
		
		/*
			Console.WriteLine("ElementID: " + tv.ElementID);
			Console.WriteLine("PropertyGUID: " + tv.PropertyGUID);
			Console.WriteLine("PropertyID: " + tv.PropertyID);
			Console.WriteLine("Value: " + tv.Value);
		 */
	}
	
	public void SetStereotype(EA.Element el, string name)
	{
		el.Stereotype = name;
		el.Update();
	}

	// Functions written by Boris Tolg
	
	public EA.DiagramObject AddDiagramEmbeddedElement(EA.Diagram Diagram, EA.Element Element, ref bool NEW)
	{
		bool				Exist	=false;
		EA.DiagramObject 	ob		=null;
		
		foreach (EA.DiagramObject Test in Diagram.DiagramObjects)
		{
			if (Test.ElementID==Element.ElementID)
			{
				ob=Test;
				Exist=true;
			}
		}

		if (!Exist)
		{
			NEW=true;
			ob=(EA.DiagramObject)Diagram.DiagramObjects.AddNew(Element.Name, Element.Type);
			ob.ElementID=Element.ElementID;
			if (!ob.Update())
				WriteToLog("Update of diagram object beloging to " + m_Repository.GetElementByID(ob.ElementID).Name +  " failed");
			Diagram.DiagramObjects.Refresh();
			m_Repository.ReloadDiagram(Diagram.DiagramID);
		}
		
		return ob;
	}
	
	
	public EA.Package GetPackageByName(string Name)
	{
		EA.Package Result =null;
		
		foreach (EA.Package p in m_Repository.Models)
			if (p.Name==Name)
			Result=p;
		else
			GetPackageByNameDoPackage(p, Name, ref Result);
		
		return Result;
	}
	
	private void GetPackageByNameDoPackage(EA.Package Package, string Name, ref EA.Package Result)
	{
		foreach(EA.Package SubPackage in Package.Packages)
			if (SubPackage.Name==Name)
			Result=SubPackage;
		else
			GetPackageByNameDoPackage(SubPackage, Name, ref Result);
	}
	
	// Retrieves a direct subpackage by name (non-recurse)
	public EA.Package GetSubpackageByName(EA.Package parent, string Name)
	{
		foreach(EA.Package subPackage in parent.Packages)
		{
			if (subPackage.Name==Name)
			return subPackage;
		}
		return null;
	}
	
	public EA.Package AddView(string name)
	{
		EA.Package	Result	=null;
		
		Result	=(EA.Package)m_Repository.Models.AddNew(name, "Class View");
		m_Repository.Models.Refresh();
		m_Repository.RefreshModelView(Result.PackageID);
		
		return Result;
	}
	
	public EA.DiagramLink AddDiagramConnector(EA.Diagram Diagram, EA.Connector Connector)
	{
		EA.DiagramLink 		lk		=null;
		bool				Exist	=false;
		
		foreach (EA.DiagramLink Test in Diagram.DiagramLinks)
		{
			if (Test.ConnectorID==Connector.ConnectorID)
			{
				lk=Test;
				Exist=true;
			}
		}

		if (!Exist)
		{
			lk				=(EA.DiagramLink)Diagram.DiagramLinks.AddNew(Connector.Name, Connector.Type);
			lk.ConnectorID	=Connector.ConnectorID;
			lk.Style		=GetStereotypeStyle(Connector.Stereotype);
			
			if (!lk.Update())
			{
				MessageBox.Show(lk.GetLastError());
			}
			m_Repository.ReloadDiagram(Diagram.DiagramID);
		}
		return lk;
	}
	
	public EA.Connector AddConnector(EA.Element a, EA.Element b, string type, string stereotype)
	{
		bool			Exist		=false;
		EA.Connector	Result		=null;
		
		foreach (EA.Connector Connector in a.Connectors)
		{
			if ((Connector.SupplierID==b.ElementID) || (Connector.ClientID==b.ElementID))
			{
				Result=Connector;
				Exist=true;
			}
		}
		
		if (!Exist)
		{
			Result				=(EA.Connector)a.Connectors.AddNew("", type);
			Result.SupplierID	=a.ElementID;
			Result.ClientID		=b.ElementID;
			Result.Direction	="Unspecified";
			Result.RouteStyle	=2;
			Result.Stereotype	=stereotype;
			Result.Update();
			a.Connectors.Refresh();
		}
		
		return Result;
	}
	
	public void	CreateModelView(ref System.Windows.Forms.TreeView TreeView)
	{
		TreeView.Nodes.Clear();

		foreach (EA.IDualPackage p in m_Repository.Models)
			DoPackage(p,null,false, ref TreeView);

	}
	
	private TreeNode DoPackage(EA.IDualPackage Package, TreeNode ParentNode, bool IsParent, ref System.Windows.Forms.TreeView TreeView)
	{
		TreeNode 			PackageNode;
		TreeNode 			SubPackageNode;
		
		if (IsParent)
			PackageNode = ParentNode.Nodes.Add(Package.Name);
		else
			PackageNode = TreeView.Nodes.Add(Package.Name);
		
		foreach(EA.IDualPackage SubPackage in Package.Packages)
		{
			SubPackageNode=DoPackage(SubPackage,PackageNode, true, ref TreeView);
			foreach(EA.IDualElement Element in SubPackage.Elements)
			{
				if (Element.ParentID==0) DoElement(Element, SubPackageNode, ref TreeView);
			}
		}
		
		return PackageNode;
	}

	private void DoElement(EA.IDualElement Element, TreeNode ParentNode, ref System.Windows.Forms.TreeView TreeView)
	{
		TreeNode Parent = ParentNode.Nodes.Add(Element.Type+": "+Element.Name);
		
		foreach(EA.IDualElement Kid in Element.Elements)
			DoElement(Kid, Parent, ref TreeView);
	}
	
	public void CreateElementView(ref System.Windows.Forms.TreeView TreeView)
	{
		object				Item;
		TreeNode			ParentNode;
		EA.Element			m_SelectedElement;
		EA.ObjectType 		SelectedType;
		
		SelectedType		=m_Repository.GetContextItem(out Item);
		
		TreeView.Nodes.Clear();

		m_SelectedElement=(EA.Element)Item;
		
		ParentNode=TreeView.Nodes.Add(m_SelectedElement.Name);
		
		foreach (EA.Element Kid in m_SelectedElement.Elements)
			DoElement(Kid, ParentNode, ref TreeView);
	}
	
	public int GetLayerVisibilityFromNotes(EA.IDualElement Element)
	{
		int		Count					=0;
		int		Result					=-1;
		int		LayerVisibilityPosition	=0;
		string	LayerVisibility			="";
		
		LayerVisibilityPosition=Element.Notes.IndexOf("[LV:");
		if (LayerVisibilityPosition>-1)
		{
			Count=LayerVisibilityPosition+4;
			while ((Count<Element.Notes.Length) && (!Element.Notes[Count].Equals(']')))
			{
				LayerVisibility=String.Concat(LayerVisibility, Element.Notes[Count]);
				Count++;
			}
			Result=Int32.Parse(LayerVisibility);
		}
		
		return Result;
	}
	
	public string GetStereotypeFromAlias(EA.IDualElement Element)
	{
		int		Count				=0;
		int		StereotypePosition	=0;
		string	Result				="";
		
		StereotypePosition=Element.Alias.IndexOf("[ST:");
		if (StereotypePosition>-1)
		{
			Count=StereotypePosition+4;
			while ((Count<Element.Alias.Length) && (!Element.Alias[Count].Equals(']')))
			{
				Result=String.Concat(Result, Element.Alias[Count]);
				Count++;
			}
		}
		
		return Result;
	}



	
	public void	CollectInterfaces()
	{
		m_Interfaces.Clear();
		
		foreach (EA.Package SubPackage in m_Repository.Models)
			CollectInterfaces_Rec(SubPackage);
	}
	
	private void CollectInterfaces_Rec(EA.Package Package)
    {
		foreach(EA.Package SubPackage in Package.Packages)
		{   
			CollectInterfaces_Rec(SubPackage);
          
            foreach (EA.Element Element in SubPackage.Elements)
            {
               // WriteToLog(Element.Type + "\t" + Element.Name);
                if (((Element.Type == "Interface"))||(Element.Type == "ProvidedInterface")||(Element.Type == "RequiredInterface"))
                {
                   WriteToLog(Element.Type + "\t" + Element.Name+ "\t" +Package.Name);
                    if (Element.Type == "ProvidedInterface")
                    {

                        m_Interfaces.Add(Element);

                        if (!File.Exists(m_matrixfile))
                            using (FileStream fs = File.Create(m_matrixfile)) { }

                        StreamWriter w = File.AppendText(m_matrixfile);
                        w.WriteLine(Element.Name  + "\t"+"ProvidedInterface");
                        w.Flush();
                        w.Close();
                    }



                    if (Element.Type == "RequiredInterface")
                    {

                        m_Interfaces.Add(Element);

                        if (!File.Exists(m_matrixfile))
                            using (FileStream fs = File.Create(m_matrixfile)) { }

                        StreamWriter w = File.AppendText(m_matrixfile);
                        w.WriteLine(Element.Name + "\t"+ "RequiredInterface"+"\t" +Package.Name);
                        w.Flush();
                        w.Close();
                    }
                }
            }
        }
    }

	public EA.Element GetInterfaceByName(string Name)
	{
		int 		Count	=0;
		bool		Found	=false;
		EA.Element	Result	=null;
		
		while ((Count<m_Interfaces.Count) && (!Found))
		{
			if (((EA.Element)m_Interfaces[Count]).Name==Name)
			{
				Result=(EA.Element)m_Interfaces[Count];
				Found=true;
			}
			Count++;
		}
		
		return Result;
	}
	
	public string GetStereotypeStyle(string Name)
	{
		EA.Stereotype	d	=null;
		short 			c	=0;
		bool			f	=false;
		string			r	="";
		
		while ((c<m_Repository.Stereotypes.Count) && (!f))
		{
			d	=(EA.Stereotype)m_Repository.Stereotypes.GetAt(c);
			if (d.Name==Name)
			{
				r="";
				//MessageBox.Show("Name:\t\t"+d.Name+"\nApplies To:\t"+d.AppliesTo+"\nNotes:\t\t"+d.Notes+"\nStyle:\t\t"+d.Style+"\nVisual Type:\t"+d.VisualType+"\nObject Type:\t"+d.ObjectType.ToString());
				f=true;
			}
			c++;
		}

		return r;
	}
	
	// This method removes a given element from a given package
	public void RemoveElementFromPackage(long elementId, int packageId, bool immediateDelete)
	{
		EA.Package package = m_Repository.GetPackageByID(packageId);
		for(short it=0; it < package.Elements.Count; it++)
		{
			EA.Element element = (EA.Element) package.Elements.GetAt(it);
			if (element.ElementID == elementId)
			{
                WriteToLog("REMOVED: " + element.Name + ", Type: " + element.Type + "\n");
				package.Elements.Delete(it);
				break;
			}
		}
		if (immediateDelete)
		{
			package.Packages.Refresh();
			package.Update();
		}
	}
	
	public void RemoveElementFromPackage(long elementId, int packageId)
	{
		RemoveElementFromPackage(elementId, packageId, true);
	}
	
	// Removes a connection from an EA Collection. Returns true if object was 
	// found resp. successfully deleted
	public bool RemoveConnectorFromCollection(EA.Collection collection, EA.Connector connection)
	{
		for(short it = 0; it < collection.Count; it++)
		{
			if (connection.ConnectorID == ((EA.Connector) collection.GetAt(it)).ConnectorID)
			{
				collection.DeleteAt(it, true);
				collection.Refresh();
				return true;
			}				
		}
		return false;
	}
	
	public void ReplaceInterfaceConnectorType(string OldType, string NewType)
	{
		foreach (EA.IDualPackage p in m_Repository.Models)
			ReplaceInterfaceConnectorTypeDoPackage(p, OldType, NewType);

	}
	
	private void ReplaceInterfaceConnectorTypeDoPackage(EA.IDualPackage Package, string OldType, string NewType)
	{
		foreach(EA.Diagram Diagram in Package.Diagrams)
			m_Repository.CloseDiagram(Diagram.DiagramID);
		
		foreach(EA.IDualPackage SubPackage in Package.Packages)
		{
			ReplaceInterfaceConnectorTypeDoPackage(SubPackage, OldType, NewType);
			foreach(EA.IDualElement Element in SubPackage.Elements)
				if (Element.ParentID==0) ReplaceInterfaceConnectorTypeDoElement(Element,OldType, NewType);
		}
	}

	private void ReplaceInterfaceConnectorTypeDoElement(EA.IDualElement Element, string OldType, string NewType)
	{
		EA.Element	Supplier	=null;
		EA.Element	Client		=null;
		bool		Error		=false;
		
		foreach (EA.Connector Link in Element.Connectors)
		{
			Error=false;
			
			if (Link.Type==OldType)
			{
				try
				{
					Supplier	=m_Repository.GetElementByID(Link.SupplierID);
				}
				catch
				{
					Error=true;
				}
				try
				{
					Client		=m_Repository.GetElementByID(Link.ClientID);
				}
				catch
				{
					Error=true;
				}
				if (!Error)
				{
					if (((Supplier.Type=="ProvidedInterface") || (Supplier.Type=="RequiredInterface"))
					    && ((Client.Type=="ProvidedInterface") || (Client.Type=="RequiredInterface")))
					{
						Link.Type=NewType;
						Link.Update();
					}
				}
			}
		}
		
		foreach(EA.IDualElement Kid in Element.Elements)
			ReplaceInterfaceConnectorTypeDoElement(Kid, OldType, NewType);
	}
	
	/// <summary> Writes a string to the logfile. The logfile is defined in the constant
	/// <c>m_LogFile</c>. The logfile is created if it does not exist yet, otherwise 
	/// the data is appended to the existing file.  </summary>
	/// <param name="NewEntry"> String to written to the logfile </param>
	public void WriteToLog(string NewEntry)
	{
		DateTime	Date=DateTime.Now;
		
		if (!File.Exists(m_LogFile))
			using (FileStream fs = File.Create(m_LogFile)) {}

		StreamWriter w = File.AppendText(m_LogFile);
		w.WriteLine(Date.Year.ToString("0000")
		            +"."+Date.Month.ToString("00")
		            +"."+Date.Day.ToString("00")
		            +" "+Date.Hour.ToString("00")
		            +":"+Date.Minute.ToString("00")
		            +":"+Date.Second.ToString("00")
		            +":"+Date.Millisecond.ToString("000")
		            +" =>\t"
		            +NewEntry);
		w.Flush();
		w.Close();
	}

    public void CreateReportFile(string file)
    {
        if (file != null)
        {
            using (FileStream fs = File.Create(file)) { }
        }
    }
    public void WriteToReportFile(string file, string NewEntry)
    {
        if ((file != null) && (NewEntry != null))
        {
            if (!File.Exists(file))
                using (FileStream fs = File.Create(file)) { }

            StreamWriter w = File.AppendText(file);

            w.WriteLine(NewEntry);
            w.Flush();
            w.Close();
        }
    }

	/// <summary> Updates an EA element and writes an entry to the logfile if the update failed. 
	/// A prefix can be provided to indicate location of the update operation. </summary> 
	/// <param name="element"> Element to update </param>
	/// <param name="prefix"> Prefix that is written to the logfile before the error text </param>
	public bool LoggedUpdate(EA.Element element, string prefix)
	{
		bool result = element.Update();
		if (! result)
			WriteToLog(prefix + "Update of element " + element.Name + " failed");
		return result;
	}	

	/// <summary> Updates an EA connector and writes an entry to the logfile if the update failed.
	/// A prefix can be provided to indicate location of the update operation. </summary>
	/// <param name="connector"> Connector to update </param>
	/// <param name="prefix"> Prefix that is written to the logfile before the error text </param>
	public bool LoggedUpdate(EA.Connector connector, string prefix)
	{
		bool result = connector.Update();
		if (! result)
			WriteToLog(prefix + "Update of connector " + connector.Name + " failed");
		return result;
	}
	
	/// <summary> Updates an EA connector end and writes an entry to the logfile if the update failed.
	/// A prefix can be provided to indicate location of the update operation. </summary>
	/// <param name="conEnd"> Connector end to update </param>
	/// <param name="prefix"> Prefix that is written to the logfile before the error text </param>
	public bool LoggedUpdate(EA.ConnectorEnd conEnd, string prefix)
	{
		bool result = conEnd.Update();
		if (! result)
			WriteToLog(prefix + "Update of connector end " + conEnd.Qualifier + " failed");
		return result;
	}

	/// <summary>Updates an EA diagram and writes an entry to the logfile if the update failed.
	/// A prefix can be provided to indicate location of the update operation. </summary> 
	/// <param name="diagram"> Diagram to update </param>
	/// <param name="prefix"> Prefix that is written to the logfile before the error text </param>
	public bool LoggedUpdate(EA.Diagram diagram, string prefix)
	{
		bool result = diagram.Update();
		if (! result)
			WriteToLog(prefix + "Update of diagram " + diagram.Name + " failed");
		return result;
	}

	/// <summary> Updates an EA tagged value and writes an entry to the logfile if the update 
	/// failed.	A prefix can be provided to indicate location of the update operation. </summary>
	/// <param name="tv"> Tagged value to update </param>
	/// <param name="prefix"> Prefix that is written to the logfile before the error text </param>
	public bool LoggedUpdate(EA.TaggedValue tv, string prefix)
	{
		bool result = tv.Update();
		if (! result)
			WriteToLog(prefix + "Update of tagged value " + tv.Name + " = " + tv.Value + " failed");
		return result;
	}
	
	/// <summary> Adds recursively all subdirectories of a given path to the given string list </summary>
	/// <param name="pathList"> List of paths the new found directories should be added </param>
	/// <param name="directory">Directory that should be checked for subdirectories</param>
	public static void GetSubDirectories(List<string> pathList, string directory) 
	{
		string[] subdirectories = Directory.GetDirectories(directory);
		for(int loop=0; loop < subdirectories.Length; loop++) 
		{
			pathList.Add(subdirectories[loop]);
			string[] subsubdirectories = Directory.GetDirectories(subdirectories[loop]);
			for(int innerloop=0; innerloop < subsubdirectories.Length; innerloop++) 
				GetSubDirectories(pathList, subsubdirectories[innerloop]);		
		}
	}
	
	/// <summary> Removes all elements from a collection and refreshes it </summary>
	/// <param name="collection">EA collection that should be emptied </param>
	public static void EmptyCollection(EA.Collection collection) 
	{
		while(collection.Count > 0)
		{
			collection.Delete(0);
			collection.Refresh();
		}		
	}
}
//}
