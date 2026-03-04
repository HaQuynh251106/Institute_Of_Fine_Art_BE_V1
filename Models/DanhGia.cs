
﻿using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class DanhGia
{
    public int EvaluationId { get; set; }

    public int? SubmissionId { get; set; }

    public int? StaffId { get; set; }

    public decimal? Score { get; set; }

    public string? Mark { get; set; }

    public string? PositiveRemark { get; set; }

    public string? NegativeRemark { get; set; }

    public string? AreasOfImprovement { get; set; }

    public DateTime? EvaluationDate { get; set; }

    public virtual HoSoNhanVien? Staff { get; set; }

    public virtual BaiNop? Submission { get; set; }
}
