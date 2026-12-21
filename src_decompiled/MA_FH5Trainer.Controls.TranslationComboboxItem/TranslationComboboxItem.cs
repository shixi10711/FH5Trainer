using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace MA_FH5Trainer.Controls.TranslationComboboxItem;

public class TranslationComboboxItem : ComboBoxItem
{
	public static readonly DependencyProperty TranslatorsProperty;

	[Bindable(true)]
	[Category("MA_FH5Trainer")]
	public string Translators
	{
		get
		{
			return (string)GetValue(TranslatorsProperty);
		}
		set
		{
			SetValue(TranslatorsProperty, value);
		}
	}

	static TranslationComboboxItem()
	{
		TranslatorsProperty = DependencyProperty.Register("Translators", typeof(string), typeof(TranslationComboboxItem), new PropertyMetadata((object)null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslationComboboxItem), new FrameworkPropertyMetadata(typeof(TranslationComboboxItem)));
	}
}
