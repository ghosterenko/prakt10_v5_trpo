using System;
using System.Collections.Generic;
using System.Text;

namespace prakt10.Models
{
    public class BackupProfile
    {
        public string Name { get; set; }
        public string Source { get; set; }
        public string Target { get; set; }

        public BackupProfile Clone()
        {
            return new BackupProfile
            {
                Name = Name + " копия",
                Source = Source,
                Target = Target
            };
        }
        public override string ToString()
        {
            return $"{Name} {Source} {Target}";
        }
    }
}
