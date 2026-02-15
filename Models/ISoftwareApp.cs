namespace Models
{
    public interface ISoftwareApp
    {
        public int GetInstallationTime(float discSpeed);

        public string GetSignatureString();

        public string GetTypeString();
    }
}
