using MVVM_JMTV.MVVM.Viewsmodels;

namespace MVVM_JMTV.MVVM.Views;

public partial class PersonView : ContentPage
{
	public PersonView()
	{
		InitializeComponent();

		BindingContext = new PersonViewsModel();
	}
}