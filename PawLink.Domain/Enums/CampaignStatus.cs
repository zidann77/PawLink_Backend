namespace PawLink.Domain.Enums;

/// <summary>
/// Values for dbo.DonationCampaign.CampaignStatus (tinyint, CHECK 0-3).
/// </summary>
public enum CampaignStatus : byte
{
    Draft = 0,
    Active = 1,
    Completed = 2,
    Cancelled = 3
}
