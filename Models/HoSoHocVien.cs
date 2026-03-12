using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class HoSoHocVien
{
    public int StudentId { get; set; }

    public int? UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public DateOnly? EnrollmentDate { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<BaiNop> BaiNops { get; set; } = new List<BaiNop>();

    public virtual ICollection<GiaiThuongHocVien> GiaiThuongHocViens { get; set; } = new List<GiaiThuongHocVien>();

    public virtual Taikhoan? User { get; set; }
}
