using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class GiaoDichBanHang
{
    public int SaleId { get; set; }

    public int? ExhibitionSubmissionId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime? SaleDate { get; set; }

    public decimal? SalePrice { get; set; }

    public virtual KhachHang? Customer { get; set; }

    public virtual TacPhamTrienLam? ExhibitionSubmission { get; set; }
}
