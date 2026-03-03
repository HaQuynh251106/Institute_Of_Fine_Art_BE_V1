using System.ComponentModel.DataAnnotations;

public class DanhGia
{
    [Key]
    public int Id { get; set; }

    public int SubmissionId { get; set; }
    public int StaffId { get; set; }

    public double BestPoint { get; set; }
    public double GoodPoint { get; set; }
    public double PositivePoint { get; set; }
    public double NegativePoint { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual BaiNop Submission { get; set; } = null!;
    public virtual HoSoNhanVien Staff { get; set; } = null!;
}