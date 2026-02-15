using System;
using System.Collections.Generic;
using System.Text;

namespace Models.SoftwareApps
{
    public class App : SoftwareApp
    {
        public override string GetTypeString()
        {
            return typeof(App).Name;
        }
    }
}
