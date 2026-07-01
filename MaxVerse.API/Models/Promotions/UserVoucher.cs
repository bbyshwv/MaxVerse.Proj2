using MaxVerse.API.Models.Users;

namespace MaxVerse.API.Models.Promotions;

public class UserVoucher
{
    public int UserId { get; set; }

    public int VoucherId { get; set; }

    public bool IsUsed { get; set; }

    public DateTime? UsedAt { get; set; }

    //---------------- Navigation ----------------//

    public User User { get; set; } = null!;

    public Voucher Voucher { get; set; } = null!;
}