using System.Net.Http;
using System.Runtime.InteropServices;
using System.IO;
namespace OsintDataAggregator
{
    internal class Program
    {
        static async System.Threading.Tasks.Task Main(string[] args)
        {
            Console.Title = "OSINT Data Aggregator v1.0 | Developed by Merve";
            Console.ForegroundColor = ConsoleColor.Green; 

           
            Console.WriteLine(@"
 ██████╗ ███████╗██╗███╗   ██╗████████╗   ██████╗  █████╗ ████████╗ █████╗ 
██╔═══██╗██╔════╝██║████╗  ██║╚══██╔══╝  ██╔════╝ ██╔══██╗╚══██╔══╝██╔══██╗
██║   ██║███████╗██║██╔██╗ ██║   ██║     ██║  ███╗███████║   ██║   ███████║
██║   ██║╚════██║██║██║╚██╗██║   ██║     ██║   ██║██╔══██║   ██║   ██╔══██║
╚██████╔╝███████║██║██║ ╚████║   ██║     ╚██████╔╝██║  ██║   ██║   ██║  ██║
 ╚═════╝ ╚══════╝╚═╝╚═╝  ╚═══╝   ╚═╝      ╚═════╝ ╚═╝  ╚═╝   ╚═╝   ╚═╝  ╚═╝
            ");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=========================================================================");
            Console.WriteLine("   [+] OSINT Data Aggregator v1.0 | Kadim Bilgi Toplayıcı                ");
            Console.WriteLine("   [+] Hedef profilin dijital ayak izlerini tarar ve rapora kaydeder.     ");
            Console.WriteLine("=========================================================================\n");
            Console.ResetColor();




            Console.WriteLine("Osint araci başlatiliyor");
            List<Platform> platformlar = new List<Platform>()
            {
                new Platform("GitHup","https://github.com/{0}"),
                new Platform("Reddit","https://www.reddit.com/user/{0}"),
                new Platform("Linktree","https://linktr.ee/{0}"),
                new Platform("Twitter (X)", "https://x.com/{0}"),
                new Platform("Instagram", "https://www.instagram.com/{0}"),
                new Platform("Pinterest", "https://www.pinterest.com/{0}"),
                new Platform("Twitch", "https://www.twitch.tv/{0}"),
                new Platform("Steam", "https://steamcommunity.com/id/{0}")
            };
            Console.WriteLine($"[+] Toplam {platformlar.Count} adet platform başarıyla belleğe yüklendi:");

            foreach (var platform in platformlar)
            {
                Console.WriteLine($"  - {platform.Ad} (Format: {platform.UrlFormat})");
            }
            using (HttpClient istemci = new HttpClient())
            {
                istemci.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
                Console.Write("Taramak istediğiniz kullanici adini giriniz:");
                string kullaniciadi = Console.ReadLine();
                Console.WriteLine($"{kullaniciadi} için tarama başlatiliyor...\n");

                List<string> bulunanHesaplar = new List<string>();
                foreach (Platform platform in platformlar)
                {
                    string hedefUrl = string.Format(platform.UrlFormat, kullaniciadi);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"[~] {platform.Ad} sorgulanıyor...");
                    Console.ResetColor();





                    try
                    {
                        HttpResponseMessage yanit = await istemci.GetAsync(hedefUrl);
                        int durumkodu = (int)yanit.StatusCode;
                        if (durumkodu == 200)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"Bulundu {platform.Ad} üzerinde bu hesap aktif.(Kod:{durumkodu})");
                            bulunanHesaplar.Add($"[+] {platform.Ad}: {hedefUrl}");
                        }
                        else if (durumkodu == 404)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"Bulunamadı {platform.Ad} üzerinde bu hesap yok.(Kod:{durumkodu})");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"Farklı bir durum döndü{platform.Ad}(Kod:{durumkodu})");

                        }
                    }
                    catch (Exception ex)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine($"Hata oluştu ({platform.Ad}):{ex.Message}");


                    }
                    finally
                    {
                        Console.ResetColor();

                    }


                    if (bulunanHesaplar.Count > 0)
                    {
                        // Masaüstü yolunu otomatik buluyoruz
                        string masaustuYolu = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                        string dosyaAdi = Path.Combine(masaustuYolu, "tum_osint_taramalari.txt");

                        try
                        {
                            // StreamWriter ile dosyayı oluşturup içine yazmaya başlıyoruz
                            using (StreamWriter yazici = new StreamWriter(dosyaAdi,true))
                            {
                                yazici.WriteLine("==================================================");
                                yazici.WriteLine($"OSINT TARAMA RAPORU - Kullanıcı Adı: {kullaniciadi}");
                                yazici.WriteLine($"Tarih: {DateTime.Now}");
                                yazici.WriteLine("==================================================\n");
                                yazici.WriteLine("BULUNAN AKTİF HESAPLAR:");

                                foreach (string hesap in bulunanHesaplar)
                                {
                                    yazici.WriteLine(hesap);
                                }
                            }

                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"\n[★] Rapor başarıyla masaüstüne kaydedildi.");
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine($"\n[X] Rapor dosyası yazılırken hata oluştu: {ex.Message}");
                        }
                        finally
                        {
                            Console.ResetColor();
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("\n[!] Hiçbir platformda aktif hesap bulunamadığı için rapor dosyası oluşturulmadı.");
                        Console.ResetColor();
                    }
                    // ===================================================================
                }












            }
        }





    
               
        }
    
}
