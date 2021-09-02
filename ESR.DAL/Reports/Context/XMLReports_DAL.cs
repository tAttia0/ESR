using ESR.DAL.Reports.Models;
using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace ESR.DAL.Reports.Context
{
    public class XMLReports_DAL
    {
        ReplenishmentReports ReplenishmentReportsObj = new ReplenishmentReports();
        VaultRecapReports VaultRecapReportsObj = new VaultRecapReports();

        public Stream GetSettlementXMLReport(FilteredFields filteredFields)
        {
            filteredFields.BankID = "27854";

            XMLSettlementReportRoot ReportData = ReplenishmentReportsObj.GetSettlementXMLReport(filteredFields);
            string xmlElementString = XMLResource.SR_ELEMENT;
            Stream reportStream = CreateXMLStream(typeof(XMLSettlementReportRoot), ReportData, xmlElementString);
            return reportStream;
        }

        private Stream CreateXMLStream(Type ReportType, object reportData, string XMLElementString)
        {
            XmlSerializer serializer = new XmlSerializer(ReportType);

            Stream reportStream = new MemoryStream();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Indent = true;
            settings.IndentChars = "";
            settings.OmitXmlDeclaration = false;
            settings.NewLineOnAttributes = false;
            settings.DoNotEscapeUriAttributes = false;
            settings.WriteEndDocumentOnClose = true;
            settings.ConformanceLevel = ConformanceLevel.Document;

            XmlWriter writer = XmlWriter.Create(reportStream, settings);

            writer.WriteDocType("ESR-SR", null, null, XMLElementString);            

            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");

            serializer.Serialize(writer, reportData, ns);

            reportStream.Position = 0;
            writer.Flush();
            return reportStream;
        }

        public Stream GetVaultRecapXMLReport(FilteredFields filteredFields)
        {
            try
            {
                filteredFields.BankID = "27854";
                XMLVaultRecapReportRoot ReportData = VaultRecapReportsObj.GetVaultRecapXMLReport(filteredFields);
                string xmlElementString = XMLResource.VR_ELEMENT;
                Stream reportStream = CreateXMLStream(typeof(XMLVaultRecapReportRoot), ReportData, xmlElementString);
                return reportStream;
            }
            catch (Exception e)
            {

                throw e;
            }
        }
    }
}
