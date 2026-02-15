using Models.LegacySoftwareApps;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models.SoftwareApps
{
    public class Game : SoftwareApp
    {
        public string Platform { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public string Developer {  get; set; } = string.Empty;

        public Game()
        {
            Signature = GetSignatureString();
        }

        public Game(DiscGame discGame) 
        {
            Name = discGame.Title;
            Size = discGame.Size;
            Description = discGame.Description;
            Version = discGame.SoftwareVersion;

            Genre = discGame.Genre;
            Platform = discGame.GamingPlatform;
            Developer = discGame.Studio;
        }

        public override string GetSignatureString()
        {
            return Name + " v" + Version + " - " + Developer;
        }

        public override string GetTypeString()
        {
            return typeof(Game).Name;
        }
    }
}
