// lang: C#, file: WINAPI.cs, target: Windows 11
// P/Invoke tanımları — injection için gereken tüm WinAPI

using System;
using System.Runtime.InteropServices;

namespace Waze
{
    internal static class WINAPI
    {
        [Flags]
        public enum AllocationType : uint
        {
            COMMIT  = 0x1000,
            RESERVE = 0x2000
        }

        [Flags]
        public enum MemoryProtection : uint
        {
            PAGE_READWRITE = 0x04
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr VirtualAllocEx(
            IntPtr hProcess, IntPtr lpAddress, uint dwSize,
            AllocationType flAllocationType, MemoryProtection flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool WriteProcessMemory(
            IntPtr hProcess, IntPtr lpBaseAddress,
            byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr CreateRemoteThread(
            IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize,
            IntPtr lpStartAddress, IntPtr lpParameter,
            uint dwCreationFlags, IntPtr lpThreadId);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr GetProcAddress(IntPtr hModule, string procName);
    }
}
