using System;
using System.Collections.Generic;
using System.Text;
using Bogus;
using Models;
using Models.SoftwareApps;
using Repositories.Generators.Interfaces;

namespace Repositories.Generators
{
    public class FakerGenerator : IFakerGenerator
    {
        private static readonly string[] gaming_platforms = { "PC", "PS5", "NS2", "XSX" };

        private static readonly string[] editor_types = { "Image", "Text", "Spreadsheet", "Presentation" };

        private static readonly string[] formats = { "TXT", "DOC", "DOCX", "ODT", "XLS", "XLSX", "ODS", "PPT", "PPTX", "ODP", "PDF", "JPG", "PNG", "GIF" };

        public Faker<Game> GetGameFaker()
        {
            var faker = new Faker<Game>();

            faker.RuleFor(g => g.Name, f => f.Internet.DomainName());

            faker.RuleFor(g => g.Size, f => f.Random.Int(1000000,10000000));
            faker.RuleFor(g => g.Author, f => f.Person.FullName);
            faker.RuleFor(g => g.Version, f => f.Internet.Ip());
            faker.RuleFor(g => g.Description, f => f.Lorem.Paragraph());

            faker.RuleFor(g => g.Platform, f => f.PickRandom(gaming_platforms));
            faker.RuleFor(g => g.Genre, f => f.Commerce.Department());
            faker.RuleFor(g => g.Developer, f => f.Company.CompanyName());

            return faker;
        }

        public Faker<Browser> GetBrowserFaker()
        {
            var faker = new Faker<Browser>();

            faker.RuleFor(g => g.Name, f => f.Internet.DomainName());

            faker.RuleFor(g => g.Size, f => f.Random.Int(1000000, 10000000));
            faker.RuleFor(g => g.Version, f => f.Internet.Ip());
            faker.RuleFor(g => g.Description, f => f.Lorem.Paragraph());

            faker.RuleFor(g => g.Company, f => f.Company.CompanyName());
            faker.RuleFor(g => g.SupportedJS, f => f.Internet.Ip());
            faker.RuleFor(g => g.SupportedCSS, f => "CSS4");
            faker.RuleFor(g => g.SupportedHTML, f => "HTML5");
            faker.RuleFor(g => g.SupportsFlash, f => f.Random.Bool());

            return faker;
        }

        public Faker<Editor> GetEditorFaker()
        {
            var faker = new Faker<Editor>();

            faker.RuleFor(g => g.Name, f => f.Database.Collation());

            faker.RuleFor(g => g.Size, f => f.Random.Int(1000000, 10000000));
            faker.RuleFor(g => g.Version, f => f.Internet.Ip());
            faker.RuleFor(g => g.Description, f => f.Lorem.Paragraph());

            faker.RuleFor(g => g.Company, f => f.Company.CompanyName());
            faker.RuleFor(g => g.EditorType, f => f.PickRandom(editor_types));
            faker.RuleFor(g => g.SupportedFormats, f => f.Make(3, () => f.PickRandom(formats)));

            return faker;
        }

        public Faker<App> GetAppFaker()
        {
            var faker = new Faker<App>();

            faker.RuleFor(g => g.Name, f => f.Database.Collation());

            faker.RuleFor(g => g.Size, f => f.Random.Int(1000000, 10000000));
            faker.RuleFor(g => g.Version, f => f.Internet.Ip());
            faker.RuleFor(g => g.Description, f => f.Lorem.Paragraph());

            return faker;
        }
    }
}
