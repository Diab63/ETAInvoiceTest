using ETA_Test.Models;
using ETA_Test.Models.Eta;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ETA_Test.Mappers
{
    public static class InvoiceToEtaMapper
    {
        public static EtaInvoiceSubmission MapToV09(Invoice invoice)
        {
            decimal taxRate = 14m;

            // Handle line items or use total amount as single line
            List<InvoiceLine> etaLines;
            decimal netAmount;
            decimal taxAmount;

            if (invoice.LineItems != null && invoice.LineItems.Any())
            {
                // Map multiple line items
                etaLines = new List<InvoiceLine>();
                netAmount = 0;
                taxAmount = 0;

                foreach (var item in invoice.LineItems)
                {
                    decimal lineNetAmount = item.Quantity * item.UnitPrice;
                    decimal lineTaxAmount = Math.Round(lineNetAmount * taxRate / 100m, 2);
                    decimal lineTotalAmount = lineNetAmount + lineTaxAmount;

                    netAmount += lineNetAmount;
                    taxAmount += lineTaxAmount;

                    etaLines.Add(new InvoiceLine
                    {
                        description = item.Description,
                        itemType = item.ItemType ?? "GS1",
                        itemCode = item.ItemCode ?? "6221218058490",
                        unitType = item.UnitType ?? "kg",
                        quantity = item.Quantity,
                        internalCode = "IC0",
                        salesTotal = lineNetAmount,
                        netTotal = lineNetAmount,
                        total = lineTotalAmount,
                        valueDifference = 0,
                        totalTaxableFees = 0,
                        itemsDiscount = 0,
                        unitValue = new UnitValue
                        {
                            currencySold = "EGP",
                            amountEGP = item.UnitPrice
                        },
                        discount = new Discount
                        {
                            rate = 0,
                            amount = 0
                        },
                        taxableItems = new List<TaxableItem>
                        {
                            new TaxableItem
                            {
                                taxType = "T1",
                                subType = "V001",
                                amount = lineTaxAmount,
                                rate = taxRate
                            }
                        }
                    });
                }
            }
            else
            {
                // Fallback: single line item from TotalAmount
                netAmount = invoice.TotalAmount;
                taxAmount = Math.Round(netAmount * taxRate / 100m, 2);
                decimal totalAmount = netAmount + taxAmount;

                etaLines = new List<InvoiceLine>
                {
                    new InvoiceLine
                    {
                        description = "Sample Item",
                        itemType = "GS1",
                        itemCode = "6221218058490",
                        unitType = "kg",
                        quantity = 1,
                        internalCode = "IC0",
                        salesTotal = netAmount,
                        netTotal = netAmount,
                        total = totalAmount,
                        valueDifference = 0,
                        totalTaxableFees = 0,
                        itemsDiscount = 0,
                        unitValue = new UnitValue
                        {
                            currencySold = "EGP",
                            amountEGP = netAmount
                        },
                        discount = new Discount
                        {
                            rate = 0,
                            amount = 0
                        },
                        taxableItems = new List<TaxableItem>
                        {
                            new TaxableItem
                            {
                                taxType = "T1",
                                subType = "V001",
                                amount = taxAmount,
                                rate = taxRate
                            }
                        }
                    }
                };
            }

            decimal finalTotalAmount = netAmount + taxAmount;

            return new EtaInvoiceSubmission
            {
                documents = new List<EtaInvoiceDocument>
                {
                    new EtaInvoiceDocument
                    {
                        documentType = "I",
                        documentTypeVersion = "0.9",
                        dateTimeIssued = invoice.IssueDate.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"),
                        taxpayerActivityCode = "8610",
                        internalID = invoice.InvoiceNumber,

                        issuer = new Party
{
    type = "B",
    id = invoice.SellerTaxId ?? "379004372", // Use from DTO
    name = invoice.SellerName,
    address = new Address
    {
        branchId = "1",
        country = "EG",
        governate = "Cairo",
        regionCity = "Nasr City",
        street = "580 Clementina Key",
        buildingNumber = "Bldg. 0",
        postalCode = "68030",
        floor = "1",
        room = "123",
        landmark = "7660 Melody Trail",
        additionalInformation = "beside Townhall"
    }
},

                        receiver = new Party
                        {
                            type = invoice.BuyerType ?? "P",
                            id = invoice.BuyerId ?? "",
                            name = invoice.BuyerName,
                            address = new Address
                            {
                                branchId = "1",
                                country = "EG",
                                governate = "Egypt",
                                regionCity = "Mufazat al Ismlyah",
                                street = "580 Clementina Key",
                                buildingNumber = "Bldg. 0",
                                postalCode = "68030",
                                floor = "1",
                                room = "123",
                                landmark = "7660 Melody Trail",
                                additionalInformation = "beside Townhall"
                            }
                        },

                        invoiceLines = etaLines,
                        totalSalesAmount = netAmount,
                        totalDiscountAmount = 0,
                        netAmount = netAmount,
                        extraDiscountAmount = 0,
                        totalItemsDiscountAmount = 0,
                        totalAmount = finalTotalAmount,

                        taxTotals = new List<TaxTotal>
                        {
                            new TaxTotal
                            {
                                taxType = "T1",
                                amount = taxAmount
                            }
                        },

                        signatures = new List<Signature>()
                    }
                }
            };
        }
    }
}