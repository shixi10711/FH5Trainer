using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.Views.Windows;

namespace MA_FH5Trainer.ViewModels.Pages;

public class AutoshowViewModel : ObservableObject
{
	[ObservableProperty]
	private bool _uiElementsEnabled = true;

	[ObservableProperty]
	private bool _allCarsEnabled;

	[ObservableProperty]
	private bool _rareCarsEnabled;

	[ObservableProperty]
	private bool _freeCarsEnabled;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand<object>? executeSqlCommand;

	private static Sql SqlFh5 => MA_FH5Trainer.Resources.Cheats.GetClass<Sql>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool UiElementsEnabled
	{
		get
		{
			return _uiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_uiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.UiElementsEnabled);
				_uiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.UiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AllCarsEnabled
	{
		get
		{
			return _allCarsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_allCarsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AllCarsEnabled);
				_allCarsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AllCarsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RareCarsEnabled
	{
		get
		{
			return _rareCarsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_rareCarsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RareCarsEnabled);
				_rareCarsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RareCarsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool FreeCarsEnabled
	{
		get
		{
			return _freeCarsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_freeCarsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FreeCarsEnabled);
				_freeCarsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FreeCarsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<object> ExecuteSqlCommand => executeSqlCommand ?? (executeSqlCommand = new AsyncRelayCommand<object>(ExecuteSql));

	[RelayCommand]
	private async Task ExecuteSql(object parameter)
	{
		if (MainWindow.Instance != null && parameter is string command && MainWindow.Instance.ViewModel.Attached)
		{
			UiElementsEnabled = false;
			await Query(command);
			UiElementsEnabled = true;
		}
	}

	private static async Task Query(string command)
	{
		string command2 = command;
		if (!SqlFh5.WereScansSuccessful)
		{
			await SqlFh5.SqlExecAobScan();
		}
		if (SqlFh5.WereScansSuccessful)
		{
			await Task.Run(delegate
			{
				SqlFh5.Query(command2);
			});
		}
	}
}
