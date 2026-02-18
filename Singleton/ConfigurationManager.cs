using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hw5.Singleton
{
    public sealed class ConfigurationManager
    {
        private static ConfigurationManager _instance;
        private static readonly object _lock = new object();

        private Dictionary<string, string> _settings;

        private ConfigurationManager()
        {
            _settings = new Dictionary<string, string>();
        }

        public static ConfigurationManager GetInstance()
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ConfigurationManager();
                    }
                }
            }
            return _instance;
        }

        public void SetSetting(string key, string value)
        {
            _settings[key] = value;
        }

        public string GetSetting(string key)
        {
            if (!_settings.ContainsKey(key))
                throw new Exception("Setting not found");

            return _settings[key];
        }

        public void SaveToFile(string path)
        {
            using (StreamWriter writer = new StreamWriter(path))
            {
                foreach (var pair in _settings)
                {
                    writer.WriteLine($"{pair.Key}={pair.Value}");
                }
            }
        }

        public void LoadFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Config file not found");

            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split('=');
                if (parts.Length == 2)
                    _settings[parts[0]] = parts[1];
            }
        }
    }
}
