using MauiApp1.ViewModels;

namespace MauiApp1.Views;

public partial class DadoView : ContentPage
{
	public DadoView()
	{
		InitializeComponent();
		this.BindingContext = new DadoViewModel();
	}
}