using MaxVerse.API.Models.Base;
using MaxVerse.API.Models.Orders;
using MaxVerse.API.Models.Promotions;
using System.ComponentModel.DataAnnotations;

namespace MaxVerse.API.Models.Promotions;

public class Voucher : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public DiscountType DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public decimal MinimumOrderAmount { get; set; }

    public decimal? MaximumDiscount { get; set; }

    public int UsageLimit { get; set; }

    public int UsedCount { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public bool IsActive { get; set; } = true;

    //---------------- Navigation ----------------//

    public ICollection<UserVoucher> UserVouchers
        = new List<UserVoucher>();

    public ICollection<VoucherUsage> VoucherUsages
        = new List<VoucherUsage>();

    public ICollection<ShopOrder> Orders
        = new List<ShopOrder>();
}