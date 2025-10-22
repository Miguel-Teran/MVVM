using MVVM_JMTV.MVVM.Viewsmodels;

namespace MVVM_JMTV.MVVM.Views;

public partial class ComandoView : ContentPage
{
	public ComandoView()
	{
		InitializeComponent();
		BindingContext = new ComandosViewModels();
	}
}