using ESR.DAL.Reports.Context;
using ESR.DAL.Reports.Models;
using System.IO;

namespace ESR.BAL
{
    public class XMLReports_BAL
    {
        private XMLReports_DAL obj_DAL;

        public XMLReports_BAL()
        {
            obj_DAL = new XMLReports_DAL();
        }

        public Stream GetVaultRecapXMLReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetVaultRecapXMLReport(filteredFields);
        }

        public Stream GetSettlementXMLReport(FilteredFields filteredFields)
        {
            return obj_DAL.GetSettlementXMLReport(filteredFields);
        }


    }
}
