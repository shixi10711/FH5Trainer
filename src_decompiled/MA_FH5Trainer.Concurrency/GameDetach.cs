using System;

namespace MA_FH5Trainer.Concurrency;

internal static class GameDetach
{
	public static bool Run(Func<bool> restore, Action revoke, Action close)
	{
		try
		{
			return restore();
		}
		finally
		{
			try
			{
				revoke();
			}
			finally
			{
				close();
			}
		}
	}
}
