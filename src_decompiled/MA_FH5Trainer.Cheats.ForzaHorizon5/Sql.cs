using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using MA_FH5Trainer.Resources;
using Memory;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

public class Sql : CheatsUtilities, ICheatsBase
{
	private nuint _cDatabaseAddress;

	private nuint _ptr;

	public bool WereScansSuccessful;

	public async Task SqlExecAobScan()
	{
		WereScansSuccessful = false;
		_cDatabaseAddress = 0u;
		_ptr = 0u;
		_cDatabaseAddress = await CheatsUtilities.SmartAobScan("0F 84 ? ? ? ? 48 8B 35 ? ? ? ? 48 85 F6 74");
		checked
		{
			if (_cDatabaseAddress != 0)
			{
				nuint address = _cDatabaseAddress + 6 + 3;
				int num = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<int>(address);
				nuint address2 = _cDatabaseAddress + (nuint)num + 6 + 7;
				_ptr = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<nuint>(address2);
				WereScansSuccessful = true;
			}
			else
			{
				CheatsUtilities.ShowError("SQL", "0F 84 ? ? ? ? 48 8B 35 ? ? ? ? 48 85 F6 74");
			}
		}
	}

	private static nuint GetVirtualFunctionPtr(nuint ptr, int index)
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		nuint address = checked(instance.ReadMemory<nuint>(ptr) + (nuint)UIntPtr.Size * (nuint)index);
		return instance.ReadMemory<nuint>(address);
	}

	public async void Query(string command)
	{
		Mem memory = MA_FH5Trainer.Resources.Memory.GetInstance();
		nint procHandle = memory.MProc.Handle;
		if (_ptr == 0)
		{
			await SqlExecAobScan();
		}
		if (_ptr == 0)
		{
			CheatsUtilities.ShowError("SQL", "_ptr == 0");
			return;
		}
		nuint ptr = _ptr;
		nuint virtualFunctionPtr = GetVirtualFunctionPtr(_ptr, 9);
		if (virtualFunctionPtr == 0)
		{
			CheatsUtilities.ShowError("SQL", "callFunction <= 0");
			return;
		}
		ProcessModule mainModule = memory.MProc.Process.MainModule;
		if (mainModule == null)
		{
			CheatsUtilities.ShowError("SQL", "mainMod == null");
			return;
		}
		nuint num = checked((nuint)mainModule.BaseAddress + 4096);
		nuint num2 = Imps.VirtualAllocEx(procHandle, 0u, 4096u, 12288u, 64u);
		nuint address = Imps.VirtualAllocEx(procHandle, 0u, 4096u, 12288u, 64u);
		nuint address2 = Imps.VirtualAllocEx(procHandle, 0u, 4096u, 12288u, 64u);
		byte[] bytes = BitConverter.GetBytes(((UIntPtr)ptr).ToUInt64());
		byte[] bytes2 = BitConverter.GetBytes(((UIntPtr)address).ToUInt64());
		byte[] bytes3 = BitConverter.GetBytes(((UIntPtr)address2).ToUInt64());
		byte[] bytes4 = BitConverter.GetBytes(((UIntPtr)virtualFunctionPtr).ToUInt64());
		byte[] obj = new byte[67]
		{
			81, 82, 65, 80, 65, 81, 72, 131, 236, 40,
			72, 185, 0, 0, 0, 0, 0, 0, 0, 0,
			72, 186, 0, 0, 0, 0, 0, 0, 0, 0,
			73, 184, 0, 0, 0, 0, 0, 0, 0, 0,
			255, 21, 2, 0, 0, 0, 235, 8, 0, 0,
			0, 0, 0, 0, 0, 0, 72, 131, 196, 40,
			65, 89, 65, 88, 90, 89, 195
		};
		obj[12] = bytes[0];
		obj[13] = bytes[1];
		obj[14] = bytes[2];
		obj[15] = bytes[3];
		obj[16] = bytes[4];
		obj[17] = bytes[5];
		obj[18] = bytes[6];
		obj[19] = bytes[7];
		obj[22] = bytes2[0];
		obj[23] = bytes2[1];
		obj[24] = bytes2[2];
		obj[25] = bytes2[3];
		obj[26] = bytes2[4];
		obj[27] = bytes2[5];
		obj[28] = bytes2[6];
		obj[29] = bytes2[7];
		obj[32] = bytes3[0];
		obj[33] = bytes3[1];
		obj[34] = bytes3[2];
		obj[35] = bytes3[3];
		obj[36] = bytes3[4];
		obj[37] = bytes3[5];
		obj[38] = bytes3[6];
		obj[39] = bytes3[7];
		obj[48] = bytes4[0];
		obj[49] = bytes4[1];
		obj[50] = bytes4[2];
		obj[51] = bytes4[3];
		obj[52] = bytes4[4];
		obj[53] = bytes4[5];
		obj[54] = bytes4[6];
		obj[55] = bytes4[7];
		byte[] array = obj;
		num = checked(num - (nuint)array.Length);
		if (!memory.ChangeProtection(num, Imps.MemoryProtection.ExecuteReadWrite, out var oldProtection))
		{
			CheatsUtilities.ShowError("SQL", "memory.ChangeProtection(shellCodeAddress, Imps.MemoryProtection.ExecuteReadWrite, out var old)");
			return;
		}
		memory.WriteStringMemory(address2, command + "\0");
		memory.WriteArrayMemory(num, array);
		byte[] bytes5 = BitConverter.GetBytes(((UIntPtr)num).ToUInt64());
		byte[] write = new byte[14]
		{
			255,
			37,
			0,
			0,
			0,
			0,
			bytes5[0],
			bytes5[1],
			bytes5[2],
			bytes5[3],
			bytes5[4],
			bytes5[5],
			bytes5[6],
			bytes5[7]
		};
		memory.WriteArrayMemory(num2, write);
		nint threadId;
		nint num3 = Imports.CreateRemoteThread(procHandle, 0, 0u, num2, ptr, 0u, out threadId);
		long num4 = num3;
		if (((ulong)(num4 - -1) <= 1uL) ? true : false)
		{
			CheatsUtilities.ShowError("SQL", "thread == 0 || thread == -1");
			return;
		}
		Imports.WaitForSingleObject(num3, int.MaxValue);
		if (!memory.ChangeProtection(num, oldProtection, out oldProtection))
		{
			CheatsUtilities.ShowError("SQL", "memory.ChangeProtection(shellCodeAddress, old, out old)");
			return;
		}
		Imports.CloseHandle(num3);
		CheatsUtilities.Free(num2);
		CheatsUtilities.Free(address2);
		CheatsUtilities.Free(address);
	}

	public void Cleanup()
	{
	}

	public void Reset()
	{
		WereScansSuccessful = false;
		foreach (FieldInfo item in from f in typeof(Sql).GetFields()
			where f.FieldType == typeof(nuint)
			select f)
		{
			item.SetValue(this, UIntPtr.Zero);
		}
	}
}
