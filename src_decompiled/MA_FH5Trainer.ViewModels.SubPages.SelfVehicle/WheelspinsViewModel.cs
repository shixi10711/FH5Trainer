using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;

namespace MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;

public class WheelspinsViewModel : ObservableObject
{
	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand<object>? wheelspinsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand<object>? superWheelspinsCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<object> WheelspinsCommand => wheelspinsCommand ?? (wheelspinsCommand = new AsyncRelayCommand<object>(Wheelspins));

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<object> SuperWheelspinsCommand => superWheelspinsCommand ?? (superWheelspinsCommand = new AsyncRelayCommand<object>(SuperWheelspins));

	[RelayCommand]
	private async Task Wheelspins(object param)
	{
		float value = (float)(double)param;
		await MA_FH5Trainer.Resources.Cheats.GetClass<UnlocksCheats>().CheatWheelspins(value);
	}

	[RelayCommand]
	private async Task SuperWheelspins(object param)
	{
		float value = (float)(double)param;
		await MA_FH5Trainer.Resources.Cheats.GetClass<UnlocksCheats>().CheatSuperWheelspins(value);
	}
}
