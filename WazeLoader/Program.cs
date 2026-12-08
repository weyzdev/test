// lang: C#, file: Program.cs, target: Windows 11, .NET 6+
// Waze Loader — LoadLibraryA injection (VirtualAllocEx + WriteProcessMemory + CreateRemoteThread)
// targets: javaw, craftrise-x64, sonoyuncuclient

using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Security.AccessControl;
using System.Text;
using System.Threading;

namespace Waze
{
    internal static class Program
    {
        private const string LOADER_VERSION = "1.0";
        private const string DLL_URL        = "https://raw.githubusercontent.com/weyzdev/test/main/Bin/waze.dll";
        private const string DATA_URL       = "https://raw.githubusercontent.com/weyzdev/test/main/data";
        private const string DLL_DIR_NAME   = "waze";
        private const string DLL_FILE_NAME  = "waze.dll";

        private static string _hash              = string.Empty;
        private static string _loaderVersion     = string.Empty;
        private static string _announcementText  = string.Empty;
        private static bool   _showAnnouncement  = false;

        // ── entry ──────────────────────────────────────────────────────────
        private static void Main()
        {
            try
            {
                Console.Title = "waze-loader";
                SetConsoleColors();
                PrintBanner();

                bool isAdmin = new WindowsPrincipal(WindowsIdentity.GetCurrent())
                    .IsInRole(WindowsBuiltInRole.Administrator);

                if (!isAdmin)
                {
                    Log("Yönetici olarak başlatın. (Sağ tık → Yönetici olarak çalıştır)", LogLevel.Error);
                }
                else
                {
                    Start();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("[FATAL] " + ex.ToString());
            }
            finally
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nÇıkmak için bir tuşa bas...");
                Console.ReadKey();
            }
        }

        // ── banner ─────────────────────────────────────────────────────────
        private static void PrintBanner()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
  ██╗    ██╗ █████╗ ███████╗███████╗
  ██║    ██║██╔══██╗╚══███╔╝██╔════╝
  ██║ █╗ ██║███████║  ███╔╝ █████╗  
  ██║███╗██║██╔══██║ ███╔╝  ██╔══╝  
  ╚███╔███╔╝██║  ██║███████╗███████╗
   ╚══╝╚══╝ ╚═╝  ╚═╝╚══════╝╚══════╝
            by weyzdev | v1.0
");
            Console.ForegroundColor = ConsoleColor.White;
        }

        // ── start: veri çek, hash kontrol, inject ─────────────────────────
        private static void Start()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            try
            {
                Log("Veriler kontrol ediliyor.", LogLevel.Info);

                string raw = new WebClient().DownloadString(DATA_URL);
                foreach (string entry in raw.Split(';'))
                {
                    string[] kv = entry.Split(':');
                    if (kv.Length != 2) continue;
                    switch (kv[0].Trim())
                    {
                        case "LOADERVERSION":    _loaderVersion    = kv[1].Trim().ToLower(); break;
                        case "HASH":             _hash             = kv[1].Trim();           break;
                        case "SHOWANNOUNCEMENT": _showAnnouncement = kv[1].Trim().ToLower() == "true"; break;
                        case "ANNOUNCEMENTTEXT": _announcementText = kv[1].Trim();           break;
                    }
                }

                if (_showAnnouncement)
                {
                    Log("Duyuru:", LogLevel.Info);
                    Console.WriteLine("  " + _announcementText);
                }

                if (_loaderVersion != LOADER_VERSION)
                {
                    Log("Waze Loader güncel değil.", LogLevel.Error);
                    Log("Yeni sürüm: https://github.com/weyzdev/test", LogLevel.Info);
                    return;
                }

                Log("Waze başlatılıyor.", LogLevel.Success);
                Inject();
            }
            catch (Exception ex)
            {
                Log("Hata: " + ex.Message, LogLevel.Error);
            }
        }

        // ── inject pipeline ────────────────────────────────────────────────
        private static void Inject()
        {
            Process target = FindTarget();
            if (target == null) { Log("Oyun tespit edilemedi. (javaw / craftrise-x64 / sonoyuncuclient)", LogLevel.Error); return; }

            IntPtr kernel32 = GetKernel32Base();
            if (kernel32 == IntPtr.Zero) { Log("kernel32.dll bulunamadı.", LogLevel.Error); return; }

            string dllPath = GetDllPath();
            if (ShouldUpdate(dllPath)) UpdateDll(dllPath);

            IntPtr hProc = target.Handle;
            if (hProc == IntPtr.Zero) { Log("Oyuna erişilemedi.", LogLevel.Error); return; }

            if (!AllocateAndWrite(hProc, dllPath, out IntPtr pathAddr)) return;
            if (!CreateRemoteThread(hProc, kernel32, pathAddr)) return;

            Log($"Waze yüklendi. ({target.ProcessName} — {target.MainWindowTitle})", LogLevel.Success);
        }

        // ── helpers ────────────────────────────────────────────────────────
        private static Process FindTarget()
        {
            foreach (Process p in Process.GetProcesses())
                if (p.ProcessName is "javaw" or "craftrise-x64" or "sonoyuncuclient")
                    return p;
            return null;
        }

        private static IntPtr GetKernel32Base()
        {
            foreach (ProcessModule m in Process.GetCurrentProcess().Modules)
                if (m.ModuleName.Equals("kernel32.dll", StringComparison.OrdinalIgnoreCase))
                    return m.BaseAddress;
            return IntPtr.Zero;
        }

        private static string GetDllPath()
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), DLL_DIR_NAME);
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, DLL_FILE_NAME);
        }

        private static bool ShouldUpdate(string path)
        {
            if (!File.Exists(path)) return true;
            using FileStream fs = new(path, FileMode.Open, FileAccess.Read);
            string sha = ComputeSha1(fs);
            bool upToDate = sha.Equals(_hash, StringComparison.OrdinalIgnoreCase);
            if (!upToDate) Log("Güncelleme mevcut.", LogLevel.Info);
            return !upToDate;
        }

        private static void UpdateDll(string path)
        {
            WebRequest req = WebRequest.Create(DLL_URL);
            req.Method = "HEAD";
            using (WebResponse res = req.GetResponse())
            {
                double mb = res.ContentLength / 1_048_576.0;
                Log($"Waze indiriliyor ({mb:F2} MB).", LogLevel.Info);
            }
            byte[] data = new WebClient().DownloadData(DLL_URL);
            if (File.Exists(path)) File.Delete(path);
            File.WriteAllBytes(path, data);
        }

        private static bool AllocateAndWrite(IntPtr hProc, string path, out IntPtr addr)
        {
            addr = WINAPI.VirtualAllocEx(hProc, IntPtr.Zero, (uint)path.Length,
                WINAPI.AllocationType.COMMIT | WINAPI.AllocationType.RESERVE,
                WINAPI.MemoryProtection.PAGE_READWRITE);
            if (addr == IntPtr.Zero) { Log("Bellek ayırılamadı.", LogLevel.Error); return false; }

            byte[] bytes = Encoding.ASCII.GetBytes(path);
            if (!WINAPI.WriteProcessMemory(hProc, addr, bytes, (uint)bytes.Length, out _))
            { Log("DLL yolu yazılamadı.", LogLevel.Error); return false; }

            return true;
        }

        private static bool CreateRemoteThread(IntPtr hProc, IntPtr kernel32, IntPtr pathAddr)
        {
            IntPtr loadLib = WINAPI.GetProcAddress(kernel32, "LoadLibraryA");
            IntPtr thread  = WINAPI.CreateRemoteThread(hProc, IntPtr.Zero, 0, loadLib, pathAddr, 0, IntPtr.Zero);
            if (thread == IntPtr.Zero) { Log("Remote thread oluşturulamadı.", LogLevel.Error); return false; }
            return true;
        }

        private static string ComputeSha1(Stream s)
        {
            using SHA1 sha = SHA1.Create();
            return BitConverter.ToString(sha.ComputeHash(s)).Replace("-", "");
        }

        // ── console ────────────────────────────────────────────────────────
        private static void SetConsoleColors() => Console.BackgroundColor = ConsoleColor.Black;

        private static void Log(string text, LogLevel level)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("[");
            Console.ForegroundColor = level switch
            {
                LogLevel.Success => ConsoleColor.Cyan,
                LogLevel.Info    => ConsoleColor.White,
                LogLevel.Error   => ConsoleColor.DarkRed,
                _                => ConsoleColor.Gray
            };
            Console.Write(level switch
            {
                LogLevel.Success => "+",
                LogLevel.Info    => "~",
                LogLevel.Error   => "x",
                _                => "?"
            });
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("] ");
            Console.ForegroundColor = ConsoleColor.White;
            foreach (char c in text) { Console.Write(c); Thread.Sleep(8); }
            Console.WriteLine();
        }

        private enum LogLevel { Success, Info, Error, Unknown }
    }
}
