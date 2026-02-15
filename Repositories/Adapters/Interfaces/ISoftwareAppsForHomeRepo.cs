using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Adapters.Interfaces
{
    public interface ISoftwareAppsForHomeRepo
    {
        List<SoftwareApp> GetHomeData(int page, int perPage);
    }
}
