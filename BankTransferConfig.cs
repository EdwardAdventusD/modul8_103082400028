using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace modul8_103082400028
{
    public class TransferConfig
    {
        // Properti sesuai struktur JSON
        public string Lang { get; set; }
        public TransferDetail Transfer { get; set; }
        public List<string> Methods { get; set; }
        public ConfirmationText Confirmation { get; set; }

        public class TransferDetail
        {
            public int Threshold { get; set; }
            public int LowFee { get; set; }
            public int HighFee { get; set; }
        }

        public class ConfirmationText
        {
            public string En { get; set; }
            public string Id { get; set; }
        }

        // Method untuk load config
        public static TransferConfig LoadConfig()
        {
            string jsonPath = "bank_transfer_config.json";
            TransferConfig config;

            if (File.Exists(jsonPath))
            {
                string jsonString = File.ReadAllText(jsonPath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                config = JsonSerializer.Deserialize<TransferConfig>(jsonString, options);
                // Validasi: jika properti null, diisi default
            }
            else
            {
                // Buat config dengan nilai default
                config = new TransferConfig
                {
                    Lang = "en",
                    Transfer = new TransferDetail
                    {
                        Threshold = 25000000,
                        LowFee = 6500,
                        HighFee = 15000
                    },
                    Methods = new List<string> { "RTO (real-time)", "SKN", "RTGS", "BI FAST" },
                    Confirmation = new ConfirmationText
                    {
                        En = "yes",
                        Id = "ya"
                    }
                };
                // Simpan ke file JSON (format rapi)
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(config, options);
                File.WriteAllText(jsonPath, json);
            }
            return config;
        }
    }
}