using System.Text.Json;
using hangManGame.Data;

namespace hangManGame.Game
{
    public readonly record struct CategoryProgress(int CompletedLevels, int TotalStars, int NextLevel);

    public static class ProgressStore
    {
        private const string SaveFileName = "hangman_save.json";
        private const string HighScoreKey = "progress_high_score";
        private const string LegacyStarsPrefix = "progress_v3_level_";
        private const int SaveVersion = 1;

        private static readonly object Sync = new();
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            WriteIndented = true
        };

        private static SaveData? _data;

        public static int HighScore
        {
            get
            {
                lock (Sync)
                {
                    return GetDataLocked().HighScore;
                }
            }
            set
            {
                lock (Sync)
                {
                    SaveData data = GetDataLocked();
                    if (data.HighScore == value)
                    {
                        return;
                    }

                    data.HighScore = value;
                    WriteSaveFileLocked(data);
                }
            }
        }

        public static void Initialize()
        {
            lock (Sync)
            {
                SaveData data = GetDataLocked();
                WriteSaveFileLocked(data);
            }
        }

        public static int GetStars(string category, int localNumber)
        {
            lock (Sync)
            {
                SaveData data = GetDataLocked();
                return data.Stars.TryGetValue(StarsKey(category, localNumber), out int stars)
                    ? stars
                    : 0;
            }
        }

        public static CategoryProgress GetCategoryProgress(string category)
        {
            int completed = 0;
            int totalStars = 0;

            lock (Sync)
            {
                SaveData data = GetDataLocked();
                while (true)
                {
                    string key = StarsKey(category, completed + 1);
                    if (!data.Stars.TryGetValue(key, out int stars) || stars <= 0)
                    {
                        break;
                    }

                    totalStars += stars;
                    completed++;
                }
            }

            return new CategoryProgress(completed, totalStars, completed + 1);
        }

        public static void SaveLevelResult(string category, int localNumber, int stars, int score)
        {
            lock (Sync)
            {
                SaveData data = GetDataLocked();
                string key = StarsKey(category, localNumber);
                bool changed = false;

                if (!data.Stars.TryGetValue(key, out int existing) || stars > existing)
                {
                    data.Stars[key] = stars;
                    changed = true;
                }

                if (score > data.HighScore)
                {
                    data.HighScore = score;
                    changed = true;
                }

                if (changed)
                {
                    WriteSaveFileLocked(data);
                }
            }
        }

        private static SaveData GetDataLocked()
        {
            if (_data is not null)
            {
                return _data;
            }

            _data = LoadSaveFile() ?? MigrateFromPreferences();
            return _data;
        }

        private static SaveData? LoadSaveFile()
        {
            try
            {
                string path = SavePath();
                if (!File.Exists(path))
                {
                    return null;
                }

                string json = File.ReadAllText(path);
                SaveData? data = JsonSerializer.Deserialize<SaveData>(json, SerializerOptions);
                if (data is null)
                {
                    return null;
                }

                data.Stars ??= new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                return data;
            }
            catch
            {
                return null;
            }
        }

        private static SaveData MigrateFromPreferences()
        {
            var data = new SaveData();

            try
            {
                data.HighScore = Preferences.Default.Get(HighScoreKey, 0);
            }
            catch
            {
                // Ignore unreadable legacy preferences.
            }

            foreach (string category in WordBank.Categories)
            {
                int categoryIndex = WordBank.GetCategoryIndex(category);
                int legacyStart = categoryIndex * 10 + 1;

                for (int local = 1; local <= 2000; local++)
                {
                    int stars = 0;
                    try
                    {
                        stars = Preferences.Default.Get(V4StarsKey(category, local), 0);
                        if (stars <= 0 && local <= 10)
                        {
                            stars = Preferences.Default.Get($"{LegacyStarsPrefix}{legacyStart + local - 1}_stars", 0);
                        }
                    }
                    catch
                    {
                        break;
                    }

                    if (stars <= 0)
                    {
                        break;
                    }

                    data.Stars[StarsKey(category, local)] = stars;
                }
            }

            return data;
        }

        private static void WriteSaveFileLocked(SaveData data)
        {
            try
            {
                string path = SavePath();
                string? directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string tempPath = path + ".tmp";
                string json = JsonSerializer.Serialize(data, SerializerOptions);
                File.WriteAllText(tempPath, json);
                File.Move(tempPath, path, overwrite: true);
            }
            catch
            {
                // Keep the in-memory state if the device storage is temporarily unavailable.
            }
        }

        private static string SavePath()
            => Path.Combine(FileSystem.AppDataDirectory, SaveFileName);

        private static string StarsKey(string category, int localNumber)
            => $"{category.ToLowerInvariant()}:{localNumber}";

        private static string V4StarsKey(string category, int localNumber)
            => $"progress_v4_{category.ToLowerInvariant()}_level_{localNumber}_stars";

        private sealed class SaveData
        {
            public int Version { get; set; } = SaveVersion;
            public int HighScore { get; set; }
            public Dictionary<string, int> Stars { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        }
    }
}
