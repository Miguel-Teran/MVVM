using MVVM_JMTV.MVVM.Views;

namespace MVVM_JMTV
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new ComandoView();
        }
    }
}
