namespace TechVault.Enums
{
    public enum ProductType
    {
        Physical = 1,
        DigitalKey = 2,
        DigitalDownload = 3
    }

    public enum LicenseKeyStatus
    {
        Available = 1,
        Reserved = 2,
        Sold = 3,
        Revoked = 4
    }

    public enum OrderStatus
    {
        Pending = 1,
        Paid = 2,
        Processing = 3,
        PartiallyFulfilled = 4,
        Shipped = 5,
        Delivered = 6,
        Completed = 7,
        Cancelled = 8
    }

    public enum FulfillmentStatus
    {
        Pending = 1,
        KeyDelivered = 2,
        DownloadReady = 3,
        Packed = 4,
        Shipped = 5,
        Delivered = 6
    }

    public enum UserRole
    {
        Customer = 1,
        Staff = 2,
        Admin = 3,
        Manager = 4
    }
}