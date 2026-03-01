using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class CuocThi
{
    public int ContestId { get; set; }

    public string ContestName { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string? Conditions { get; set; }

    public string? PrizeDescription { get; set; }

    public int? CreatedByStaffId { get; set; }

    public virtual ICollection<BaiNop> BaiNops { get; set; } = new List<BaiNop>();

    public virtual HoSoNhanVien? CreatedByStaff { get; set; }

    public virtual ICollection<DanhMucGiaiThuong> DanhMucGiaiThuongs { get; set; } = new List<DanhMucGiaiThuong>();

    public virtual ICollection<HoiDongChamThi> HoiDongChamThis { get; set; } = new List<HoiDongChamThi>();
}

// jdsjfsdhfjkdhsfsjsd

