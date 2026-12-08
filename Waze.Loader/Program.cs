using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace Waze
{
    internal class Program
    {
        public static void Main()
        {
            Console.Title = "waze loader - discord.gg/XskJDsrNds";
            Program.Write("Waze Loader'e hosgeldiniz..", "info");
            WindowsIdentity current = WindowsIdentity.GetCurrent();
            if (current.Owner == current.User)
            {
                Program.Write("Uygulamayi yonetici olarak baslatin.", "error");
            }
            Program.Start();
            Console.ReadKey();
        }

        private static void Write(string text, string type)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("[");
            Console.ForegroundColor = ((type == "success") ? ConsoleColor.Green : ((type == "info") ? ConsoleColor.Cyan : ((type == "error") ? ConsoleColor.DarkRed : ConsoleColor.White)));
            Console.Write((type == "success") ? "+" : ((type == "info") ? "~" : ((type == "error") ? "x" : "?")));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("] ");
            Console.ForegroundColor = ConsoleColor.White;
            for (int i = 0; i < text.Length; i++)
            {
                Console.Write(text[i]);
                Thread.Sleep(10);
            }
            Console.WriteLine();
        }

        private static void Inject()
        {
            Process process = null;
            foreach (Process process2 in Process.GetProcesses())
            {
                if (process2.ProcessName == "javaw" || process2.ProcessName == "craftrise-x64")
                {
                    process = process2;
                }
            }
            if (process == null)
            {
                Program.Write("Oyun bulunamadi.", "error");
                return;
            }
            if (process.ProcessName == "craftrise-x64")
            {
                int num = HookFixer.Fix(process.Handle);
                Program.Write(string.Format("{0} adres yamalandi!", num), "success");
            }
            IntPtr intPtr = IntPtr.Zero;
            foreach (object obj in Process.GetCurrentProcess().Modules)
            {
                ProcessModule processModule = (ProcessModule)obj;
                if (processModule.ModuleName.Equals("kernel32.dll", StringComparison.OrdinalIgnoreCase))
                {
                    intPtr = processModule.BaseAddress;
                }
            }
            if (intPtr == IntPtr.Zero)
            {
                Program.Write("Kernel bulunamadi.", "error");
                return;
            }
            bool flag = false;
            string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "waze");
            if (!Directory.Exists(text))
            {
                Directory.CreateDirectory(text);
            }
            string text2 = Path.Combine(new string[]
            {
                text + "\\waze.dll"
            });
            if (!File.Exists(text2))
            {
                flag = true;
            }
            else
            {
                FileStream fileStream = new FileStream(text2, FileMode.Open, FileAccess.Read);
                if (BitConverter.ToString(SHA1.Create().ComputeHash(fileStream)).Replace("-", "") != Program.Hash)
                {
                    flag = true;
                }
                fileStream.Close();
                fileStream.Dispose();
            }
            if (flag)
            {
                Program.Write("Waze indiriliyor.", "info");
                byte[] bytes = new WebClient().DownloadData("https://github.com/aaleaf/Files/raw/main/Bin/waze.dll");
                Thread.Sleep(500);
                Program.Write("Sifreler cozuluyor.", "info");
                File.Delete(text2);
                File.WriteAllBytes(text2, bytes);
            }
            Thread.Sleep(2000);
            IntPtr handle = process.Handle;
            if (handle == IntPtr.Zero)
            {
                Program.Write("Oyuna erisilemedi.", "error");
                return;
            }
            IntPtr intPtr2 = WINAPI.VirtualAllocEx(handle, IntPtr.Zero, (uint)text2.Length, WINAPI.AllocationType.COMMIT | WINAPI.AllocationType.RESERVE, WINAPI.MemoryProtection.PAGE_READWRITE);
            if (intPtr2 == IntPtr.Zero)
            {
                Program.Write("Oyun hafizasinda alan olusturulamadi.", "error");
                return;
            }
            byte[] bytes2 = Encoding.ASCII.GetBytes(text2);
            IntPtr intPtr3;
            if (!WINAPI.WriteProcessMemory(handle, intPtr2, bytes2, (uint)bytes2.Length, out intPtr3))
            {
                Program.Write("Dll dosya konumu yuklenemedi.", "error");
                return;
            }
            if (WINAPI.CreateRemoteThread(handle, IntPtr.Zero, 0U, WINAPI.GetProcAddress(intPtr, "LoadLibraryA"), intPtr2, 0U, IntPtr.Zero) == IntPtr.Zero)
            {
                Program.Write("Remote thread olusturulamadi.", "error");
                return;
            }
            Program.Write(string.Concat(new string[]
            {
                "Waze yuklendi. (",
                process.ProcessName,
                ", ",
                process.MainWindowTitle,
                ")"
            }), "success");
        }

        private static void Start()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            bool flag = false;
            bool flag2 = false;
            try
            {
                Program.Write("Veriler kontrol ediliyor.", "info");
                foreach (string text in new WebClient().DownloadString("https://raw.githubusercontent.com/aaleaf/Files/main/data").Split(new char[]
                {
                    ';'
                }))
                {
                    if (text.StartsWith("LOADERVERSION"))
                    {
                        if (Program.LoaderVersion != text.Split(new char[]
                        {
                            ':'
                        })[1])
                        {
                            flag = true;
                        }
                    }
                    else if (text.StartsWith("SHOWANNOUNCEMENT"))
                    {
                        if (text.Split(new char[]
                        {
                            ':'
                        })[1].ToLower() == "true")
                        {
                            flag2 = true;
                        }
                    }
                    else if (text.StartsWith("ANNOUNCEMENTTEXT"))
                    {
                        Program.AnnouncementText = text.Split(new char[]
                        {
                            ':'
                        })[1];
                    }
                    else if (text.StartsWith("HASH"))
                    {
                        Program.Hash = text.Split(new char[]
                        {
                            ':'
                        })[1];
                    }
                }
                if (flag)
                {
                    Program.Write("Waze Loader guncel degil.", "error");
                    Program.Write("Yeni surumu https://github.com/aaleaf/Laze-v2 adresinden indirin.", "info");
                }
                else
                {
                    if (flag2)
                    {
                        Program.Write("Duyuru mevcut:", "info");
                        Program.Write(Program.AnnouncementText, "info");
                    }
                    Program.Write("Waze baslatiliyor.", "success");
                    Program.Inject();
                }
            }
            catch (Exception ex)
            {
                Program.Write("Bir hata meydana geldi: " + ex.Message, "error");
            }
        }

        private static string LoaderVersion = "1.2";
        private static string AnnouncementText = "";
        private static string Hash = "";
    }
}
