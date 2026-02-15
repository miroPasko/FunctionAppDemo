using Bogus;
using Models;
using Models.SoftwareApps;
using Repositories.Generators.Interfaces;
using Repositories.SimpleFactories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories.SimpleFactories
{
    public class FakeSoftwareAppFactory : IFakeSoftwareAppFactory
    {
        private readonly IFakerGenerator _fakerRepository;

        private readonly Faker<Game> _gameFaker;
        private readonly Faker<Browser> _browserFaker;
        private readonly Faker<Editor> _editorFaker;
        private readonly Faker<App> _appFaker;

        public FakeSoftwareAppFactory(IFakerGenerator fakerRepository)
        {
            _fakerRepository = fakerRepository;
            _gameFaker = _fakerRepository.GetGameFaker();
            _browserFaker = _fakerRepository.GetBrowserFaker();
            _editorFaker = _fakerRepository.GetEditorFaker();
            _appFaker = _fakerRepository.GetAppFaker();
        }

        public SoftwareApp GetFakeSoftwareApp(string type)
        {
            SoftwareApp app;

            switch (type)
            {
                case "game":
                    app = _gameFaker.Generate();
                    break;
                case "browser":
                    app = _browserFaker.Generate();
                    break;
                case "editor":
                    app = _editorFaker.Generate();
                    break;
                default:
                    app = _appFaker.Generate();
                    break;
            }

            return app;
        }
    }
}
