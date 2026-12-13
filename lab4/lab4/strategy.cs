using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public class strategy
    {
        public interface IPayStrategy
        {
            decimal Pay(decimal amount);
        }

        public class CardPay : IPayStrategy
        {
            private double koef = 1.03;
            public decimal Pay(decimal amount)
            {
                return amount * (decimal)koef;
            }
        }
        public class SBPPay : IPayStrategy
        {
            private double koef = 1.05;
            public decimal Pay(decimal amount)
            {
                return amount * (decimal) koef;
            }
        }

        public class Payment
        {
            private IPayStrategy _strategy;
            public Payment(IPayStrategy strategy)
            {
                _strategy = strategy;
            }
            public void SetStrategy(IPayStrategy strategy)
            {
                _strategy = strategy;
            }
            public decimal Pay(decimal amount)
            {
                return _strategy.Pay(amount);
            }
        }



    }
}
