using System;
using System.Linq;

namespace modul8_103082400028
{
    class Program
    {
        static void Main()
        {
            // 1. Load konfigurasi
            TransferConfig config = TransferConfig.LoadConfig();

            // Simpan nilai2 dari config untuk kemudahan akses
            string lang = config.Lang;
            int threshold = config.Transfer.Threshold;
            int lowFee = config.Transfer.LowFee;
            int highFee = config.Transfer.HighFee;
            var methods = config.Methods;
            string confirmEn = config.Confirmation.En;
            string confirmId = config.Confirmation.Id;

            // 2. Prompt jumlah transfer
            if (lang == "en")
                Console.WriteLine("Please insert the amount of money to transfer:");
            else // id
                Console.WriteLine("Masukkan jumlah uang yang akan di-transfer:");

            string input = Console.ReadLine();
            int amount = int.Parse(input);

            // 3. Hitung fee & total
            int fee = (amount <= threshold) ? lowFee : highFee;
            int total = amount + fee;

            // Output fee & total
            if (lang == "en")
            {
                Console.WriteLine($"Transfer fee = {fee}");
                Console.WriteLine($"Total amount = {total}");
            }
            else
            {
                Console.WriteLine($"Biaya transfer = {fee}");
                Console.WriteLine($"Total biaya = {total}");
            }

            // 4. Pilih metode transfer
            if (lang == "en")
                Console.WriteLine("Select transfer method:");
            else
                Console.WriteLine("Pilih metode transfer:");

            for (int i = 0; i < methods.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {methods[i]}");
            }
            string methodChoice = Console.ReadLine(); // input tidak diproses lebih lanjut (opsional)

            // 5. Konfirmasi transaksi
            if (lang == "en")
                Console.WriteLine($"Please type \"{confirmEn}\" to confirm the transaction:");
            else
                Console.WriteLine($"Ketik \"{confirmId}\" untuk mengkonfirmasi transaksi:");

            string confirmation = Console.ReadLine();

            // 6. Eksekusi konfirmasi
            bool isConfirmed = false;
            if (lang == "en")
                isConfirmed = (confirmation == confirmEn);
            else
                isConfirmed = (confirmation == confirmId);

            if (isConfirmed)
            {
                Console.WriteLine(lang == "en" ? "The transfer is completed" : "Proses transfer berhasil");
            }
            else
            {
                Console.WriteLine(lang == "en" ? "Transfer is cancelled" : "Transfer dibatalkan");
            }

            // Agar console tidak langsung tertutup
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}