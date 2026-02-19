using System.Windows.Input;

namespace ButtonIssue;

public partial class MainPage : ContentPage
{
	public ICommand TapCommand { get; } = new Command(() =>
	{
		// intentionally empty - crash happens before any tap
	});

	public MainPage()
	{
		BindingContext = this;
		InitializeComponent();
	}
}
