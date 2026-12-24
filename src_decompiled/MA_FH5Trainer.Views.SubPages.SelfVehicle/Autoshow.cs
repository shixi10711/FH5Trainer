using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MA_FH5Trainer.ViewModels.Pages;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class Autoshow : Page, IComponentConnector
{
	internal ToggleSwitch AllCars;

	internal ToggleSwitch RareCars;

	private bool _contentLoaded;

	public AutoshowViewModel ViewModel { get; }

	public Autoshow()
	{
		ViewModel = new AutoshowViewModel();
		base.DataContext = this;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.2.0;component/views/subpages/selfvehicle/autoshow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			AllCars = (ToggleSwitch)target;
			break;
		case 2:
			RareCars = (ToggleSwitch)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
