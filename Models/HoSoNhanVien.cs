using Institute_Of_Fine_Art_BE.Models;

public partial class HoSoNhanVien
{
    public int StaffId { get; set; }
    public int? UserId { get; set; }

    public string FullName { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Position { get; set; }
    public string? Remark { get; set; }
    public DateOnly? JoinDate { get; set; }
    public string? HandledClass { get; set; }
    public string? HandledSubject { get; set; }

    public virtual ICollection<CuocThi> CuocThis { get; set; } = new List<CuocThi>();

    // SỬA Ở ĐÂY
    public virtual ICollection<DanhGia> DanhGias { get; set; } = new List<DanhGia>();

    public virtual ICollection<HoiDongChamThi> HoiDongChamThis { get; set; } = new List<HoiDongChamThi>();

    public virtual TaiKhoan? User { get; set; }
}