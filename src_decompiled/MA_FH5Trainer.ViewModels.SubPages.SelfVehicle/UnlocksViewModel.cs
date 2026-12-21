using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using CommunityToolkit.Mvvm.Input;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.Views.Windows;

namespace MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;

public class UnlocksViewModel : ObservableObject
{
	[ObservableProperty]
	private bool _areUiElementsEnabled = true;

	[ObservableProperty]
	private bool _wasComboBoxLoaded;

	[ObservableProperty]
	private bool _isXpEnabled;

	[ObservableProperty]
	private bool _isCreditsEnabled;

	[ObservableProperty]
	private bool _isSkillPointsEnabled;

	[ObservableProperty]
	private bool _isWheelspinsEnabled;

	[ObservableProperty]
	private bool _isAccoladesEnabled;

	[ObservableProperty]
	private bool _isKudosEnabled;

	[ObservableProperty]
	private bool _isForzathonEnabled;

	[ObservableProperty]
	private bool _isSeriesEnabled;

	[ObservableProperty]
	private bool _isSeasonalEnabled;

	[ObservableProperty]
	private int _xpValue;

	[ObservableProperty]
	private int _creditsValue;

	[ObservableProperty]
	private int _skillPointsValue;

	[ObservableProperty]
	private int _wheelspinsValue;

	[ObservableProperty]
	private int _accoladesValue;

	[ObservableProperty]
	private int _kudosValue;

	[ObservableProperty]
	private int _forzathonValue;

	[ObservableProperty]
	private int _seriesValue;

	[ObservableProperty]
	private int _seasonalValue;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	private AsyncRelayCommand<object>? instantAddCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreUiElementsEnabled
	{
		get
		{
			return _areUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreUiElementsEnabled);
				_areUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreUiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool WasComboBoxLoaded
	{
		get
		{
			return _wasComboBoxLoaded;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_wasComboBoxLoaded, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WasComboBoxLoaded);
				_wasComboBoxLoaded = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WasComboBoxLoaded);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsXpEnabled
	{
		get
		{
			return _isXpEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isXpEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsXpEnabled);
				_isXpEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsXpEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsCreditsEnabled
	{
		get
		{
			return _isCreditsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isCreditsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsCreditsEnabled);
				_isCreditsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsCreditsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsSkillPointsEnabled
	{
		get
		{
			return _isSkillPointsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isSkillPointsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSkillPointsEnabled);
				_isSkillPointsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSkillPointsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsWheelspinsEnabled
	{
		get
		{
			return _isWheelspinsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isWheelspinsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsWheelspinsEnabled);
				_isWheelspinsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsWheelspinsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAccoladesEnabled
	{
		get
		{
			return _isAccoladesEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAccoladesEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAccoladesEnabled);
				_isAccoladesEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAccoladesEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsKudosEnabled
	{
		get
		{
			return _isKudosEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isKudosEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsKudosEnabled);
				_isKudosEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsKudosEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsForzathonEnabled
	{
		get
		{
			return _isForzathonEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isForzathonEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsForzathonEnabled);
				_isForzathonEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsForzathonEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsSeriesEnabled
	{
		get
		{
			return _isSeriesEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isSeriesEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSeriesEnabled);
				_isSeriesEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSeriesEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsSeasonalEnabled
	{
		get
		{
			return _isSeasonalEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isSeasonalEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSeasonalEnabled);
				_isSeasonalEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSeasonalEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int XpValue
	{
		get
		{
			return _xpValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_xpValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.XpValue);
				_xpValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.XpValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int CreditsValue
	{
		get
		{
			return _creditsValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_creditsValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.CreditsValue);
				_creditsValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.CreditsValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int SkillPointsValue
	{
		get
		{
			return _skillPointsValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_skillPointsValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkillPointsValue);
				_skillPointsValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkillPointsValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int WheelspinsValue
	{
		get
		{
			return _wheelspinsValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_wheelspinsValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.WheelspinsValue);
				_wheelspinsValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.WheelspinsValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int AccoladesValue
	{
		get
		{
			return _accoladesValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_accoladesValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AccoladesValue);
				_accoladesValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AccoladesValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int KudosValue
	{
		get
		{
			return _kudosValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_kudosValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.KudosValue);
				_kudosValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.KudosValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int ForzathonValue
	{
		get
		{
			return _forzathonValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_forzathonValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ForzathonValue);
				_forzathonValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ForzathonValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int SeriesValue
	{
		get
		{
			return _seriesValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_seriesValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SeriesValue);
				_seriesValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SeriesValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int SeasonalValue
	{
		get
		{
			return _seasonalValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_seasonalValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SeasonalValue);
				_seasonalValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SeasonalValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand<object> InstantAddCommand => instantAddCommand ?? (instantAddCommand = new AsyncRelayCommand<object>(InstantAdd));

	[RelayCommand]
	private async Task InstantAdd(object param)
	{
		if (App.IsUiSmoke)
		{
			return;
		}
		MainWindow main = MainWindow.Instance;
		if (main == null || !main.ViewModel.Attached)
		{
			main?.NotifyGameRequired();
			return;
		}
		((Tuple<object, object>)param).Deconstruct(out var item, out var item2);
		object obj = item;
		object obj2 = item2;
		float value = (float)(double)obj;
		UnlocksCheats unl = MA_FH5Trainer.Resources.Cheats.GetClass<UnlocksCheats>();
		UnlocksCheats.EPerkType type = (int)obj2 switch
		{
			0 => UnlocksCheats.EPerkType.Credits, 
			1 => UnlocksCheats.EPerkType.XP, 
			2 => UnlocksCheats.EPerkType.FP, 
			_ => UnlocksCheats.EPerkType.Unknown, 
		};
		main.ReportOperationStatus("正在添加资源…", "resources.instant-add.status");
		try
		{
			await unl.CheatPerkPrize(value, type);
			main.ReportOperationStatus(unl.InstantAddStatus, "resources.instant-add.status");
		}
		catch (Exception ex)
		{
			StartupDiagnostics.Failure("resources.instant-add.failed", ex);
			main.ReportOperationStatus("添加未完成：" + ex.Message, "resources.instant-add.status");
		}
	}
}
