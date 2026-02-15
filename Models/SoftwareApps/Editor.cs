using System;
using System.Collections.Generic;
using System.Text;

namespace Models.SoftwareApps
{
    public class Editor : SoftwareApp
    {
        public string Company { get; set; } = string.Empty;

        public string EditorType { get; set; } = string.Empty;

        public List<string> SupportedFormats { get; set; } = new List<string>();


        public override string GetSignatureString()
        {
            return Name + " v" + Version + " - " + Company;
        }

        public override string GetTypeString()
        {
            return typeof(Editor).Name;
        }
    }
}
