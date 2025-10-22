using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVVM_JMTV.MVVM.Models;

namespace MVVM_JMTV.MVVM.Viewsmodels
{
    internal class PersonViewsModel
    {
        public Person Person {  get; set; }
        public PersonViewsModel()
        {
            Person = new Person()
            {
                Name = "Juan",
                Age = 30,
                Married = true,
                Birthday = new DateTime(1993, 1, 1),
                Wight = 70,
                LunchTime = new TimeSpan(14, 0, 0)
            };
        }
    }
}
