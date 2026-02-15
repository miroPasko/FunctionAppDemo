using Models;
using Repositories.Adapters.Interfaces;
using Repositories.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Adapters
{
    public class FakerRepoAdapter : ISoftwareAppsForHomeRepo
    {
        private readonly IFakerDataRepository _repository;

        public FakerRepoAdapter(IFakerDataRepository repository)
        {
            _repository = repository;
        }

        public List<SoftwareApp> GetHomeData(int page, int perPage)
        {
            return _repository.GetRandomFakeSoftwareApps(perPage);
        }
    }
}
