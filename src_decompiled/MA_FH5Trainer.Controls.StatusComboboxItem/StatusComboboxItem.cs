using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace MA_FH5Trainer.Controls.StatusComboboxItem;

public class StatusComboboxItem : ComboBoxItem
{
	public static readonly DependencyProperty IsOnProperty;

	[Bindable(true)]
	[Category("MA_FH5Trainer")]
	public bool IsOn
	{
		get
		{
			return (bool)GetValue(IsOnProperty);
		}
		set
		{
			SetValue(IsOnProperty, value);
		}
	}

	static StatusComboboxItem()
	{
		IsOnProperty = DependencyProperty.Register("IsOn", typeof(bool), typeof(StatusComboboxItem), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(StatusComboboxItem), new FrameworkPropertyMetadata(typeof(StatusComboboxItem)));
	}
}
