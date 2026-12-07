using System;
using System.Collections.Generic;

namespace HitelesitesAPI.Models;

public partial class Befizete
{
    public int Sorszam { get; set; }

    public string Nev { get; set; } = null!;

    public int Osszeg { get; set; }
}
