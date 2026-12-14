namespace মতলব_এন্টারপ্রাইজ.Models.Enums;

public enum SaleStatus
{
    // Online order statuses
    Pending    = 0,   // Customer placed order, awaiting admin action
    Processing = 1,   // Admin confirmed, being prepared
    ReadyForPickup = 4, // Ready for customer pickup
    Delivered  = 5,   // Delivered / fulfilled
    // POS / general statuses
    Completed  = 2,   // POS sale completed
    Refunded   = 6,
    Voided     = 3,
    Cancelled  = 7    // Admin or customer cancelled
}
