using MaxVerse.API.Models.Base;
using MaxVerse.API.Models.Orders;
using MaxVerse.API.Models.Promotions;
using MaxVerse.API.Models.Users;

namespace MaxVerse.API.Models.Promotions;

public class VoucherUsage : BaseEntity
{
    public int VoucherId { get; set; }

    public int UserId { get; set; }

    public int OrderId { get; set; }

    public decimal DiscountAmount { get; set; }

    //---------------- Navigation ----------------//

    public Voucher Voucher { get; set; } = null!;

    public User User { get; set; } = null!;

    public ShopOrder Order { get; set; } = null!;
}