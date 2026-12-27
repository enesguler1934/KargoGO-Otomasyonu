using System.Security.Cryptography;
using System;
using System.IO;
using System.Data.SQLite;

namespace KargoGO_otomasyonu
{
    public static class Veritabani
    {
        static string dbFileName = Path.Combine(
            AppContext.BaseDirectory, "KargoOtomasyon.db");

        public static SQLiteConnection BaglantiOlustur()
        {
            return new SQLiteConnection(
                "Data Source=" + dbFileName + ";Foreign Keys=True");
        }

        public static void TablolariOlustur()
        {
            if (!File.Exists(dbFileName))
            {
                SQLiteConnection.CreateFile(dbFileName);
            }

            using (SQLiteConnection connection = BaglantiOlustur())
            {
                connection.Open();

                using (SQLiteCommand cmd = new SQLiteCommand())
                {
                    cmd.Connection = connection;

                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Personeller (
                        PersonelID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Ad TEXT NOT NULL,
                        Soyad TEXT NOT NULL,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        SifreHash TEXT NOT NULL
                    )";

                    cmd.ExecuteNonQuery();

                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Kargolar (
                        KargoID INTEGER PRIMARY KEY AUTOINCREMENT,
                        TakipNo TEXT NOT NULL UNIQUE,
                        Gonderen TEXT NOT NULL,
                        Alici TEXT NOT NULL,
                        Telefon TEXT NOT NULL,
                        Sehir TEXT NOT NULL,
                        Adres TEXT NOT NULL,
                        Agirlik REAL NOT NULL,
                        Ucret REAL NOT NULL,
                        KayitTarihi TEXT NOT NULL,
                        Durum TEXT NOT NULL DEFAULT 'Şubede',
                        PersonelID INTEGER NOT NULL,
                        FOREIGN KEY (PersonelID)
                            REFERENCES Personeller(PersonelID)
                    )";

                    cmd.ExecuteNonQuery();
                }

                connection.Close();
            }
        }

        // Şifre hash oluşturma metodu
        public static string SifreHashOlustur(string sifre)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                sifre, salt, 600000,
                HashAlgorithmName.SHA256, 32);

            return Convert.ToBase64String(salt) + ":" +
                   Convert.ToBase64String(hash);
        }
        public static bool SifreDogrula(string sifre, string kayitliHash)
        {
            string[] parcalar = kayitliHash.Split(':');

            if (parcalar.Length != 2)
                return false;

            byte[] salt = Convert.FromBase64String(parcalar[0]);
            byte[] eskiHash = Convert.FromBase64String(parcalar[1]);

            byte[] yeniHash = Rfc2898DeriveBytes.Pbkdf2(
                sifre, salt, 600000,
                HashAlgorithmName.SHA256, 32);

            return CryptographicOperations.FixedTimeEquals(
                eskiHash, yeniHash);
        }
    }
}