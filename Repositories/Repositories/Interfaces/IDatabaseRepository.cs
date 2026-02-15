using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Repositories.Interfaces
{
    public interface IDatabaseRepository
    {
        public List<SoftwareApp> GetSoftwareApps(int pageIndex, int pageSize);
    }
}
