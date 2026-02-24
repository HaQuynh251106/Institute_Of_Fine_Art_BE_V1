using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class GiaiThuongHocVien
{
    public int StudentPrizeId { get; set; }

    public int? PrizeId { get; set; }

    public int? StudentId { get; set; }

    public DateTime? AwardDate { get; set; }

    public virtual DanhMucGiaiThuong? Prize { get; set; }

    public virtual HoSoHocVien? Student { get; set; }
}
