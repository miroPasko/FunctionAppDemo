using System;
using System.Collections.Generic;
using System.Text;
using Bogus;
using Models;
using Models.SoftwareApps;
using Repositories.Repositories.Interfaces;

namespace Repositories.Repositories
{
    public class DatabaseRepository : IDatabaseRepository
    {
        public List<SoftwareApp> GetSoftwareApps(int pageIndex, int pageSize)
        {
            // i have no database, so just creating a few derpy entries manually for now.
            var list = new List<SoftwareApp>();

            var game = new Game() { 
                Size = 10000000,
                Name = "Xenoblade",
            };

            list.Add(game);

            return list;
        }
    }
}
