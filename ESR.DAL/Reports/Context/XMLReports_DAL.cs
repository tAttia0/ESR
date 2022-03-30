using ESR.DAL.Functions;
using ESR.DAL.Reports.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace ESR.DAL.Reports.Context
{

    public class XMLReports_DAL: ZipFileBase
    {
        ReplenishmentReports ReplenishmentReportsObj = new ReplenishmentReports();
        VaultRecapReports VaultRecapReportsObj = new VaultRecapReports();

        public FileStreamModel GetSettlementXMLReport(FilteredFields filteredFields)
        {
            ReportFunctions.CheckfilteredFieldsForReplenishment(filteredFields);

            XMLSettlementReportRoot ReportData = ReplenishmentReportsObj.GetSettlementXMLReport(filteredFields);
            string xmlElementString = XMLResource.SR_ELEMENT;
            Stream reportStream = CreateXMLStream(typeof(XMLSettlementReportRoot), ReportData, xmlElementString);
            //return CreateZipFile(new List<fileStream>() { reportStream });

            return new FileStreamModel() { stream = reportStream, fileName = ReportFileName.SettlementReport + ".xml" };            
        }
        
        public FileStreamModel GetSettlementAndVaultRecapXMLReport(FilteredFields filteredFields)
        {
            List<FileStreamModel> fileStreams = new List<FileStreamModel>();
            FileStreamModel stream = GetSettlementXMLReport(filteredFields);
            fileStreams.Add(stream);

            stream = GetVaultRecapXMLReport(filteredFields);
            fileStreams.Add(stream);

            return CreateZipFile(fileStreams, ReportFileName.SR_VR);

        }
        
        public FileStreamModel GetVaultRecapXMLReport(FilteredFields filteredFields)
        {
            try
            {
                ReportFunctions.CheckfilteredFieldsForVaultRecap(filteredFields);                
                XMLVaultRecapReportRoot ReportData = VaultRecapReportsObj.GetVaultRecapXMLReport(filteredFields);
                string xmlElementString = XMLResource.VR_ELEMENT;
                Stream reportStream = CreateXMLStream(typeof(XMLVaultRecapReportRoot), ReportData, xmlElementString);
                return new FileStreamModel() { stream = reportStream, fileName = ReportFileName.VaultRecapReport + ".xml" };
            }
            catch (Exception e)
            {

                throw e;
            }
        }

        private Stream CreateXMLStream(Type ReportType, object reportData, string XMLElementString)
        {
            XmlSerializer serializer = new XmlSerializer(ReportType);

            Stream reportStream = new MemoryStream();
            XmlWriterSettings settings = new XmlWriterSettings()
            {
                Indent = true,
                IndentChars = "",
                OmitXmlDeclaration = false,
                NewLineOnAttributes = false,
                DoNotEscapeUriAttributes = false,
                WriteEndDocumentOnClose = true,
                ConformanceLevel = ConformanceLevel.Document,
                Encoding = System.Text.Encoding.GetEncoding(1252)
                
            };

            XmlWriter writer = XmlWriter.Create(reportStream, settings);

            writer.WriteDocType("ESR-SR", null, null, XMLElementString);

            XmlSerializerNamespaces ns = new XmlSerializerNamespaces();
            ns.Add("", "");

            serializer.Serialize(writer, reportData, ns);

            reportStream.Position = 0;
            writer.Flush();
            return reportStream;
        }
    
    }
}
