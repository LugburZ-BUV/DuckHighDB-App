using System;
using System.Collections.Generic;

namespace DuckHighDB_App.Models;

public partial class NoteType
{
    public int NoteTypeId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<StudentNote> StudentNotes { get; set; } = new List<StudentNote>();
}
