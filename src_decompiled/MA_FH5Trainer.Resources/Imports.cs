using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using SocksAuth;

namespace MA_FH5Trainer.Resources;

public static class Imports
{
	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "8.0.15.405")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static bool CloseHandle(nint handle)
	{
		Marshal.SetLastSystemError(0);
		int num = __PInvoke(handle);
		int lastSystemError = Marshal.GetLastSystemError();
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
		[DllImport("kernel32", EntryPoint = "CloseHandle", ExactSpelling = true)]
		static extern int __PInvoke(nint __handle_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "8.0.15.405")]
	[SkipLocalsInit]
	public static int WaitForSingleObject(nint handle, int milliseconds)
	{
		Marshal.SetLastSystemError(0);
		int result = __PInvoke(handle, milliseconds);
		Marshal.SetLastPInvokeError(Marshal.GetLastSystemError());
		return result;
		[DllImport("kernel32", EntryPoint = "WaitForSingleObject", ExactSpelling = true)]
		static extern int __PInvoke(nint __handle_native, int __milliseconds_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "8.0.15.405")]
	[SkipLocalsInit]
	private unsafe static nint NativeCreateRemoteThread(nint hProcess, nint lpThreadAttributes, uint dwStackSize, nuint lpStartAddress, nuint lpParameter, uint dwCreationFlags, out nint lpThreadId)
	{
		Unsafe.SkipInit<nint>(out lpThreadId);
		nint result;
		int lastSystemError;
		fixed (nint* _lpThreadId_native = &lpThreadId)
		{
			Marshal.SetLastSystemError(0);
			result = __PInvoke(hProcess, lpThreadAttributes, dwStackSize, lpStartAddress, lpParameter, dwCreationFlags, _lpThreadId_native);
			lastSystemError = Marshal.GetLastSystemError();
		}
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
		[DllImport("kernel32", EntryPoint = "CreateRemoteThread", ExactSpelling = true)]
		static extern unsafe nint __PInvoke(nint __hProcess_native, nint __lpThreadAttributes_native, uint __dwStackSize_native, nuint __lpStartAddress_native, nuint __lpParameter_native, uint __dwCreationFlags_native, nint* __lpThreadId_native);
	}

	public static nint CreateRemoteThread(nint hProcess, nint attributes, uint stackSize, nuint start, nuint parameter, uint flags, out nint threadId)
	{
		return NativeCreateRemoteThread(hProcess, attributes, stackSize, start, parameter, flags, out threadId);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "8.0.15.405")]
	[SkipLocalsInit]
	[return: MarshalAs(UnmanagedType.Bool)]
	public unsafe static bool GetExitCodeThread(nint thread, out uint code)
	{
		Unsafe.SkipInit<uint>(out code);
		int num;
		int lastSystemError;
		fixed (uint* _code_native = &code)
		{
			Marshal.SetLastSystemError(0);
			num = __PInvoke(thread, _code_native);
			lastSystemError = Marshal.GetLastSystemError();
		}
		bool result = num != 0;
		Marshal.SetLastPInvokeError(lastSystemError);
		return result;
		[DllImport("kernel32", EntryPoint = "GetExitCodeThread", ExactSpelling = true)]
		static extern unsafe int __PInvoke(nint __thread_native, uint* __code_native);
	}

	[GeneratedCode("Microsoft.Interop.LibraryImportGenerator", "8.0.15.405")]
	[SkipLocalsInit]
	public unsafe static nint GetModuleHandle(string lpModuleName)
	{
		nint result;
		fixed (char* ptr = &Utf16StringMarshaller.GetPinnableReference(lpModuleName))
		{
			void* _lpModuleName_native = ptr;
			result = __PInvoke((ushort*)_lpModuleName_native);
		}
		return result;
		[DllImport("kernel32.dll", EntryPoint = "GetModuleHandleW", ExactSpelling = true)]
		static extern unsafe nint __PInvoke(ushort* __lpModuleName_native);
	}

	[DllImport("kernel32.dll")]
	public static extern nuint GetProcAddress(nint hModule, string procName);
}
