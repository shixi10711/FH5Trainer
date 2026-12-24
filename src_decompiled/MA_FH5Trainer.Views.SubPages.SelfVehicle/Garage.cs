using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MA_FH5Trainer.ViewModels.Pages;

namespace MA_FH5Trainer.Views.SubPages.SelfVehicle;

public class Garage : Page, IComponentConnector
{
	internal ComboBox ClearGarageMode;

	private bool _contentLoaded;

	public AutoshowViewModel ViewModel { get; }

	public Garage()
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
			Uri resourceLocator = new Uri("/MA_FH5Trainer;V0.1.4.0;component/views/subpages/selfvehicle/garage.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "8.0.32.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		if (connectionId == 1)
		{
			ClearGarageMode = (ComboBox)target;
		}
		else
		{
			_contentLoaded = true;
		}
	}
}
