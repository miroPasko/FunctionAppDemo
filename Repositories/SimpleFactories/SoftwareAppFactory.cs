using Models;
using Models.SoftwareApps;
using Repositories.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.SimpleFactories
{
    public static class SoftwareAppFactory
    {
        public static SoftwareApp GetSoftwareApp(string type) 
        {
            SoftwareApp app;

            switch (type)
            {
                case "game":
                    app =  new Game();
                    break;
                case "editor":
                    app = new Editor();
                    break;
                case "browser":
                    app = new Browser();
                    break;
                default:
                    app = new App();
                    break;
            }
            
            return app; 
        }
    }
}
