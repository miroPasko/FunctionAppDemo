using System;
using System.Collections.Generic;
using System.Text;

namespace Models.LegacySoftwareApps
{
    public class DiscGame
    {
        public int Size { get; set; } = 0;

        public string Title { get; set; } = string.Empty;

        public string DiscType { get; set; } = string.Empty;

        public string SoftwareVersion { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string GamingPlatform { get; set; } = string.Empty;

        public string Studio {  get; set; } = string.Empty;
    }
}
