using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class DanhMucGiaiThuong
{
    public int PrizeId { get; set; }

    public int? ContestId { get; set; }

    public string PrizeName { get; set; } = null!;

    public string? PrizeValue { get; set; }

    public virtual CuocThi? Contest { get; set; }

    public virtual ICollection<GiaiThuongHocVien> GiaiThuongHocViens { get; set; } = new List<GiaiThuongHocVien>();
}
