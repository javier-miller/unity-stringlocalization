using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine.Networking;

namespace SparkyGames.StringLocalization
{
    internal class StringLocalizationInstaller
    {
        private const string FolderName = "Localization";
        private const string ManifestFile = "localization_manifest.json";
        //const string PlayerPrefInstalledVersion = "LOC_INSTALLED_VERSION";

        /// <summary>
        /// Installs the files asynchronous.
        /// </summary>
        public static async Task<StringLocalizationResult> UpdateFilesAsync()
        {
            var manifestSource = await LoadManifestAsync(GetStreamingFilePath(ManifestFile));
            var manifestTarget = await LoadManifestAsync(GetIntalationFilePath(ManifestFile));

            if (manifestSource is not null && 
                manifestTarget is not null && 
                manifestTarget.version >= manifestSource.version && 
                ExistAllFiles(manifestSource))
            {
                UnityEngine.Debug.Log($"[Loc] Translations are already installed (v{manifestSource.version}).");
                return new StringLocalizationResult(manifestTarget.Default);
            }

            await CopyInstallationFilesAsync(manifestSource);

            return new StringLocalizationResult(manifestSource.Default);
        }

        /// <summary>
        /// Loads the string values.
        /// </summary>
        /// <param name="culture">The culture.</param>
        public static IDictionary<string, string> LoadStringValues(string culture)
        {
            var dstDir = Path.Combine(UnityEngine.Application.persistentDataPath, FolderName);
            if (!Directory.Exists(dstDir))
            {
                UnityEngine.Debug.LogError($"String localization directory not found: '{dstDir}'");
                return new Dictionary<string, string>();
            }

            var dstPath = Path.Combine(dstDir, $"{culture}.json");
            if (!File.Exists(dstPath)) return new Dictionary<string, string>();

            var json = File.ReadAllText(dstPath);
            var jsonContent = JsonConvert.DeserializeObject<IEnumerable<StringResource>>(json);

            return jsonContent.ToDictionary(key => key.key, value => value.value);
        }

        /// <summary>
        /// Exists all files.
        /// </summary>
        /// <param name="manifestSource">The manifest source.</param>
        /// <returns></returns>
        private static bool ExistAllFiles(LocalizationManifest manifestSource)
        {
            if (manifestSource?.files is null) return false;

            var result = true;

            foreach (var file in manifestSource.files)
            {
                if (!File.Exists(GetIntalationFilePath(file)))
                {
                    result = false; 
                    break;
                }
            }

            return result;
        }

        /// <summary>
        /// Copies the installation files asynchronous.
        /// </summary>
        /// <param name="manifestSource">The manifest source.</param>
        private static async Task CopyInstallationFilesAsync(LocalizationManifest manifestSource)
        {
            var dstDir = Path.Combine(UnityEngine.Application.persistentDataPath, FolderName);

            if (Directory.Exists(dstDir)) Directory.Delete(dstDir, true);
            Directory.CreateDirectory(dstDir);

            foreach (var file in manifestSource.files)
            {
                var srcPath = GetStreamingFilePath(file);
                var dstPath = Path.Combine(dstDir, file);

                try
                {
                    var json = await ReadStreamingTextAsync(srcPath);
                    File.WriteAllText(dstPath, json);
                    UnityEngine.Debug.Log($"[Loc] Copied {file} → {dstPath}");
                }
                catch (Exception e)
                {
                    UnityEngine.Debug.LogError($"[Loc] Error copiando {file}: {e.Message}");
                }
            }

            var strManifestSource = JsonConvert.SerializeObject(manifestSource);
            File.WriteAllText(Path.Combine(dstDir, ManifestFile), strManifestSource);

            //PlayerPrefs.SetInt(PlayerPrefInstalledVersion, manifestSource.version);
            //PlayerPrefs.Save();
            UnityEngine.Debug.Log($"[Loc] Instalation/updated complete. Version: {manifestSource.version}");
        }

        /// <summary>
        /// Loads the manifest asynchronous.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        private static async Task<LocalizationManifest> LoadManifestAsync(string path)
        {
            var srcManifestJson = await ReadStreamingTextAsync(GetStreamingFilePath(path));
            if (string.IsNullOrEmpty(srcManifestJson)) return null;

            var srcManifest = JsonConvert.DeserializeObject<LocalizationManifest>(srcManifestJson);
            return srcManifest;
        }

        /// <summary>
        /// Gets the streaming file path.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns></returns>
        private static string GetStreamingFilePath(string file) => Path.Combine(UnityEngine.Application.streamingAssetsPath, FolderName, file);

        /// <summary>
        /// Gets the intalation file path.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <returns></returns>
        private static string GetIntalationFilePath(string file) => Path.Combine(UnityEngine.Application.persistentDataPath, FolderName, file);

        /// <summary>
        /// Reads the streaming text asynchronous.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns></returns>
        /// <exception cref="IOException"></exception>
        private static async Task<string> ReadStreamingTextAsync(string path)
        {
            if (!path.Contains("://") && !path.Contains(":///"))
            {
                return File.Exists(path) ? File.ReadAllText(path) : null;
            }

            using var req = UnityWebRequest.Get(path);
            var op = req.SendWebRequest();
            while (!op.isDone) await Task.Yield();

#if UNITY_2020_3_OR_NEWER
            if (req.result != UnityWebRequest.Result.Success)
#else
            if (req.isNetworkError || req.isHttpError)
#endif
                throw new IOException(req.error);

            return req.downloadHandler.text;
        }
    }
}
