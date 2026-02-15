using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public abstract class SoftwareApp : ISoftwareApp
    {
        public int Size { get; set; } = 0;

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Author {  get; set; } = string.Empty;

        public string Version { get; set; } = "1.0";

        public string Signature { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public SoftwareApp() 
        {
            Type = GetTypeString();
            Signature = GetTypeString();
        }

        public virtual int GetInstallationTime(float discSpeed)
        {
            return (int)Math.Floor(Size / discSpeed); 
        }

        public virtual string GetSignatureString()
        {
            return Name + " v" + Version + " - " + Author;
        }

        public virtual string GetTypeString()
        {
            return typeof(SoftwareApp).Name;
        }
    }
}
