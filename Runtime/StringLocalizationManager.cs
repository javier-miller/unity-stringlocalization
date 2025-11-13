using System.Collections.Generic;
using UnityEngine;

namespace SparkyGames.StringLocalization
{
    /// <summary>
    /// String Localization Manager
    /// </summary>
    public class StringLocalizationManager
    {
        //private static StringLocalizationBehaviourHook _stringLocalizationBehaviour;
        //private static StringLocalizationManager _instance = new StringLocalizationManager();

        private static Dictionary<string, string> _stringValues = new Dictionary<string, string>();
        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns></returns>
        public static string GetValue(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (_stringValues.TryGetValue(key.ToLower(), out var value)) return value;

            //Debug.Log($"String localization resource not found: '{key}'");

            return key;
        }

        /// <summary>
        /// Loads the string values.
        /// </summary>
        /// <param name="values">The values.</param>
        internal static void LoadStringValues(IDictionary<string, string> values)
        {
            _stringValues.Clear();
            if (values is null) return;

            foreach (var keyValue in values)
            {
                _stringValues.Add(keyValue.Key.ToLower(), keyValue.Value);
            }
        }
    }
}
