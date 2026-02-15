using Models;
using Repositories.Adapters.Interfaces;
using Repositories.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Adapters
{
    public class DatabaseRepoAdapter : ISoftwareAppsForHomeRepo
    {
        private readonly IDatabaseRepository _repository;

        public DatabaseRepoAdapter(IDatabaseRepository repository)
        {
            _repository = repository;
        }

        public List<SoftwareApp> GetHomeData(int page, int perPage)
        {
            return _repository.GetSoftwareApps(page, perPage);
        }
    }
}
