using System;
using System.ComponentModel.DataAnnotations;

namespace combot.Database
{
    public partial class PointThings
    {
        [Key]
        public ulong Id { get; set; }
        public int Points { get; set; }
    }
}