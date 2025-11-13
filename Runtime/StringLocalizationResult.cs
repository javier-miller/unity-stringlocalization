namespace SparkyGames.StringLocalization
{
    internal class StringLocalizationResult
    {
        public StringLocalizationResult(string cultureDefault)
        {
            CultureDefault = cultureDefault;
        }

        public string CultureDefault { get; }
    }
}
