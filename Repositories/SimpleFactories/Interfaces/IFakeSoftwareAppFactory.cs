using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.SimpleFactories.Interfaces
{
    public interface IFakeSoftwareAppFactory
    {
        SoftwareApp GetFakeSoftwareApp(string type);
    }
}
