using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class TaiKhoan
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int? RoleId { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual HoSoHocVien? HoSoHocVien { get; set; }

    public virtual HoSoNhanVien? HoSoNhanVien { get; set; }

    public virtual VaiTro? Role { get; set; }
}
