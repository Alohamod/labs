using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab6
{
    public interface ISMS
    {
        void Send(string message);
    }
    public class SMS : ISMS
    {
        public void Send(string message)
        {
            Console.WriteLine(message);
        }
    }

    public class BankAccount
    {

        private string _numder;
        private decimal _balance;
        private ISMS? _notification;
        public BankAccount(string number, decimal balance = 0,
                   ISMS? notification = null)
        { 
            if (number != null)
            {
                _numder = number;  
            }
            else {
                throw new ArgumentException("Некоретный номер счет");
                    }
            if (balance>=0)
            {
                _balance = balance;
            }
            else
            {
                throw new ArgumentException("Некоретная сумма");
            }
            _notification = notification;

        }
        public void Deposit(decimal amount)
        {
            if (amount >0)
            {
                _balance += amount;
                _notification?.Send("пополнение");
            }
            else
            {
                throw new ArgumentException("Некоретная сумма пополнения");
            }
        }
        public void Withdraw(decimal amount)
        {
            if (amount <=0)
            {
                throw new ArgumentException("Некоретная сумма снятия");
                
            }
            else if (amount > _balance)
            {
                throw new InvalidOperationException("Insufficient funds");
            }

            else
            {
                _balance -= amount;
                _notification?.Send("снятие");
            }
        }
        public decimal GetBalance()
        {
            return _balance;
        }

    }
}
