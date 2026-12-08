using System;
using System.Runtime.InteropServices;

namespace Waze
{
	// Token: 0x02000004 RID: 4
	internal class WINAPI
	{
		// Token: 0x0600000A RID: 10
		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern IntPtr LoadLibrary(string lpFileName);

		// Token: 0x0600000B RID: 11
		[DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr memcpy(IntPtr dest, IntPtr src, UIntPtr count);

		// Token: 0x0600000C RID: 12
		[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
		public static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, int dwSize, WINAPI.AllocationType dwFreeType);

		// Token: 0x0600000D RID: 13
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, [Out] byte[] lpBuffer, int dwSize, out IntPtr lpNumberOfBytesRead);

		// Token: 0x0600000E RID: 14
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out IntPtr lpNumberOfBytesWritten);

		// Token: 0x0600000F RID: 15
		[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr GetModuleHandle(string lpModuleName);

		// Token: 0x06000010 RID: 16
		[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
		public static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, WINAPI.AllocationType flAllocationType, WINAPI.MemoryProtection flProtect);

		// Token: 0x06000011 RID: 17
		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);

		// Token: 0x06000012 RID: 18
		[DllImport("kernel32.dll")]
		public static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

		// Token: 0x06000013 RID: 19
		[DllImport("kernel32.dll")]
		public static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

		// Token: 0x02000006 RID: 6
		[Flags]
		public enum AllocationType : uint
		{
			// Token: 0x04000009 RID: 9
			COMMIT = 4096U,
			// Token: 0x0400000A RID: 10
			RESERVE = 8192U,
			// Token: 0x0400000B RID: 11
			RESET = 524288U,
			// Token: 0x0400000C RID: 12
			LARGE_PAGES = 536870912U,
			// Token: 0x0400000D RID: 13
			WRITE_WATCH = 2097152U,
			// Token: 0x0400000E RID: 14
			PHYSICAL = 4194304U,
			// Token: 0x0400000F RID: 15
			TOP_DOWN = 1048576U,
			// Token: 0x04000010 RID: 16
			CREATE_USER_SHADOW = 4096U
		}

		// Token: 0x02000007 RID: 7
		[Flags]
		public enum MemoryProtection : uint
		{
			// Token: 0x04000012 RID: 18
			PAGE_NOACCESS = 1U,
			// Token: 0x04000013 RID: 19
			PAGE_READONLY = 2U,
			// Token: 0x04000014 RID: 20
			PAGE_READWRITE = 4U,
			// Token: 0x04000015 RID: 21
			PAGE_WRITECOPY = 8U,
			// Token: 0x04000016 RID: 22
			PAGE_EXECUTE = 16U,
			// Token: 0x04000017 RID: 23
			PAGE_EXECUTE_READ = 32U,
			// Token: 0x04000018 RID: 24
			PAGE_EXECUTE_READWRITE = 64U,
			// Token: 0x04000019 RID: 25
			PAGE_EXECUTE_WRITECOPY = 128U,
			// Token: 0x0400001A RID: 26
			PAGE_GUARD = 256U,
			// Token: 0x0400001B RID: 27
			PAGE_NOCACHE = 512U,
			// Token: 0x0400001C RID: 28
			PAGE_WRITECOMBINE = 1024U
		}
	}
}
