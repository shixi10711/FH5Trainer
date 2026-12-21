using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using MA_FH5Trainer.ViewModels.Windows;
using MA_FH5Trainer.Views.Windows;

namespace MA_FH5Trainer.Views;

internal sealed class GameConnectionGuard : Border
{
	public GameConnectionGuard(FrameworkElement content, MainWindowViewModel main)
	{
		Grid grid = (Grid)(Child = new Grid());
		Border border = new Border
		{
			Child = content
		};
		border.SetBinding(UIElement.IsEnabledProperty, new Binding("Attached")
		{
			Source = main
		});
		grid.Children.Add(border);
		Border border2 = new Border
		{
			Background = Brushes.Transparent,
			Cursor = Cursors.No,
			ToolTip = "请先打开游戏"
		};
		Style style = new Style(typeof(Border))
		{
			Setters = { (SetterBase)new Setter(UIElement.VisibilityProperty, Visibility.Collapsed) }
		};
		DataTrigger dataTrigger = new DataTrigger
		{
			Binding = new Binding("Attached")
			{
				Source = main
			},
			Value = false
		};
		dataTrigger.Setters.Add(new Setter(UIElement.VisibilityProperty, Visibility.Visible));
		style.Triggers.Add(dataTrigger);
		border2.Style = style;
		border2.PreviewMouseDown += delegate(object _, MouseButtonEventArgs e)
		{
			if (e.ChangedButton == MouseButton.Left)
			{
				e.Handled = true;
				MainWindow.Instance?.NotifyGameRequired();
			}
		};
		grid.Children.Add(border2);
	}
}
