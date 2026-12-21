using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace MA_FH5Trainer.ViewModels.SubPages.SelfVehicle;

public class PhotoModeViewModel : ObservableObject
{
	[ObservableProperty]
	private bool _areScanPromptLimiterUiElementsVisible = true;

	[ObservableProperty]
	private bool _areScanningLimiterUiElementsVisible;

	[ObservableProperty]
	private bool _areModifierUiElementsVisible;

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
	public bool AreModifierUiElementsVisible
	{
		get
		{
			return _areModifierUiElementsVisible;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(_areModifierUiElementsVisible, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.AreModifierUiElementsVisible);
				_areModifierUiElementsVisible = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.AreModifierUiElementsVisible);
			}
		}
	}
}
