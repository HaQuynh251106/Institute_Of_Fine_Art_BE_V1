using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class KhachHang
{
    public int CustomerId { get; set; }

    public string? FullName { get; set; }

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public virtual ICollection<GiaoDichBanHang> GiaoDichBanHangs { get; set; } = new List<GiaoDichBanHang>();
}
