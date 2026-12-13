using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5
{
    public class proxy //как будто можно тут более сложную реализацию сделать на права доступа или нужное расширение хз может фотки по jpeg и др. но я понял честно
    {
        public interface ICarMehanic
        {
            string FixCar();
        }
        public class Mechanic_Proxy: ICarMehanic
        {
            private bool _universyti;
            private Mechanic _mechanic = new Mechanic();
            public Mechanic_Proxy(bool universyti)
            {
                _universyti = universyti;
            }
            public string FixCar()
            {
                if (_universyti)
                {
                    return _mechanic.FixCar();
                }
                else
                {
                    return "без образования не берем";
                }
            }
        }
        public class Mechanic : ICarMehanic
        {
            public string FixCar()
            {
                return "машина фикс";
            }
        }

    }
}
