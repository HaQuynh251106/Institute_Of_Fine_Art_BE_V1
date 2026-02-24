using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class VaiTro
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();
}
