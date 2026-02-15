using Models;
using Repositories.Adapters.Interfaces;
using Repositories.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Services
{
    public class SoftwareAppDataService : ISoftwareAppDataService
    {
        ISoftwareAppsForHomeRepo _homeRepo;

        public SoftwareAppDataService(
            ISoftwareAppsForHomeRepo homeRepo
        ) 
        {
            _homeRepo = homeRepo;
        }

        public List<SoftwareApp> GetHomeData(int page, int perPage)
        {
            return _homeRepo.GetHomeData(page, perPage);
        }
    }
}
