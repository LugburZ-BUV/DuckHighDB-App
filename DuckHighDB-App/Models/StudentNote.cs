using System;
using System.Collections.Generic;

namespace DuckHighDB_App.Models;

public partial class StudentNote
{
    public int NoteId { get; set; }

    public int StudentId { get; set; }

    public int EmployeeId { get; set; }

    public int NoteTypeId { get; set; }

    public string Comment { get; set; } = null!;

    public DateTime AddedDate { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public virtual NoteType NoteType { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
