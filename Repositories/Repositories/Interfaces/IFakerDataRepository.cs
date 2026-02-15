using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Repositories.Interfaces
{
    public interface IFakerDataRepository
    {
        List<SoftwareApp> GetRandomFakeSoftwareApps(int amount);
    }
}
