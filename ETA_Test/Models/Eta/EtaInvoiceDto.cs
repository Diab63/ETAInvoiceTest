using System;
using System.Collections.Generic;

namespace ETA_Test.Models.Eta
{
    public class EtaInvoiceSubmission
    {
        public List<EtaInvoiceDocument> documents { get; set; }
    }

    public class EtaInvoiceDocument
    {
        public string documentType { get; set; }
        public string documentTypeVersion { get; set; }
        public string dateTimeIssued { get; set; }
        public string taxpayerActivityCode { get; set; }
        public string internalID { get; set; }

        public Party issuer { get; set; }
        public Party receiver { get; set; }
        public List<InvoiceLine> invoiceLines { get; set; }

        public decimal totalSalesAmount { get; set; }
        public decimal totalDiscountAmount { get; set; }
        public decimal netAmount { get; set; }
        public decimal extraDiscountAmount { get; set; }
        public decimal totalItemsDiscountAmount { get; set; }
        public decimal totalAmount { get; set; }

        public List<TaxTotal> taxTotals { get; set; }
        public List<Signature> signatures { get; set; }
    }

    public class Party
    {
        public string type { get; set; }
        public string id { get; set; }
        public string name { get; set; }
        public Address address { get; set; }
    }

    public class Address
    {
        public string branchId { get; set; }
        public string country { get; set; }
        public string governate { get; set; }
        public string regionCity { get; set; }
        public string street { get; set; }
        public string buildingNumber { get; set; }
        public string postalCode { get; set; }
        public string floor { get; set; }
        public string room { get; set; }
        public string landmark { get; set; }
        public string additionalInformation { get; set; }
    }

    public class InvoiceLine
    {
        public string description { get; set; }
        public string itemType { get; set; }
        public string itemCode { get; set; }
        public string unitType { get; set; }
        public decimal quantity { get; set; }
        public UnitValue unitValue { get; set; }
        public decimal salesTotal { get; set; }
        public decimal netTotal { get; set; }
        public decimal total { get; set; }
        public decimal valueDifference { get; set; }
        public decimal totalTaxableFees { get; set; }
        public decimal itemsDiscount { get; set; }
        public Discount discount { get; set; }
        public List<TaxableItem> taxableItems { get; set; }
        public string internalCode { get; set; }
    }

    public class UnitValue
    {
        public string currencySold { get; set; }
        public decimal amountEGP { get; set; }
        public decimal amountSold { get; set; }
        public decimal currencyExchangeRate { get; set; }
    }

    public class Discount
    {
        public decimal rate { get; set; }
        public decimal amount { get; set; }
    }

    public class TaxableItem
    {
        public string taxType { get; set; }
        public decimal amount { get; set; }
        public decimal rate { get; set; }
        public string subType { get; set; }
    }

    public class TaxTotal
    {
        public string taxType { get; set; }
        public decimal amount { get; set; }
    }

    public class Signature
    {
        public string signatureType { get; set; }
        public string value { get; set; }
    }
}
