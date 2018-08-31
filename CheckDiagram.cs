
using System;
using System.Drawing;
using System.Collections;
using System.Windows.Forms;
using System.IO;
using System.Text;
using System.Globalization;

namespace RB_EA_LPSGen
{

    public class DiagramDescription
    {
        public string Path;
        public string Package;

        public string DiagramName;
        public string DiagramCreated;
        public string DiagramAuthor;
        public string DiagramModified;

        public SortedList m_DiagramElementsList = new SortedList();
        public SortedList m_DiagramLinkList = new SortedList();
        public DiagramDescription()
        { }
    }
    
    public class CheckDiagram
    {
        public DiagramDescription CheckNewDiagram(EA.Repository curRepo, EA.Diagram diagram, string name, string Path, SortedList LinkList, SortedList ComponentList)
        {

            DateTime Created = diagram.CreatedDate;
            DateTime Modified = diagram.ModifiedDate;
            CultureInfo ci = new CultureInfo("de-DE");

            DiagramDescription DiagramInfo = new DiagramDescription();
            DiagramInfo.Path = Path;
            DiagramInfo.Package = name;

            DiagramInfo.DiagramName = diagram.Name;
            DiagramInfo.DiagramCreated = Created.ToString("d", ci);
            DiagramInfo.DiagramAuthor = diagram.Author;
            DiagramInfo.DiagramModified = Modified.ToString("d", ci);

            // m_BaseCommands.WriteToReportFile(m_ReportFileName, "Diagram: " + diagram.Name +  ", DiagramID: " + diagram.DiagramID + ", Created: " + Created.ToString("d", ci) + ", Author: " + diagram.Author + ", Modified " + Modified.ToString("d", ci));

            foreach (EA.DiagramLink edge in diagram.DiagramLinks)
            {
                // m_BaseCommands.WriteToReportFile(m_ReportFileName, "  DiagramLink: " + edge.ConnectorID.ToString() + ", " + edge.Path.ToString());

                if (!LinkList.ContainsKey(edge.ConnectorID.ToString()))
                {
                    LinkList.Add(edge.ConnectorID.ToString(), null);
                }
                DiagramInfo.m_DiagramLinkList.Add(edge.ConnectorID.ToString(), null);
            }

            foreach (EA.DiagramObject DiagramElement in diagram.DiagramObjects)
            {
                EA.Element TheElement = (EA.Element)curRepo.GetElementByID(DiagramElement.ElementID);

                if (!ComponentList.ContainsKey(DiagramElement.ElementID.ToString()))
                {
                    ComponentList.Add(DiagramElement.ElementID.ToString(), null);
                }
                DiagramInfo.m_DiagramElementsList.Add(DiagramElement.ElementID.ToString(), null);


                // test
    /*                       
                foreach (EA.Connector theConnector in TheElement.Connectors)
                {
                    if (m_LinkList.ContainsKey(theConnector.ConnectorID.ToString()))
                    {
                        EA.Element Client = (EA.Element)curRepo.GetElementByID(theConnector.ClientID);


                        m_BaseCommands.WriteToReportFile(m_ReportFileName, "   Link from " + Client.Name.ToString() + ": " + Client.ElementID + ", " + DiagramElement.ElementID.ToString());
                        if(Client.ElementID.Equals(DiagramElement.ElementID))
                        {
                            EA.Diagram MyDiagram = (EA.Diagram)curRepo.GetDiagramByID(theConnector.DiagramID);
                            EA.Element Supplier = (EA.Element)curRepo.GetElementByID(theConnector.SupplierID);
                            if (MyDiagram != null)
                            {
                                m_BaseCommands.WriteToReportFile(m_ReportFileName, "   Link from " + Client.Name.ToString() + " to " + Supplier.Name.ToString() + " (Diagram: " + Diag.Name + ")");
                            }
                            else
                            {
                                m_BaseCommands.WriteToReportFile(m_ReportFileName, "   Link from " + Client.Name.ToString() + " to " + Supplier.Name.ToString());
                            }
                        }
                    }
                }
           */
           }
           return DiagramInfo;
        }
    }

}