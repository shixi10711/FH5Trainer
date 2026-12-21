using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using MA_FH5Trainer.Models;

namespace MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;

public class MiscViewModel : ObservableObject
{
	[ObservableProperty]
	private bool _spooferUiElementsEnabled = true;

	[ObservableProperty]
	private bool _mainUiElementsEnabled = true;

	[ObservableProperty]
	private bool _spinPrizeScaleEnabled;

	[ObservableProperty]
	private bool _spinSellFactorEnabled;

	[ObservableProperty]
	private bool _skillScoreMultiplierEnabled;

	[ObservableProperty]
	private bool _driftScoreMultiplierEnabled;

	[ObservableProperty]
	private bool _skillTreeWideEditEnabled;

	[ObservableProperty]
	private bool _skillTreeCostEnabled;

	[ObservableProperty]
	private bool _missionTimeScaleEnabled;

	[ObservableProperty]
	private bool _trailblazerTimeScaleEnabled;

	[ObservableProperty]
	private bool _speedZoneMultiplierEnabled;

	[ObservableProperty]
	private float _spinPrizeScaleValue;

	[ObservableProperty]
	private bool _raceTimeScaleEnabled;

	[ObservableProperty]
	private bool _dangerSignMultiplierEnabled;

	[ObservableProperty]
	private bool _speedTrapMultiplierEnabled;

	[ObservableProperty]
	private bool _droneModeHeightEnabled;

	[ObservableProperty]
	private int _spinSellFactorValue = 999;

	[ObservableProperty]
	private int _skillScoreMultiplierValue = 10;

	[ObservableProperty]
	private float _driftScoreMultiplierValue = 5f;

	[ObservableProperty]
	private float _skillTreeWideEditValue = 10000f;

	[ObservableProperty]
	private int _skillTreeCostValue;

	[ObservableProperty]
	private float _missionTimeScaleValue = 0.5f;

	[ObservableProperty]
	private float _trailblazerTimeScaleValue = 0.5f;

	[ObservableProperty]
	private float _speedZoneMultiplierValue = 5f;

	[ObservableProperty]
	private float _raceTimeScaleValue = 0.5f;

	[ObservableProperty]
	private float _dangerSignMultiplierValue = 5f;

	[ObservableProperty]
	private float _speedTrapMultiplierValue = 5f;

	[ObservableProperty]
	private float _droneModeHeightValue = 5f;

	public bool IsFh5 => GameVerPlat.GetInstance().Type == GameVerPlat.GameType.Fh5;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SpooferUiElementsEnabled
	{
		get
		{
			return _spooferUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_spooferUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpooferUiElementsEnabled);
				_spooferUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpooferUiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool MainUiElementsEnabled
	{
		get
		{
			return _mainUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_mainUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MainUiElementsEnabled);
				_mainUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MainUiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SpinPrizeScaleEnabled
	{
		get
		{
			return _spinPrizeScaleEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_spinPrizeScaleEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpinPrizeScaleEnabled);
				_spinPrizeScaleEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpinPrizeScaleEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SpinSellFactorEnabled
	{
		get
		{
			return _spinSellFactorEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_spinSellFactorEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpinSellFactorEnabled);
				_spinSellFactorEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpinSellFactorEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SkillScoreMultiplierEnabled
	{
		get
		{
			return _skillScoreMultiplierEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_skillScoreMultiplierEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkillScoreMultiplierEnabled);
				_skillScoreMultiplierEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkillScoreMultiplierEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool DriftScoreMultiplierEnabled
	{
		get
		{
			return _driftScoreMultiplierEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_driftScoreMultiplierEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DriftScoreMultiplierEnabled);
				_driftScoreMultiplierEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DriftScoreMultiplierEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SkillTreeWideEditEnabled
	{
		get
		{
			return _skillTreeWideEditEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_skillTreeWideEditEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkillTreeWideEditEnabled);
				_skillTreeWideEditEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkillTreeWideEditEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SkillTreeCostEnabled
	{
		get
		{
			return _skillTreeCostEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_skillTreeCostEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkillTreeCostEnabled);
				_skillTreeCostEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkillTreeCostEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool MissionTimeScaleEnabled
	{
		get
		{
			return _missionTimeScaleEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_missionTimeScaleEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MissionTimeScaleEnabled);
				_missionTimeScaleEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MissionTimeScaleEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool TrailblazerTimeScaleEnabled
	{
		get
		{
			return _trailblazerTimeScaleEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_trailblazerTimeScaleEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TrailblazerTimeScaleEnabled);
				_trailblazerTimeScaleEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TrailblazerTimeScaleEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SpeedZoneMultiplierEnabled
	{
		get
		{
			return _speedZoneMultiplierEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_speedZoneMultiplierEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpeedZoneMultiplierEnabled);
				_speedZoneMultiplierEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpeedZoneMultiplierEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float SpinPrizeScaleValue
	{
		get
		{
			return _spinPrizeScaleValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_spinPrizeScaleValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpinPrizeScaleValue);
				_spinPrizeScaleValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpinPrizeScaleValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool RaceTimeScaleEnabled
	{
		get
		{
			return _raceTimeScaleEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_raceTimeScaleEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceTimeScaleEnabled);
				_raceTimeScaleEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceTimeScaleEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool DangerSignMultiplierEnabled
	{
		get
		{
			return _dangerSignMultiplierEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_dangerSignMultiplierEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DangerSignMultiplierEnabled);
				_dangerSignMultiplierEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DangerSignMultiplierEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SpeedTrapMultiplierEnabled
	{
		get
		{
			return _speedTrapMultiplierEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_speedTrapMultiplierEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpeedTrapMultiplierEnabled);
				_speedTrapMultiplierEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpeedTrapMultiplierEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool DroneModeHeightEnabled
	{
		get
		{
			return _droneModeHeightEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_droneModeHeightEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DroneModeHeightEnabled);
				_droneModeHeightEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DroneModeHeightEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int SpinSellFactorValue
	{
		get
		{
			return _spinSellFactorValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_spinSellFactorValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpinSellFactorValue);
				_spinSellFactorValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpinSellFactorValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int SkillScoreMultiplierValue
	{
		get
		{
			return _skillScoreMultiplierValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_skillScoreMultiplierValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkillScoreMultiplierValue);
				_skillScoreMultiplierValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkillScoreMultiplierValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float DriftScoreMultiplierValue
	{
		get
		{
			return _driftScoreMultiplierValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_driftScoreMultiplierValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DriftScoreMultiplierValue);
				_driftScoreMultiplierValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DriftScoreMultiplierValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float SkillTreeWideEditValue
	{
		get
		{
			return _skillTreeWideEditValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_skillTreeWideEditValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkillTreeWideEditValue);
				_skillTreeWideEditValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkillTreeWideEditValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int SkillTreeCostValue
	{
		get
		{
			return _skillTreeCostValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_skillTreeCostValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SkillTreeCostValue);
				_skillTreeCostValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SkillTreeCostValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float MissionTimeScaleValue
	{
		get
		{
			return _missionTimeScaleValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_missionTimeScaleValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MissionTimeScaleValue);
				_missionTimeScaleValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MissionTimeScaleValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float TrailblazerTimeScaleValue
	{
		get
		{
			return _trailblazerTimeScaleValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_trailblazerTimeScaleValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TrailblazerTimeScaleValue);
				_trailblazerTimeScaleValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TrailblazerTimeScaleValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float SpeedZoneMultiplierValue
	{
		get
		{
			return _speedZoneMultiplierValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_speedZoneMultiplierValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpeedZoneMultiplierValue);
				_speedZoneMultiplierValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpeedZoneMultiplierValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float RaceTimeScaleValue
	{
		get
		{
			return _raceTimeScaleValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_raceTimeScaleValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.RaceTimeScaleValue);
				_raceTimeScaleValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.RaceTimeScaleValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float DangerSignMultiplierValue
	{
		get
		{
			return _dangerSignMultiplierValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_dangerSignMultiplierValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DangerSignMultiplierValue);
				_dangerSignMultiplierValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DangerSignMultiplierValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float SpeedTrapMultiplierValue
	{
		get
		{
			return _speedTrapMultiplierValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_speedTrapMultiplierValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpeedTrapMultiplierValue);
				_speedTrapMultiplierValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpeedTrapMultiplierValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float DroneModeHeightValue
	{
		get
		{
			return _droneModeHeightValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_droneModeHeightValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DroneModeHeightValue);
				_droneModeHeightValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DroneModeHeightValue);
			}
		}
	}
}
