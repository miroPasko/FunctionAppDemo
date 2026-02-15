using Models;
using System;
using System.Collections.Generic;
using System.Text;
using Repositories.Repositories.Interfaces;
using Repositories.SimpleFactories.Interfaces;
using Bogus;

namespace Repositories.Repositories
{
    public class FakerDataRepository : IFakerDataRepository
    {
        private static readonly string[] app_types = { "game", "browser", "editor", "app" };

        private readonly IFakeSoftwareAppFactory _fakeAppFactory;

        public FakerDataRepository(IFakeSoftwareAppFactory fakeAppFactory) 
        {
            _fakeAppFactory = fakeAppFactory;
        }

        public List<SoftwareApp> GetRandomFakeSoftwareApps(int amount)
        {
            var softwareAppList = new List<SoftwareApp>();

            Random random = new Random();
            string[] randomApps = random.GetItems<string>(app_types, amount);

            foreach (var app in randomApps) 
            {
                softwareAppList.Add(_fakeAppFactory.GetFakeSoftwareApp(app));
            }

            return softwareAppList;
        }
    }
}
