using System.Threading.Tasks;
using MA_FH5Trainer.Resources;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

public class Bypass : CheatsUtilities, ICheatsBase
{
	public nuint CallAddress;

	private bool m_applied;

	private bool m_scanning;

	private static readonly object s_Lock = new object();

	public async Task DisableCrcChecks()
	{
		lock (s_Lock)
		{
			if (m_scanning || m_applied)
			{
				return;
			}
			m_scanning = true;
		}
		nuint num = await CheatsUtilities.SmartAobScan("4C 3B ? 0F 95 ? 0F 94");
		if (num == 0)
		{
			CheatsUtilities.ShowError("CRC", "CallAddress == 0");
			lock (s_Lock)
			{
				m_scanning = false;
				return;
			}
		}
		lock (s_Lock)
		{
			CallAddress = num;
			byte[] write = new byte[3] { 72, 57, 255 };
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteArrayMemory(CallAddress, write);
			m_scanning = false;
			m_applied = true;
		}
	}

	public void Cleanup()
	{
		lock (s_Lock)
		{
			byte[] write = new byte[3] { 76, 59, 239 };
			MA_FH5Trainer.Resources.Memory.GetInstance().WriteArrayMemory(CallAddress, write);
		}
		Reset();
	}

	public void Reset()
	{
		lock (s_Lock)
		{
			m_scanning = false;
			m_applied = false;
			CallAddress = 0u;
		}
	}
}
