using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using MA_FH5Trainer.Models;

namespace MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;

public class CameraViewModel : ObservableObject
{
	[ObservableProperty]
	private bool _areScanPromptLimiterUiElementsVisible = true;

	[ObservableProperty]
	private bool _areScanningLimiterUiElementsVisible;

	[ObservableProperty]
	private bool _areLimiterUiElementsVisible;

	[ObservableProperty]
	private bool _areCameraHookUiElementsEnabled;

	[ObservableProperty]
	private bool _areCameraOffsetUiElementsEnabled;

	[ObservableProperty]
	private bool _fovEnabled;

	[ObservableProperty]
	private bool _offsetEnabled;

	public bool IsFh5 => GameVerPlat.GetInstance().Type == GameVerPlat.GameType.Fh5;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreScanPromptLimiterUiElementsVisible
	{
		get
		{
			return _areScanPromptLimiterUiElementsVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areScanPromptLimiterUiElementsVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreScanPromptLimiterUiElementsVisible);
				_areScanPromptLimiterUiElementsVisible = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreScanPromptLimiterUiElementsVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreScanningLimiterUiElementsVisible
	{
		get
		{
			return _areScanningLimiterUiElementsVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areScanningLimiterUiElementsVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreScanningLimiterUiElementsVisible);
				_areScanningLimiterUiElementsVisible = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreScanningLimiterUiElementsVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreLimiterUiElementsVisible
	{
		get
		{
			return _areLimiterUiElementsVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areLimiterUiElementsVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreLimiterUiElementsVisible);
				_areLimiterUiElementsVisible = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreLimiterUiElementsVisible);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreCameraHookUiElementsEnabled
	{
		get
		{
			return _areCameraHookUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areCameraHookUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreCameraHookUiElementsEnabled);
				_areCameraHookUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreCameraHookUiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreCameraOffsetUiElementsEnabled
	{
		get
		{
			return _areCameraOffsetUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areCameraOffsetUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreCameraOffsetUiElementsEnabled);
				_areCameraOffsetUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreCameraOffsetUiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool FovEnabled
	{
		get
		{
			return _fovEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_fovEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.FovEnabled);
				_fovEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.FovEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool OffsetEnabled
	{
		get
		{
			return _offsetEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_offsetEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.OffsetEnabled);
				_offsetEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.OffsetEnabled);
			}
		}
	}
}
