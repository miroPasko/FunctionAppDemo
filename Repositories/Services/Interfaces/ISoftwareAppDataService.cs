using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Services.Interfaces
{
    public interface ISoftwareAppDataService
    {
        List<SoftwareApp> GetHomeData(int page, int perPage);
    }
}
