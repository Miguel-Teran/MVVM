using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MVVM_JMTV.MVVM.Viewsmodels
{
     public class ComandosViewModels
    {
        public ICommand ClickCommand { get; }

        public ComandosViewModels() 
        {
            ClickCommand = new Command(() =>
            {
                App.Current.MainPage.DisplayAlert("title", "Mensaje", "Aceptar");
            });
        }

        private void Alert()
        {
        }
    }


}
