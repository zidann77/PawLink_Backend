namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.Invoices.InvoiceStatus (tinyint, CHECK 0-3).
/// </summary>
public enum InvoiceStatus : byte
{
    Draft = 0,
    Issued = 1,
    Paid = 2,
    Cancelled = 3
}
