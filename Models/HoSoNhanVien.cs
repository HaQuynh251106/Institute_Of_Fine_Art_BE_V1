using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class HoSoNhanVien
{
    public int StaffId { get; set; }

    public int? UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? Position { get; set; }

    public string? Remark { get; set; }

    public DateOnly? JoinDate { get; set; }

    public string? HandledClass { get; set; }

    public string? HandledSubject { get; set; }

    public virtual ICollection<CuocThi> CuocThis { get; set; } = new List<CuocThi>();

    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    public virtual ICollection<HoiDongChamThi> HoiDongChamThis { get; set; } = new List<HoiDongChamThi>();

    public virtual TaiKhoan? User { get; set; }
}
