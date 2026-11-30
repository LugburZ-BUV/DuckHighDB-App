using System;
using System.Collections.Generic;

namespace DuckHighDB_App.Models;

public partial class VwGradesLastMonth
{
    public string Elev { get; set; } = null!;

    public string Ämne { get; set; } = null!;

    public string? Betyg { get; set; }

    public string Lärare { get; set; } = null!;

    public DateOnly Datum { get; set; }
}
