using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class HoiDongChamThi
{
    public int ContestId { get; set; }

    public int StaffId { get; set; }

    public DateTime? AssignedDate { get; set; }

    public virtual CuocThi Contest { get; set; } = null!;

    public virtual HoSoNhanVien Staff { get; set; } = null!;
}
