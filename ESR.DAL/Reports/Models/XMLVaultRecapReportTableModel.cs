using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace ESR.DAL.Reports.Models
{
	[NotMapped]
	[XmlRoot(ElementName = "ESR-VR")]
	public class XMLVaultRecapReportRoot
	{
		[XmlElement(ElementName = "VR")]
		public List<XMLVaultRecapReportTable> VR { get; set; }
	}
	
	[NotMapped]
	[XmlRoot(ElementName = "VR")]
	public class XMLVaultRecapReportTable
	{
		[XmlElement(ElementName = "CASH-VENDOR-NAME")]
		public string CashVendorName { get; set; }
		[XmlElement(ElementName = "BANK-ID")]
		public string BankID { get; set; }
		[XmlElement(ElementName = "CASH-VENDOR-BRANCH")]
		public string CashVendorBranch { get; set; }
		[XmlElement(ElementName = "VAULT-RECAP-ID")]
		public string VaultRecapID { get; set; }
		[XmlElement(ElementName = "VAULT-RECAP-DATE")]
		public string VaultRecapDate { get; set; }
		[XmlElement(ElementName = "ADJ-NOTIFICATION")]
		public string AdjNotification { get; set; }
		[XmlElement(ElementName = "MEDIA-TYPE")]
		public string MediaType { get; set; }
		[XmlElement(ElementName = "BEGINNING-CASH")]
		public string BeginningCash { get; set; }
		[XmlElement(ElementName = "ADJUSTMENT-PLUS")]
		public string AdjustmentPlus { get; set; }
		[XmlElement(ElementName = "ADJUSTMENT-MINUS")]
		public string AdjustmentMinus { get; set; }
		[XmlElement(ElementName = "OUT-TO-ATM")]
		public string OutToATM { get; set; }
		[XmlElement(ElementName = "IN-FROM-ATM")]
		public string InFromATM { get; set; }
		[XmlElement(ElementName = "ENDING-CASH")]
		public string EndingCash { get; set; }
		[XmlElement(ElementName = "EMERGENCY-CASH")]
		public string EmergencyCash { get; set; }
		[XmlElement(ElementName = "COMMENTS")]
		public string Comments { get; set; }
		[XmlElement(ElementName = "CASH-DEPOSIT")]
		public string CashDeposit { get; set; }
		[XmlElement(ElementName = "INBOUND-TRANSFERS")]
		public InboundTransfers InboundTransfers { get; set; }
		[XmlElement(ElementName = "OUTBOUND-TRANSFERS")]
		public OutboundTransfers OutboundTransfers { get; set; }
	}

	[NotMapped]
	[XmlRoot(ElementName = "TRANSFER")]
	public class Transfer
	{		
		[XmlAttribute(AttributeName = "CATEGORY")]
		public string Category { get; set; }

		[XmlAttribute(AttributeName = "LOCATION")]
		public string Location { get; set; }
		
		[XmlText]
		public string Text { get; set; }
	}

	[NotMapped]
	[XmlRoot(ElementName = "INBOUND-TRANSFERS")]
	public class InboundTransfers
	{
		[XmlElement(ElementName = "TRANSFER")]
		public Transfer Transfer { get; set; }
	}

	[NotMapped]
	[XmlRoot(ElementName = "OUTBOUND-TRANSFERS")]
	public class OutboundTransfers
	{
		[XmlElement(ElementName = "TRANSFER")]
		public Transfer Transfer { get; set; }
	}

}
