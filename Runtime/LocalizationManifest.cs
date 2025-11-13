using Newtonsoft.Json;
using System;

namespace SparkyGames.StringLocalization
{
    /// <summary>
    /// Localization Manifest
    /// </summary>
    [Serializable]
    internal class LocalizationManifest
    {
        /// <summary>
        /// The version
        /// </summary>
        public int version;

        /// <summary>
        /// The files
        /// </summary>
        public string[] files;

        /// <summary>
        /// Gets or sets the default.
        /// </summary>
        /// <value>
        /// The default.
        /// </value>
        [JsonProperty("deafult")]
        public string Default {  get; set; }
    }
}
