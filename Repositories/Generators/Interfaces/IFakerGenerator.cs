using Bogus;
using Models.SoftwareApps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.Generators.Interfaces
{
    public interface IFakerGenerator
    {
        Faker<Game> GetGameFaker();

        Faker<Browser> GetBrowserFaker();

        Faker<Editor> GetEditorFaker();

        Faker<App> GetAppFaker();
    }
}
