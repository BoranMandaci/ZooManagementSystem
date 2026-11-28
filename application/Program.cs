using System;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace ZooManagementApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            string dbYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ZooManagement.accdb");

            if (!File.Exists(dbYolu))
            {
                // Boş .accdb dosyası oluşturma (ADOX COM nesnesi ile Access programı gerekmeden üretir)
                Type catType = Type.GetTypeFromProgID("ADOX.Catalog");
                dynamic cat = Activator.CreateInstance(catType);
                cat.Create($"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbYolu};");
                System.Runtime.InteropServices.Marshal.FinalReleaseComObject(cat);

                string connStr = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbYolu};";
                using (OleDbConnection conn = new OleDbConnection(connStr))
                {
                    conn.Open();
                    string[] komutlar = {
                        "CREATE TABLE EGITMEN (KimlikNo VARCHAR(11) PRIMARY KEY, Ad VARCHAR(50), Yas INTEGER)",
                        "CREATE TABLE EGITMEN_TELEFON (KimlikNo VARCHAR(11), TelefonNo VARCHAR(15), PRIMARY KEY (KimlikNo, TelefonNo), FOREIGN KEY (KimlikNo) REFERENCES EGITMEN(KimlikNo))",
                        "CREATE TABLE HAYVAN (HayvanKod VARCHAR(10) PRIMARY KEY, Ad VARCHAR(50), Irk VARCHAR(50), Cinsiyet VARCHAR(10), Yas INTEGER, KimlikNo VARCHAR(11), FOREIGN KEY (KimlikNo) REFERENCES EGITMEN(KimlikNo))",
                        "CREATE TABLE GOSTERI (GosteriNo INTEGER PRIMARY KEY, Ad VARCHAR(60), Fiyat CURRENCY, Tarih DATETIME, Saat VARCHAR(10))",
                        "CREATE TABLE GOSTERI_ALANI (AlanNo INTEGER PRIMARY KEY, Adres VARCHAR(100), OturmaKapasitesi INTEGER)",
                        "CREATE TABLE HAYVAN_GOSTERI (HayvanKod VARCHAR(10), GosteriNo INTEGER, PRIMARY KEY (HayvanKod, GosteriNo), FOREIGN KEY (HayvanKod) REFERENCES HAYVAN(HayvanKod), FOREIGN KEY (GosteriNo) REFERENCES GOSTERI(GosteriNo))",
                        "CREATE TABLE EGITMEN_GOSTERI (KimlikNo VARCHAR(11), GosteriNo INTEGER, PRIMARY KEY (KimlikNo, GosteriNo), FOREIGN KEY (KimlikNo) REFERENCES EGITMEN(KimlikNo), FOREIGN KEY (GosteriNo) REFERENCES GOSTERI(GosteriNo))",
                        "CREATE TABLE GOSTERI_ALAN (GosteriNo INTEGER, AlanNo INTEGER, PRIMARY KEY (GosteriNo, AlanNo), FOREIGN KEY (GosteriNo) REFERENCES GOSTERI(GosteriNo), FOREIGN KEY (AlanNo) REFERENCES GOSTERI_ALANI(AlanNo))",

                        "INSERT INTO EGITMEN VALUES ('11111111111', 'Ahmet Yılmaz', 34)",
                        "INSERT INTO EGITMEN VALUES ('22222222222', 'Zeynep Kaya', 29)",
                        "INSERT INTO EGITMEN VALUES ('33333333333', 'Mehmet Demir', 41)",

                        "INSERT INTO EGITMEN_TELEFON VALUES ('11111111111', '05321112233')",
                        "INSERT INTO EGITMEN_TELEFON VALUES ('11111111111', '05421112244')",
                        "INSERT INTO EGITMEN_TELEFON VALUES ('22222222222', '05332223344')",
                        "INSERT INTO EGITMEN_TELEFON VALUES ('33333333333', '05053334455')",

                        "INSERT INTO HAYVAN VALUES ('H001', 'Simba', 'Afrika Aslanı', 'Erkek', 5, '11111111111')",
                        "INSERT INTO HAYVAN VALUES ('H002', 'Pamuk', 'Yunus', 'Dişi', 6, '22222222222')",
                        "INSERT INTO HAYVAN VALUES ('H003', 'Kral', 'Bengal Kaplanı', 'Erkek', 4, '11111111111')",
                        "INSERT INTO HAYVAN VALUES ('H004', 'Dumbo', 'Asya Fili', 'Erkek', 8, '33333333333')",

                        "INSERT INTO GOSTERI VALUES (101, 'Yunusların Dansı', 250, #2026-12-15#, '14:00')",
                        "INSERT INTO GOSTERI VALUES (102, 'Büyük Kediler Şovu', 300, #2026-12-16#, '16:30')",
                        "INSERT INTO GOSTERI VALUES (103, 'Devlerin Yürüyüşü', 200, #2026-12-17#, '11:00')",

                        "INSERT INTO GOSTERI_ALANI VALUES (1, 'Kuzey Su Parkı Havuzu', 500)",
                        "INSERT INTO GOSTERI_ALANI VALUES (2, 'Merkez Büyük Arena', 800)",
                        "INSERT INTO GOSTERI_ALANI VALUES (3, 'Doğu Açık Hava Sahnesi', 350)",

                        "INSERT INTO HAYVAN_GOSTERI VALUES ('H002', 101)",
                        "INSERT INTO HAYVAN_GOSTERI VALUES ('H001', 102)",
                        "INSERT INTO HAYVAN_GOSTERI VALUES ('H003', 102)",
                        "INSERT INTO HAYVAN_GOSTERI VALUES ('H004', 103)",

                        "INSERT INTO EGITMEN_GOSTERI VALUES ('22222222222', 101)",
                        "INSERT INTO EGITMEN_GOSTERI VALUES ('11111111111', 102)",
                        "INSERT INTO EGITMEN_GOSTERI VALUES ('33333333333', 103)",

                        "INSERT INTO GOSTERI_ALAN VALUES (101, 1)",
                        "INSERT INTO GOSTERI_ALAN VALUES (102, 2)",
                        "INSERT INTO GOSTERI_ALAN VALUES (103, 3)"
                    };

                    foreach (string sql in komutlar)
                    {
                        using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}