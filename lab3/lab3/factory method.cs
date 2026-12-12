using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class factory_method
    {

        public interface IDelivery
        {
            string Delivery();
        }

        public class WalkDel : IDelivery
        {
            public string Delivery()
            {
                return "Walk del pizza";
            }
        }


        public class CarkDel : IDelivery
        {
            public string Delivery()
            {
                return "Car del pizza";
            }



        }
        public abstract class DelFactory
        {
            public abstract IDelivery GetDelivery();

            public void Delivery()
            {
                IDelivery delivery = GetDelivery();
                Console.Write(delivery.Delivery());
            }

        }
        public class WalkFactory : DelFactory
        {
            public override IDelivery GetDelivery()
            {
                return new WalkDel();
            }
        }

        public class CarFactory : DelFactory
        {
            public override IDelivery GetDelivery()
            {
                return new CarkDel();
            }
        }


    }
}
