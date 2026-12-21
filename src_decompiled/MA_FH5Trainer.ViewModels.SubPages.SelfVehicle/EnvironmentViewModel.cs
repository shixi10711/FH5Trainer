using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;

public class EnvironmentViewModel : ObservableObject
{
	[ObservableProperty]
	private bool _areSunRgbUiElementsEnabled = true;

	[ObservableProperty]
	private bool _areManualTimeUiElementsEnabled = true;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreSunRgbUiElementsEnabled
	{
		get
		{
			return _areSunRgbUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areSunRgbUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreSunRgbUiElementsEnabled);
				_areSunRgbUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreSunRgbUiElementsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool AreManualTimeUiElementsEnabled
	{
		get
		{
			return _areManualTimeUiElementsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areManualTimeUiElementsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreManualTimeUiElementsEnabled);
				_areManualTimeUiElementsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreManualTimeUiElementsEnabled);
			}
		}
	}
}
