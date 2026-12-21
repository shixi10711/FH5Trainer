using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace MA_FH5Trainer.ViewModels.SubPages;

public class MultipliersViewModel : ObservableObject
{
	[ObservableProperty]
	private bool m_driftComponentsEnabled = true;

	[ObservableProperty]
	private bool m_speedComponentsEnabled = true;

	[ObservableProperty]
	private bool m_signComponentsEnabled = true;

	[ObservableProperty]
	private bool m_trapComponentsEnabled = true;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool DriftComponentsEnabled
	{
		get
		{
			return m_driftComponentsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(m_driftComponentsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.DriftComponentsEnabled);
				m_driftComponentsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.DriftComponentsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SpeedComponentsEnabled
	{
		get
		{
			return m_speedComponentsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(m_speedComponentsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SpeedComponentsEnabled);
				m_speedComponentsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SpeedComponentsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool SignComponentsEnabled
	{
		get
		{
			return m_signComponentsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(m_signComponentsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.SignComponentsEnabled);
				m_signComponentsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.SignComponentsEnabled);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public bool TrapComponentsEnabled
	{
		get
		{
			return m_trapComponentsEnabled;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(m_trapComponentsEnabled, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.TrapComponentsEnabled);
				m_trapComponentsEnabled = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.TrapComponentsEnabled);
			}
		}
	}
}
