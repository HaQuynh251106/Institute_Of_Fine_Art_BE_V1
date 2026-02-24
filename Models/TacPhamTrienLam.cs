using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class TacPhamTrienLam
{
    public int ExhibitionSubmissionId { get; set; }

    public int? ExhibitionId { get; set; }

    public int? SubmissionId { get; set; }

    public decimal? Price { get; set; }

    public bool? IsSold { get; set; }

    public bool? IsPaid { get; set; }

    public virtual TrienLam? Exhibition { get; set; }

    public virtual GiaoDichBanHang? GiaoDichBanHang { get; set; }

    public virtual BaiNop? Submission { get; set; }
}
