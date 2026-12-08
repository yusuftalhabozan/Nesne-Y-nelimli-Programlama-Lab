using System;
using System.Collections.Generic;

namespace AkilliEvSistemi.Hafta3
{
    // ================= CİHAZ MODELLERİ (Hafta 2'den devralınan yapı) =================

    enum CihazTipi
    {
        Lamba,
        Klima,
        GuvenlikSistemi
    }

    interface IAyarlanabilir
    {
        bool DegerGuncelle(int yeniDeger);
    }

    abstract class AkilliCihaz
    {
        public int CihazId { get; }
        public string Isim { get; }
        public CihazTipi Tip { get; }
        public bool AktifMi { get; private set; }

        protected AkilliCihaz(int cihazId, string isim, CihazTipi tip)
        {
            CihazId = cihazId;
            Isim = isim;
            Tip = tip;
            AktifMi = false;
        }

        public void Ac()
        {
            AktifMi = true;
        }

        public void Kapat()
        {
            AktifMi = false;
        }

        public virtual string AyarDetayi()
        {
            return "-";
        }

        public void BilgiYazdir()
        {
            string durum = AktifMi ? "Açık" : "Kapalı";
            Console.WriteLine(string.Format("{0,-5} {1,-22} {2,-16} {3,-8} {4}", CihazId, Isim, Tip, durum, AyarDetayi()));
        }
    }

    class Lamba : AkilliCihaz, IAyarlanabilir
    {
        public int ParlaklikSeviyesi { get; private set; }

        public Lamba(int cihazId, string isim) : base(cihazId, isim, CihazTipi.Lamba)
        {
            ParlaklikSeviyesi = 50;
        }

        public bool DegerGuncelle(int yeniDeger)
        {
            if (yeniDeger < 1 || yeniDeger > 100)
            {
                return false;
            }
            ParlaklikSeviyesi = yeniDeger;
            return true;
        }

        public override string AyarDetayi()
        {
            return "Parlaklık: %" + ParlaklikSeviyesi;
        }
    }

    class Klima : AkilliCihaz, IAyarlanabilir
    {
        public int SicaklikHedefi { get; private set; }

        public Klima(int cihazId, string isim) : base(cihazId, isim, CihazTipi.Klima)
        {
            SicaklikHedefi = 24;
        }

        public bool DegerGuncelle(int yeniDeger)
        {
            if (yeniDeger < 16 || yeniDeger > 30)
            {
                return false;
            }
            SicaklikHedefi = yeniDeger;
            return true;
        }

        public override string AyarDetayi()
        {
            return "Hedef sıcaklık: " + SicaklikHedefi + " °C";
        }
    }

    class GuvenlikSistemi : AkilliCihaz
    {
        public GuvenlikSistemi(int cihazId, string isim) : base(cihazId, isim, CihazTipi.GuvenlikSistemi)
        {
        }

        public override string AyarDetayi()
        {
            return AktifMi ? "Alarm: Aktif" : "Alarm: Pasif";
        }
    }

    // ================= BİLDİRİM ALTYAPISI (Hafta 3) =================

    interface IBildirimKanali
    {
        void MesajGonder(string icerik);
    }

    class KonsolBildirimKanali : IBildirimKanali
    {
        public void MesajGonder(string icerik)
        {
            Console.WriteLine("[BİLDİRİM] " + icerik);
        }
    }

    // ================= CİHAZ YÖNETİCİSİ (Hafta 3) =================

    class EvCihazYoneticisi
    {
        private readonly List<AkilliCihaz> cihazListesi = new List<AkilliCihaz>();
        private readonly IBildirimKanali bildirimKanali;

        // Bildirim kanalı dışarıdan enjekte edilir; yönetici somut sınıfı bilmez.
        public EvCihazYoneticisi(IBildirimKanali bildirimKanali)
        {
            if (bildirimKanali == null)
            {
                throw new ArgumentNullException(nameof(bildirimKanali));
            }
            this.bildirimKanali = bildirimKanali;
        }

        public bool CihazKaydet(AkilliCihaz cihaz, out string hataMesaji)
        {
            if (cihaz == null)
            {
                hataMesaji = "Eklenecek cihaz boş olamaz.";
                return false;
            }
            if (CihazGetir(cihaz.CihazId) != null)
            {
                hataMesaji = cihaz.CihazId + " ID'li bir cihaz zaten kayıtlı.";
                return false;
            }

            cihazListesi.Add(cihaz);
            hataMesaji = null;
            bildirimKanali.MesajGonder(cihaz.Isim + " sisteme eklendi.");
            return true;
        }

        public AkilliCihaz CihazGetir(int cihazId)
        {
            foreach (AkilliCihaz cihaz in cihazListesi)
            {
                if (cihaz.CihazId == cihazId)
                {
                    return cihaz;
                }
            }
            return null;
        }

        public void TumCihazlariListele()
        {
            if (cihazListesi.Count == 0)
            {
                Console.WriteLine("Kayıtlı cihaz bulunmuyor.");
                return;
            }

            Console.WriteLine(string.Format("{0,-5} {1,-22} {2,-16} {3,-8} {4}", "ID", "İsim", "Tip", "Durum", "Ayar"));
            foreach (AkilliCihaz cihaz in cihazListesi)
            {
                cihaz.BilgiYazdir();
            }
        }

        public bool CihaziAc(int cihazId, out string hataMesaji)
        {
            AkilliCihaz cihaz = CihazGetir(cihazId);
            if (cihaz == null)
            {
                hataMesaji = cihazId + " ID'li cihaz bulunamadı.";
                return false;
            }

            cihaz.Ac();
            hataMesaji = null;
            bildirimKanali.MesajGonder(cihaz.Isim + " açıldı.");
            return true;
        }

        public bool CihaziKapat(int cihazId, out string hataMesaji)
        {
            AkilliCihaz cihaz = CihazGetir(cihazId);
            if (cihaz == null)
            {
                hataMesaji = cihazId + " ID'li cihaz bulunamadı.";
                return false;
            }

            cihaz.Kapat();
            hataMesaji = null;
            bildirimKanali.MesajGonder(cihaz.Isim + " kapatıldı.");
            return true;
        }

        // Ayar öncesi cihazın uygun olup olmadığını kontrol eder.
        public bool AyarYapilabilirMi(int cihazId, out string hataMesaji)
        {
            AkilliCihaz cihaz = CihazGetir(cihazId);
            if (cihaz == null)
            {
                hataMesaji = cihazId + " ID'li cihaz bulunamadı.";
                return false;
            }
            if (!(cihaz is IAyarlanabilir))
            {
                hataMesaji = cihaz.Isim + " ayarlanabilir bir cihaz değil.";
                return false;
            }
            if (!cihaz.AktifMi)
            {
                hataMesaji = cihaz.Isim + " kapalı durumda. Ayarlamak için önce açınız.";
                return false;
            }
            hataMesaji = null;
            return true;
        }

        public bool CihazAyarla(int cihazId, int yeniDeger, out string hataMesaji)
        {
            if (!AyarYapilabilirMi(cihazId, out hataMesaji))
            {
                return false;
            }

            AkilliCihaz cihaz = CihazGetir(cihazId);
            IAyarlanabilir ayarlanabilir = (IAyarlanabilir)cihaz;
            if (!ayarlanabilir.DegerGuncelle(yeniDeger))
            {
                hataMesaji = "Geçersiz değer (" + yeniDeger + "), mevcut ayar korundu.";
                return false;
            }

            hataMesaji = null;
            bildirimKanali.MesajGonder(cihaz.Isim + " güncellendi → " + cihaz.AyarDetayi());
            return true;
        }
    }

    // ================= PROGRAM: kullanıcı menüsü =================

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            IBildirimKanali bildirimKanali = new KonsolBildirimKanali();
            EvCihazYoneticisi yonetici = new EvCihazYoneticisi(bildirimKanali);

            string hataMesaji;
            yonetici.CihazKaydet(new Lamba(1, "Oturma Odası Lambası"), out hataMesaji);
            yonetici.CihazKaydet(new Lamba(2, "Mutfak Lambası"), out hataMesaji);
            yonetici.CihazKaydet(new Klima(3, "Oturma Odası Kliması"), out hataMesaji);
            yonetici.CihazKaydet(new GuvenlikSistemi(4, "Ana Giriş Güvenlik"), out hataMesaji);

            bool calisiyor = true;
            while (calisiyor)
            {
                Console.WriteLine();
                Console.WriteLine("===== AKILLI EV KONTROL MENÜSÜ =====");
                Console.WriteLine("1 - Cihazları listele");
                Console.WriteLine("2 - Yeni cihaz ekle");
                Console.WriteLine("3 - Cihaz aç");
                Console.WriteLine("4 - Cihaz kapat");
                Console.WriteLine("5 - Cihaz ayarla");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");
                string secim = (Console.ReadLine() ?? "").Trim();

                switch (secim)
                {
                    case "1":
                        yonetici.TumCihazlariListele();
                        break;
                    case "2":
                        EklemeMenusu(yonetici);
                        break;
                    case "3":
                        AcKapatMenusu(yonetici, true);
                        break;
                    case "4":
                        AcKapatMenusu(yonetici, false);
                        break;
                    case "5":
                        AyarlamaMenusu(yonetici);
                        break;
                    case "0":
                        calisiyor = false;
                        Console.WriteLine("Çıkış yapılıyor...");
                        break;
                    default:
                        Console.WriteLine("Hata: Geçersiz menü seçimi.");
                        break;
                }
            }
        }

        static bool TamSayiOku(string mesaj, out int sonuc)
        {
            Console.Write(mesaj);
            if (!int.TryParse(Console.ReadLine(), out sonuc))
            {
                Console.WriteLine("Hata: Geçerli bir sayı girmelisiniz.");
                return false;
            }
            return true;
        }

        static void EklemeMenusu(EvCihazYoneticisi yonetici)
        {
            int cihazId;
            if (!TamSayiOku("Cihaz ID: ", out cihazId))
            {
                return;
            }

            Console.Write("Cihaz İsmi: ");
            string isim = (Console.ReadLine() ?? "").Trim();
            if (isim == "")
            {
                Console.WriteLine("Hata: Cihaz ismi boş bırakılamaz.");
                return;
            }

            Console.WriteLine("Tip: 1 - Lamba, 2 - Klima, 3 - Güvenlik Sistemi");
            int tipNo;
            if (!TamSayiOku("Tip seçiminiz: ", out tipNo))
            {
                return;
            }

            AkilliCihaz yeniCihaz;
            if (tipNo == 1)
            {
                yeniCihaz = new Lamba(cihazId, isim);
            }
            else if (tipNo == 2)
            {
                yeniCihaz = new Klima(cihazId, isim);
            }
            else if (tipNo == 3)
            {
                yeniCihaz = new GuvenlikSistemi(cihazId, isim);
            }
            else
            {
                Console.WriteLine("Hata: Geçersiz cihaz tipi.");
                return;
            }

            string hataMesaji;
            if (!yonetici.CihazKaydet(yeniCihaz, out hataMesaji))
            {
                Console.WriteLine("Hata: " + hataMesaji);
            }
        }

        static void AcKapatMenusu(EvCihazYoneticisi yonetici, bool acilsinMi)
        {
            int cihazId;
            if (!TamSayiOku("Cihaz ID: ", out cihazId))
            {
                return;
            }

            string hataMesaji;
            bool basarili = acilsinMi
                ? yonetici.CihaziAc(cihazId, out hataMesaji)
                : yonetici.CihaziKapat(cihazId, out hataMesaji);
            if (!basarili)
            {
                Console.WriteLine("Hata: " + hataMesaji);
            }
        }

        static void AyarlamaMenusu(EvCihazYoneticisi yonetici)
        {
            int cihazId;
            if (!TamSayiOku("Cihaz ID: ", out cihazId))
            {
                return;
            }

            string hataMesaji;
            if (!yonetici.AyarYapilabilirMi(cihazId, out hataMesaji))
            {
                Console.WriteLine("Hata: " + hataMesaji);
                return;
            }

            AkilliCihaz cihaz = yonetici.CihazGetir(cihazId);
            string soru = cihaz.Tip == CihazTipi.Lamba ? "Yeni parlaklık (1-100): " : "Yeni hedef sıcaklık (16-30): ";
            int yeniDeger;
            if (!TamSayiOku(soru, out yeniDeger))
            {
                return;
            }

            if (!yonetici.CihazAyarla(cihazId, yeniDeger, out hataMesaji))
            {
                Console.WriteLine("Hata: " + hataMesaji);
            }
        }
    }
}
