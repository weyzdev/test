using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Waze
{
	// Token: 0x02000002 RID: 2
	public static class HookFixer
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002048 File Offset: 0x00000248
		public static int Fix(IntPtr handle)
		{
			HookFixer.hGame = handle;
			int num = 0;
			for (int i = 0; i < HookFixer.functions.Count; i++)
			{
				if (HookFixer.Unhook(HookFixer.functions[i].method, HookFixer.functions[i].library))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020A0 File Offset: 0x000002A0
		private static bool Unhook(string methodName, string dllName)
		{
			IntPtr procAddress = WINAPI.GetProcAddress(WINAPI.LoadLibrary(dllName), methodName);
			if (procAddress != IntPtr.Zero)
			{
				byte[] array = new byte[6];
				WINAPI.memcpy(GCHandle.Alloc(array, GCHandleType.Pinned).AddrOfPinnedObject(), procAddress, (UIntPtr)6UL);
				IntPtr intPtr;
				return WINAPI.WriteProcessMemory(HookFixer.hGame, procAddress, array, 6, out intPtr);
			}
			return false;
		}

		// Token: 0x04000001 RID: 1
		private static List<HookFixer.Function> functions = new List<HookFixer.Function>
		{
			new HookFixer.Function("LoadLibraryExW", "kernel32"),
			new HookFixer.Function("VirtualAlloc", "kernel32"),
			new HookFixer.Function("FreeLibrary", "kernel32"),
			new HookFixer.Function("LoadLibraryExA", "kernel32"),
			new HookFixer.Function("LoadLibraryW", "kernel32"),
			new HookFixer.Function("LoadLibraryA", "kernel32"),
			new HookFixer.Function("VirtualAllocEx", "kernel32"),
			new HookFixer.Function("LdrLoadDll", "ntdll"),
			new HookFixer.Function("NtOpenFile", "ntdll"),
			new HookFixer.Function("VirtualProtect", "kernel32"),
			new HookFixer.Function("CreateProcessW", "kernel32"),
			new HookFixer.Function("CreateProcessA", "kernel32"),
			new HookFixer.Function("VirtualProtectEx", "kernel32"),
			new HookFixer.Function("FreeLibrary", "KernelBase"),
			new HookFixer.Function("LoadLibraryExA", "KernelBase"),
			new HookFixer.Function("LoadLibraryExW", "KernelBase"),
			new HookFixer.Function("ResumeThread", "KernelBase")
		};

		// Token: 0x04000002 RID: 2
		private static IntPtr hGame = IntPtr.Zero;

		// Token: 0x02000005 RID: 5
		private class Function
		{
			// Token: 0x17000001 RID: 1
			// (get) Token: 0x06000015 RID: 21 RVA: 0x000028D4 File Offset: 0x00000AD4
			// (set) Token: 0x06000016 RID: 22 RVA: 0x000028DC File Offset: 0x00000ADC
			public string method { get; set; }

			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000017 RID: 23 RVA: 0x000028E5 File Offset: 0x00000AE5
			// (set) Token: 0x06000018 RID: 24 RVA: 0x000028ED File Offset: 0x00000AED
			public string library { get; set; }

			// Token: 0x06000019 RID: 25 RVA: 0x000028F6 File Offset: 0x00000AF6
			public Function(string methodName, string libraryName)
			{
				this.method = methodName;
				this.library = libraryName;
			}
		}
	}
}
