using MVVM_JMTV.MVVM.Viewsmodels;

namespace MVVM_JMTV.MVVM.Views;

public partial class GenteView : ContentPage
{
	public GenteView()
	{
		InitializeComponent();

		BindingContext = new GenteViewModel();
	}
}