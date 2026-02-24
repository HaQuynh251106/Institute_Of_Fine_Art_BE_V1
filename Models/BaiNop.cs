using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class BaiNop
{
    public int SubmissionId { get; set; }

    public int? ContestId { get; set; }

    public int? StudentId { get; set; }

    public string ImagePath { get; set; } = null!;

    public string? Description { get; set; }

    public string? Quotation { get; set; }

    public string? Story { get; set; }

    public string? Poem { get; set; }

    public DateTime? SubmitDate { get; set; }

    public bool? IsLate { get; set; }

    public virtual CuocThi? Contest { get; set; }

    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    public virtual HoSoHocVien? Student { get; set; }

    public virtual TacPhamTrienLam? TacPhamTrienLam { get; set; }
}
