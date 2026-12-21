using System;
using CommunityToolkit.Mvvm.ComponentModel;
using MA_FH5Trainer.CarPack;

namespace MA_FH5Trainer.Views;

internal sealed class CarPackRow : ObservableObject
{
	private string _distance;

	public int Pid { get; }

	public Crate Crate { get; private set; }

	public int Level => Crate.Level;

	public string Car => Crate.Car;

	public string X => Crate.X.ToString("0.0");

	public string Z => Crate.Z.ToString("0.0");

	public string Distance
	{
		get
		{
			return _distance;
		}
		private set
		{
			SetProperty(ref _distance, value, "Distance");
		}
	}

	public CarPackRow(int pid, Crate crate)
	{
		Pid = pid;
		Crate = crate;
		_distance = "—";
	}

	public void Update(Crate current, Pose? pose)
	{
		if (Crate != current)
		{
			Crate = current;
			OnPropertyChanged("Crate");
			OnPropertyChanged("Level");
			OnPropertyChanged("Car");
			OnPropertyChanged("X");
			OnPropertyChanged("Z");
		}
		Distance = ((pose == null) ? "—" : Math.Sqrt(Math.Pow(current.X - pose.X, 2.0) + Math.Pow(current.Z - pose.Z, 2.0)).ToString("0"));
	}
}
