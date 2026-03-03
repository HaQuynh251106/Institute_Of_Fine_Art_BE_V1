using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BaiNop> BaiNops { get; set; }

    public virtual DbSet<CuocThi> CuocThis { get; set; }

    public virtual DbSet<DanhGia> DanhGias { get; set; }

    public virtual DbSet<DanhMucGiaiThuong> DanhMucGiaiThuongs { get; set; }

    public virtual DbSet<GiaiThuongHocVien> GiaiThuongHocViens { get; set; }

    public virtual DbSet<GiaoDichBanHang> GiaoDichBanHangs { get; set; }

    public virtual DbSet<HoSoHocVien> HoSoHocViens { get; set; }

    public virtual DbSet<HoSoNhanVien> HoSoNhanViens { get; set; }

    public virtual DbSet<HoiDongChamThi> HoiDongChamThis { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<TacPhamTrienLam> TacPhamTrienLams { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<TrienLam> TrienLams { get; set; }

    public virtual DbSet<VaiTro> VaiTros { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BaiNop>(entity =>
        {
            entity.HasKey(e => e.SubmissionId).HasName("PK__BaiNop__449EE125F850033C");

            entity.ToTable("BaiNop");

            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.IsLate).HasDefaultValue(false);
            entity.Property(e => e.SubmitDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Contest).WithMany(p => p.BaiNops)
                .HasForeignKey(d => d.ContestId)
                .HasConstraintName("FK__BaiNop__ContestI__2A4B4B5E");

            entity.HasOne(d => d.Student).WithMany(p => p.BaiNops)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__BaiNop__StudentI__2B3F6F97");
        });

        modelBuilder.Entity<CuocThi>(entity =>
        {
            entity.HasKey(e => e.ContestId).HasName("PK__CuocThi__87DE0B1A3EE748A4");

            entity.ToTable("CuocThi");

            entity.Property(e => e.ContestName).HasMaxLength(200);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByStaff).WithMany(p => p.CuocThis)
                .HasForeignKey(d => d.CreatedByStaffId)
                .HasConstraintName("FK__CuocThi__Created__1FCDBCEB");
        });

        modelBuilder.Entity<DanhGia>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => new { e.SubmissionId, e.StaffId })
                  .IsUnique();

            entity.Property(e => e.BestPoint)
                  .HasColumnType("float");

            entity.Property(e => e.GoodPoint)
                  .HasColumnType("float");

            entity.Property(e => e.PositivePoint)
                  .HasColumnType("float");

            entity.Property(e => e.NegativePoint)
                  .HasColumnType("float");

            entity.Property(e => e.Comment)
                  .HasMaxLength(500);

            entity.Property(e => e.CreatedAt)
                  .HasDefaultValueSql("(getdate())")
                  .HasColumnType("datetime");

            entity.HasOne(d => d.Submission)
                  .WithMany(p => p.DanhGias)
                  .HasForeignKey(d => d.SubmissionId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Staff)
                  .WithMany(p => p.DanhGias)
                  .HasForeignKey(d => d.StaffId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<DanhMucGiaiThuong>(entity =>
        {
            entity.HasKey(e => e.PrizeId).HasName("PK__DanhMucG__5C36F4DB7B72AFC1");

            entity.ToTable("DanhMucGiaiThuong");

            entity.Property(e => e.PrizeName).HasMaxLength(100);
            entity.Property(e => e.PrizeValue).HasMaxLength(200);

            entity.HasOne(d => d.Contest).WithMany(p => p.DanhMucGiaiThuongs)
                .HasForeignKey(d => d.ContestId)
                .HasConstraintName("FK__DanhMucGi__Conte__22AA2996");
        });

        modelBuilder.Entity<GiaiThuongHocVien>(entity =>
        {
            entity.HasKey(e => e.StudentPrizeId).HasName("PK__GiaiThuo__AD35AD3B39CCC40B");

            entity.ToTable("GiaiThuongHocVien");

            entity.Property(e => e.AwardDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Prize).WithMany(p => p.GiaiThuongHocViens)
                .HasForeignKey(d => d.PrizeId)
                .HasConstraintName("FK__GiaiThuon__Prize__35BCFE0A");

            entity.HasOne(d => d.Student).WithMany(p => p.GiaiThuongHocViens)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK__GiaiThuon__Stude__36B12243");
        });

        modelBuilder.Entity<GiaoDichBanHang>(entity =>
        {
            entity.HasKey(e => e.SaleId).HasName("PK__GiaoDich__1EE3C3FF7F77CF21");

            entity.ToTable("GiaoDichBanHang");

            entity.HasIndex(e => e.ExhibitionSubmissionId, "UQ__GiaoDich__2CB9B456A6ADB00C").IsUnique();

            entity.Property(e => e.SaleDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SalePrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Customer).WithMany(p => p.GiaoDichBanHangs)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__GiaoDichB__Custo__46E78A0C");

            entity.HasOne(d => d.ExhibitionSubmission).WithOne(p => p.GiaoDichBanHang)
                .HasForeignKey<GiaoDichBanHang>(d => d.ExhibitionSubmissionId)
                .HasConstraintName("FK__GiaoDichB__Exhib__45F365D3");
        });

        modelBuilder.Entity<HoSoHocVien>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK__HoSoHocV__32C52B99BD83F665");

            entity.ToTable("HoSoHocVien");

            entity.HasIndex(e => e.UserId, "UQ__HoSoHocV__1788CC4DB800C0CC").IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.User).WithOne(p => p.HoSoHocVien)
                .HasForeignKey<HoSoHocVien>(d => d.UserId)
                .HasConstraintName("FK__HoSoHocVi__UserI__1CF15040");
        });

        modelBuilder.Entity<HoSoNhanVien>(entity =>
        {
            entity.HasKey(e => e.StaffId).HasName("PK__HoSoNhan__96D4AB172142D899");

            entity.ToTable("HoSoNhanVien");

            entity.HasIndex(e => e.UserId, "UQ__HoSoNhan__1788CC4D416F9343").IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.HandledClass).HasMaxLength(100);
            entity.Property(e => e.HandledSubject).HasMaxLength(100);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Position).HasMaxLength(100);

            entity.HasOne(d => d.User).WithOne(p => p.HoSoNhanVien)
                .HasForeignKey<HoSoNhanVien>(d => d.UserId)
                .HasConstraintName("FK__HoSoNhanV__UserI__1920BF5C");
        });

        modelBuilder.Entity<HoiDongChamThi>(entity =>
        {
            entity.HasKey(e => new { e.ContestId, e.StaffId }).HasName("PK__HoiDongC__EEB341AB4EC15CB5");

            entity.ToTable("HoiDongChamThi");

            entity.Property(e => e.AssignedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Contest).WithMany(p => p.HoiDongChamThis)
                .HasForeignKey(d => d.ContestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HoiDongCh__Conte__25869641");

            entity.HasOne(d => d.Staff).WithMany(p => p.HoiDongChamThis)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HoiDongCh__Staff__267ABA7A");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__KhachHan__A4AE64D8EAB65998");

            entity.ToTable("KhachHang");

            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TacPhamTrienLam>(entity =>
        {
            entity.HasKey(e => e.ExhibitionSubmissionId).HasName("PK__TacPhamT__2CB9B45761E01BF4");

            entity.ToTable("TacPhamTrienLam");

            entity.HasIndex(e => e.SubmissionId, "UQ__TacPhamT__449EE124FBB6CDE4").IsUnique();

            entity.Property(e => e.IsPaid).HasDefaultValue(false);
            entity.Property(e => e.IsSold).HasDefaultValue(false);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Exhibition).WithMany(p => p.TacPhamTrienLams)
                .HasForeignKey(d => d.ExhibitionId)
                .HasConstraintName("FK__TacPhamTr__Exhib__3D5E1FD2");

            entity.HasOne(d => d.Submission).WithOne(p => p.TacPhamTrienLam)
                .HasForeignKey<TacPhamTrienLam>(d => d.SubmissionId)
                .HasConstraintName("FK__TacPhamTr__Submi__3E52440B");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__TaiKhoan__1788CC4C4F6F2C5D");

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.Username, "UQ__TaiKhoan__536C85E45CF0CF70").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Role).WithMany(p => p.TaiKhoans)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__TaiKhoan__RoleId__1367E606");
        });

        modelBuilder.Entity<TrienLam>(entity =>
        {
            entity.HasKey(e => e.ExhibitionId).HasName("PK__TrienLam__32CDCC1EF3002943");

            entity.ToTable("TrienLam");

            entity.Property(e => e.ExhibitionName).HasMaxLength(200);
            entity.Property(e => e.Location).HasMaxLength(200);
        });

        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__VaiTro__8AFACE1AB7E52532");

            entity.ToTable("VaiTro");

            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
