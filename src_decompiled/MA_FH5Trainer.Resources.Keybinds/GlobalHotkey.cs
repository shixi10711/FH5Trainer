using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Json;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using MahApps.Metro.Controls;

namespace MA_FH5Trainer.Resources.Keybinds;

public class GlobalHotkey : ObservableObject
{
	private class HotkeyData
	{
		public string Modifier { get; set; }

		public string Key { get; set; }

		public string? Gamepad { get; set; }

		public HotkeyData(string modifier, string key, string? gamepad = null)
		{
			Modifier = modifier;
			Key = key;
			Gamepad = gamepad;
		}
	}

	[ObservableProperty]
	private HotKey _hotkey = new HotKey(Key.None);

	public string Name { get; }

	public Action Callback { get; }

	public Action? ReleaseCallback { get; set; }

	public ModifierKeys Modifier { get; set; }

	public Key Key { get; set; }

	/// <summary>手柄组合键（XInput，如 "LB+A"）；空串表示未绑定手柄。</summary>
	public string GamepadCombo { get; set; } = "";

	public bool IsPressed { get; set; }

	public bool CanExecute { get; set; }

	public int Interval { get; set; }

	public bool RepeatWhileHeld { get; set; } = true;


	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.2.0.0")]
	[ExcludeFromCodeCoverage]
	public HotKey Hotkey
	{
		get
		{
			return _hotkey;
		}
		[MemberNotNull("_hotkey")]
		set
		{
			if (!EqualityComparer<HotKey>.Default.Equals(_hotkey, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Hotkey);
				_hotkey = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Hotkey);
			}
		}
	}

	public GlobalHotkey(string name, ModifierKeys modifier, Key key, Action callback, int interval = 250, bool canExecute = false, bool repeatWhileHeld = true)
	{
		Name = name;
		Modifier = modifier;
		Key = key;
		Callback = callback;
		Interval = interval;
		CanExecute = canExecute;
		RepeatWhileHeld = repeatWhileHeld;
		Hotkey = new HotKey(key, modifier);
	}

	public void InvokeForPress(bool repeated)
	{
		if (CanExecute && (!repeated || RepeatWhileHeld))
		{
			Callback();
		}
	}

	public void Save()
	{
		string contents = JsonSerializer.Serialize(new HotkeyData(Modifier.ToString(), Key.ToString(), string.IsNullOrEmpty(GamepadCombo) ? null : GamepadCombo));
		string savePath = GetSavePath();
		Directory.CreateDirectory(Path.GetDirectoryName(savePath));
		File.WriteAllText(savePath, contents);
	}

	public void Load()
	{
		if (App.IsUiSmoke)
		{
			return;
		}
		string savePath = GetSavePath();
		if (!File.Exists(savePath))
		{
			return;
		}
		HotkeyData hotkeyData = JsonSerializer.Deserialize<HotkeyData>(File.ReadAllText(savePath));
		if (hotkeyData != null)
		{
			if (Enum.TryParse<ModifierKeys>(hotkeyData.Modifier, out var result))
			{
				Modifier = result;
			}
			if (Enum.TryParse<Key>(hotkeyData.Key, out var result2))
			{
				Key = result2;
			}
			GamepadCombo = GamepadHotkeys.Normalize(hotkeyData.Gamepad);
			Hotkey = new HotKey(Key, Modifier);
		}
	}

	private string GetSavePath()
	{
		return Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FH5Socks", "Hotkeys"), Name + ".json");
	}
}
