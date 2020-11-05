using DWH;
using ESR.BOL.AccountModels;
using ESR.BOL.Tables;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace ESR.DWH
{
    public class InitialData
    {

        public static IEnumerable<ATMBrand> ATMBrandData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<ATMBrand>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.ATMBrand);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<ATMBrand>)serializer.Deserialize(reader);
        }

        public static IEnumerable<ATMType> ATMTypeData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<ATMType>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.ATMType);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<ATMType>)serializer.Deserialize(reader);
        }

        public static IEnumerable<Bank> BankData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Bank>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.Bank);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<Bank>)serializer.Deserialize(reader);
        }

        public static IEnumerable<ATM> ATMData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<ATM>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.ATM);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<ATM>)serializer.Deserialize(reader);
        }

        public static IEnumerable<Branch> BranchData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Branch>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.Branch);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<Branch>)serializer.Deserialize(reader);
        }

        public static IEnumerable<CIT> CITData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<CIT>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.CIT);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<CIT>)serializer.Deserialize(reader);
        }

        public static IEnumerable<CITTeam> CITTeamData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<CITTeam>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.CITTeam);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<CITTeam>)serializer.Deserialize(reader);
        }

        public static IEnumerable<CountyState> CountyStateData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<CountyState>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.CountyState);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<CountyState>)serializer.Deserialize(reader);
        }


        public static IEnumerable<CountyCity> CountyCityData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<CountyCity>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.CountyCity);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<CountyCity>)serializer.Deserialize(reader);
        }

        public static IEnumerable<MediaType> MediaTypeData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<MediaType>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.MediaType);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<MediaType>)serializer.Deserialize(reader);
        }

        public static IEnumerable<ReplenishmentType> ReplenishmentTypeData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<ReplenishmentType>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.ReplenishmentType);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<ReplenishmentType>)serializer.Deserialize(reader);
        }

        public static IEnumerable<TransferCategory> TransferCategoryData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<TransferCategory>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.TransferCategory);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<TransferCategory>)serializer.Deserialize(reader);
        }

        public static IEnumerable<ScreenCategory> ScreenCategoryData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<ScreenCategory>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.ScreenCategory);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<ScreenCategory>)serializer.Deserialize(reader);
        }

        public static IEnumerable<Screen> ScreenData()
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Screen>), new XmlRootAttribute("dataroot"));
            TextReader textReader = new StringReader(InitialDataResource.Screen);
            XmlTextReader reader = new XmlTextReader(textReader);
            return (List<Screen>)serializer.Deserialize(reader);
        }
    }
}
