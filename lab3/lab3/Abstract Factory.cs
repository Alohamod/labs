using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class Abstract_Factory
    {
        public interface IMouse
        {
            public string CreateMouse();
        }
        public interface IKeyBoard
        {
            public string CreateKeyBoard();
        }

        public class GamingMouse : IMouse
        {

            public string CreateMouse()
            {
                return "создана гейминг маусе";
            }
        }

        public class OfficeMouse : IMouse
        {
            public string CreateMouse()
            {
                return "создана офис мышь";
            }
        }
        public class GamingKeyboard : IKeyBoard
        {

            public string CreateKeyBoard()
            {
                return "создана гейминг клава";
            }
        }
        public class OfficeKeyboard : IKeyBoard
        {
            public string CreateKeyBoard()
            {
                return "создана офис клава";
            }
        }


        public abstract class Abstract_Factory_device // можно было и интерфейс тогда

        {
            public abstract IMouse CreateMouse();
            public abstract IKeyBoard CreateKeyboard();

        }


        public class Gaming_factory_device : Abstract_Factory_device
        {
            public override IMouse CreateMouse()
            {
                return new GamingMouse();
            }
            public override IKeyBoard CreateKeyboard()
            {
                return new GamingKeyboard();
            }
        }

        public class Office_factory_device : Abstract_Factory_device
        {
            public override IMouse CreateMouse()
            {
                return new OfficeMouse();
            }
            public override IKeyBoard CreateKeyboard()
            {
                return new OfficeKeyboard();
            }
        }



    }
}
