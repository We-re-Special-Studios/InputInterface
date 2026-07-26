
using System;
using System.IO;
using System.Reflection;
using SDG.Framework.IO.Deserialization;
using SDG.Framework.IO.Serialization;

namespace InputInterface
{
    public class InputInterfaceConfig
    {
        public int ListenPort { get; set; } = 27017; // 1 above default unturned ports

        private static string GetConfigPath()
        {
            var activeDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            return Path.Combine(activeDirectory ?? ".", "InputInterfaceConfig.json");
        }

        public static InputInterfaceConfig LoadOrCreateDefault()
        {
            var path = GetConfigPath();

            if (File.Exists(path))
            {
                byte[] json = File.ReadAllBytes(path);
                JSONDeserializer deserializer = new();
                var loaded = deserializer.deserialize<InputInterfaceConfig>(json, 0);
                if (loaded != null)
                {
                    return loaded;
                }
                else
                {
                    Helper.Error("Error loading InputInterfaceConfig.json. Overwriting with new config.");
                }
            }

            var config = new InputInterfaceConfig();
            config.Save();
            return config;
        }

        public void Save()
        {
            var path = GetConfigPath();
            JSONSerializer serializer = new();
            serializer.serialize<object>(this, path, false);
        }
    }
}
