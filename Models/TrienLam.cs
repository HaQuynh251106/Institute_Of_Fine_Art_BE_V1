using System;
using System.Collections.Generic;

namespace Institute_Of_Fine_Art_BE.Models;

public partial class TrienLam
{
    public int ExhibitionId { get; set; }

    public string ExhibitionName { get; set; } = null!;

    public string? Description { get; set; }

    public string? Location { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public virtual ICollection<TacPhamTrienLam> TacPhamTrienLams { get; set; } = new List<TacPhamTrienLam>();
}
