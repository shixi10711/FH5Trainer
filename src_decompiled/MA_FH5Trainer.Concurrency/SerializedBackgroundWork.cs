using System;
using System.Threading;
using System.Threading.Tasks;

namespace MA_FH5Trainer.Concurrency;

internal sealed class SerializedBackgroundWork
{
	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	public async Task<T> Run<T>(Func<T> operation)
	{
		await _gate.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
		try
		{
			return await Task.Run(operation).ConfigureAwait(continueOnCapturedContext: false);
		}
		finally
		{
			_gate.Release();
		}
	}
}
