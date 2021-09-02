using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Serialization;

namespace ESR.DAL.Reports.Models
{
    //[NotMapped]
    [XmlRoot(ElementName = "ESR-SR")]
	public class XMLSettlementReportRoot
	{
		[XmlElement(ElementName = "SR")]
		public List<XMLSettlementReportTable> SR { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "SR")]
	public class XMLSettlementReportTable
	{
		[XmlElement(ElementName = "CASH-VENDOR-NAME")]
		public string CashVendorName { get; set; }
		
		[XmlElement(ElementName = "BANK-ID")]
		public string BankID { get; set; }
		
		[XmlElement(ElementName = "ATM-ID")]
		public string ATMID { get; set; }
		
		[XmlElement(ElementName = "CONTROL-NUMBER")]
		public string ControlNumber { get; set; }
		
		[XmlElement(ElementName = "CONTROL-NUMBER-REVISION")]
		public string ControlNumberRevision { get; set; }
		
		[XmlElement(ElementName = "CASH-VENDOR-BRANCH")]
		public string CashVendorBranch { get; set; }
		
		[XmlElement(ElementName = "VAULT-RECAP-ID")]
		public string VaultRecapID { get; set; }
		
		[XmlElement(ElementName = "VAULT-RECAP-DATE")]
		public string VaultRecapDate { get; set; }
		
		[XmlElement(ElementName = "SETTLEMENT-DATE")]
		public string SettlementDate { get; set; }
		
		[XmlElement(ElementName = "REPLENISHMENT-TYPE")]
		public string ReplenishmentType { get; set; }
		
		[XmlElement(ElementName = "ACTUAL-CARD-COUNT")]
		public string ActualCardCount { get; set; }
		
		[XmlElement(ElementName = "TICKET-ENVELOPE-COUNT")]
		public string TicketEnvelopeCount { get; set; }
		
		[XmlElement(ElementName = "ACTUAL-ENVELOPE-COUNT")]
		public string ActualEnvelopeCount { get; set; }
		
		[XmlElement(ElementName = "COMMENTS")]
		public string Comments { get; set; }
		
		[XmlElement(ElementName = "ADJUSTMENT-OFFSET")]
		public string AdjustmentOffset { get; set; }
		
		[XmlElement(ElementName = "ADJUSTMENT-COMMENT")]
		public string AdjustmentComment { get; set; }
		
		[XmlElement(ElementName = "BALANCES")]
		public Balances Balances { get; set; }
		
		[XmlElement(ElementName = "REPLENISHMENT-MEDIA")]
		public ReplenishmentMedia ReplenishmentMedia { get; set; }
		
		[XmlElement(ElementName = "RESIDUAL-MEDIA")]
		public ResidualMedia ResidualMedia { get; set; }
		
		[XmlElement(ElementName = "ADJUSTMENT-REPLENISHMENT-MEDIA")]
		public string AdjustmentReplenishmentMedia { get; set; }
		
		[XmlElement(ElementName = "ADJUSTMENT-RESIDUAL-MEDIA")]
		public string AdjustmentResidualMedia { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "TICKET-BEGIN-BALANCE")]
	public class TicketBeginBalance
	{
		[XmlAttribute(AttributeName = "CUR")]
		public string CUR { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "TICKET-END-BALANCE")]
	public class TicketEndBalance
	{
		[XmlAttribute(AttributeName = "CUR")]
		public string CUR { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "TICKET-DISPENSE-AMT")]
	public class TicketDispenseAmt
	{
		[XmlAttribute(AttributeName = "CUR")]
		public string CUR { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "TICKET-DEPOSIT-AMOUNT")]
	public class TicketDepositAmount
	{
		[XmlAttribute(AttributeName = "CUR")]
		public string CUR { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "OVER-AMOUNT")]
	public class OverAmount
	{
		[XmlAttribute(AttributeName = "CUR")]
		public string CUR { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	[NotMapped]
	[XmlRoot(ElementName = "SHORT-AMOUNT")]
	public class ShortAmount
	{
		[XmlAttribute(AttributeName = "CUR")]
		public string CUR { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "TICKET-BALANCE")]
	public class TicketBalance
	{
		[XmlElement(ElementName = "TICKET-BEGIN-BALANCE")]
		public TicketBeginBalance TicketBeginBalance { get; set; }
		[XmlElement(ElementName = "TICKET-END-BALANCE")]
		public TicketEndBalance TicketEndBalance { get; set; }
		[XmlElement(ElementName = "TICKET-DISPENSE-AMT")]
		public TicketDispenseAmt TicketDispenseAmt { get; set; }
		[XmlElement(ElementName = "TICKET-DEPOSIT-AMOUNT")]
		public TicketDepositAmount TicketDepositAmount { get; set; }
		[XmlElement(ElementName = "OVER-AMOUNT")]
		public OverAmount OverAmount { get; set; }
		[XmlElement(ElementName = "SHORT-AMOUNT")]
		public ShortAmount ShortAmount { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "BALANCES")]
	public class Balances
	{
		[XmlElement(ElementName = "TICKET-BALANCE")]
		public TicketBalance TicketBalance { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "MEDIA")]
	public class Media
	{
		[XmlAttribute(AttributeName = "TYPE")]
		public string TYPE { get; set; }
		[XmlText]
		public string Text { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "REPLENISHMENT-MEDIA")]
	public class ReplenishmentMedia
	{
		[XmlElement(ElementName = "MEDIA")]
		public List<Media> MEDIA { get; set; }
	}

	//[NotMapped]
	[XmlRoot(ElementName = "RESIDUAL-MEDIA")]
	public class ResidualMedia
	{
		[XmlElement(ElementName = "MEDIA")]
		public List<Media> MEDIA { get; set; }
	}

}
