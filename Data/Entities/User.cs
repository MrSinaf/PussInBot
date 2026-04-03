using System;
using System.Collections.Generic;

namespace PussInBot.Data.Entities;

public partial class User
{
    public ulong Id { get; set; }

    public float Money { get; set; }

    public uint Insects { get; set; }

    public uint Xp { get; set; }
}
