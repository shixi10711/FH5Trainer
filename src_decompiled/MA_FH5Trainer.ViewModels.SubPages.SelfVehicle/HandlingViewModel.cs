using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;

public class HandlingViewModel : ObservableObject
{
	[ObservableProperty]
	private bool _areUiElementsEnabled = true;

	[ObservableProperty]
	private double _accelValue;

	[ObservableProperty]
	private double _gravityValue;

	[ObservableProperty]
	private bool _isAccelEnabled;

	[ObservableProperty]
	private bool _isGravityEnabled;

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
	public double AccelValue
	{
		get
		{
			return _accelValue;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_accelValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AccelValue);
				_accelValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AccelValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public double GravityValue
	{
		get
		{
			return _gravityValue;
		}
		set
		{
			if (!EqualityComparer<double>.Default.Equals(_gravityValue, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.GravityValue);
				_gravityValue = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.GravityValue);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsAccelEnabled
	{
		get
		{
			return _isAccelEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isAccelEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsAccelEnabled);
				_isAccelEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsAccelEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsGravityEnabled
	{
		get
		{
			return _isGravityEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_isGravityEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsGravityEnabled);
				_isGravityEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsGravityEnabled);
			}
		}
	}
}
