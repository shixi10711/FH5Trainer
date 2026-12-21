using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using MA_FH5Trainer.Models;

namespace MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;

public class CustomizationViewModel : ObservableObject
{
	[ObservableProperty]
	private bool _areMainUiElementsEnabled = true;

	[ObservableProperty]
	private bool _areHeadlightUiElementsEnabled;

	[ObservableProperty]
	private bool _areBackfireUiElementsEnabled;

	[ObservableProperty]
	private bool _dirtEnabled;

	[ObservableProperty]
	private float _dirtValue;

	[ObservableProperty]
	private bool _mudEnabled;

	[ObservableProperty]
	private float _mudValue;

	[ObservableProperty]
	private bool _glowingPaintIsOn;

	[ObservableProperty]
	private bool _glowingPaintEnabled;

	[ObservableProperty]
	private float _glowingPaintValue;

	[ObservableProperty]
	private bool _forceLodEnabled;

	[ObservableProperty]
	private int _forceLodValue;

	public bool IsFh5 => GameVerPlat.GetInstance().Type == GameVerPlat.GameType.Fh5;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreMainUiElementsEnabled
	{
		get
		{
			return _areMainUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areMainUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreMainUiElementsEnabled);
				_areMainUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreMainUiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreHeadlightUiElementsEnabled
	{
		get
		{
			return _areHeadlightUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areHeadlightUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreHeadlightUiElementsEnabled);
				_areHeadlightUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreHeadlightUiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreBackfireUiElementsEnabled
	{
		get
		{
			return _areBackfireUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areBackfireUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreBackfireUiElementsEnabled);
				_areBackfireUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreBackfireUiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool DirtEnabled
	{
		get
		{
			return _dirtEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_dirtEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DirtEnabled);
				_dirtEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DirtEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float DirtValue
	{
		get
		{
			return _dirtValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_dirtValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DirtValue);
				_dirtValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DirtValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool MudEnabled
	{
		get
		{
			return _mudEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_mudEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MudEnabled);
				_mudEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MudEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float MudValue
	{
		get
		{
			return _mudValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_mudValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.MudValue);
				_mudValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.MudValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool GlowingPaintIsOn
	{
		get
		{
			return _glowingPaintIsOn;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_glowingPaintIsOn, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GlowingPaintIsOn);
				_glowingPaintIsOn = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GlowingPaintIsOn);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool GlowingPaintEnabled
	{
		get
		{
			return _glowingPaintEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_glowingPaintEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GlowingPaintEnabled);
				_glowingPaintEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GlowingPaintEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public float GlowingPaintValue
	{
		get
		{
			return _glowingPaintValue;
		}
		set
		{
			if (!EqualityComparer<float>.Default.Equals(_glowingPaintValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GlowingPaintValue);
				_glowingPaintValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GlowingPaintValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool ForceLodEnabled
	{
		get
		{
			return _forceLodEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_forceLodEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ForceLodEnabled);
				_forceLodEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ForceLodEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public int ForceLodValue
	{
		get
		{
			return _forceLodValue;
		}
		set
		{
			if (!EqualityComparer<int>.Default.Equals(_forceLodValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.ForceLodValue);
				_forceLodValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.ForceLodValue);
			}
		}
	}
}
