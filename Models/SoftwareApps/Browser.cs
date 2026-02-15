using Models.LegacySoftwareApps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.SoftwareApps
{
    public class Browser : SoftwareApp
    {
        public string Company { get; set; } = string.Empty;

        public string SupportedHTML { get; set; } = string.Empty;

        public string SupportedCSS { get; set; } = string.Empty;

        public string SupportedJS { get; set; } = string.Empty;

        public bool SupportsFlash { get; set; } = false;

        public override string GetSignatureString()
        {
            return Name + " v" + Version + " - " + Company;
        }

        public override string GetTypeString()
        {
            return typeof(Browser).Name;
        }
    }
}
