using Moq;
namespace lab6.Tests
{
    public class BankAccountTests
    {

        [Test]
        public void TestDepo()
        {
            BankAccount pers1 = new BankAccount("133", 1000);
            pers1.Deposit(500);
            Assert.That(pers1.GetBalance(), Is.EqualTo(1500m));
        }
        [Test]
        public void Testwithdraw()
        {
            BankAccount pers1 = new BankAccount("133", 1000);
            pers1.Withdraw(500);
            Assert.That(pers1.GetBalance(), Is.EqualTo(500m));
        }
        [Test]
        public void TestInvalidDepo()
        {
            BankAccount pers1 = new BankAccount("133", 1000);
            Assert.Throws<ArgumentException>(() => pers1.Deposit(-500));
        }
        [Test]
        public void TestwInvalidithdraw()
        {
            BankAccount pers1 = new BankAccount("133", 1000);
            Assert.Throws<ArgumentException>(() => pers1.Withdraw(-500));
        }

        [Test]
        public void TestInvalid_0_Depo()
        {
            BankAccount pers1 = new BankAccount("133", 1000);
            Assert.Throws<ArgumentException>(() => pers1.Deposit(0));
        }
        [Test]
        public void TestInvalid_0_withdraw()
        {
            BankAccount pers1 = new BankAccount("133", 1000);
            Assert.Throws<ArgumentException>(() => pers1.Withdraw(0));
        }
        [Test]
        public void TestInvalid_Balance_mensh_amount_withdraw()
        {
            BankAccount pers1 = new BankAccount("133", 1000);
            Assert.Throws<InvalidOperationException>(() => pers1.Withdraw(1500));
        }
        [Test]
        public void Test_invalid_balance()
        {
            Assert.Throws<ArgumentException>(() => new BankAccount("133", -500));
        }
        [Test]
        public void TestBalance()
        {
            BankAccount pers1 = new BankAccount("133", 1000);
            Assert.That(pers1.GetBalance(), Is.EqualTo(1000m));
        }

        [Test]
        public void TestSMSDepo()
        {
            Mock<ISMS> mock = new Mock<ISMS>();
            BankAccount pers1 = new BankAccount("133", 1000, mock.Object);
            pers1.Deposit(500);
            mock.Verify(sms => sms.Send("пополнение"), Times.Once());
        }
        [Test]
        public void TestSMSWhitdraw()
        {
            Mock<ISMS> mock = new Mock<ISMS>();
            BankAccount pers1 = new BankAccount("133", 1000, mock.Object);
            pers1.Withdraw(500);
            mock.Verify(sms => sms.Send("снятие"), Times.Once());
        }
        [Test]
        public void TestSMSWhitdrawInvalid()
        {
            Mock<ISMS> mock = new Mock<ISMS>();
            BankAccount pers1 = new BankAccount("133", 1000, mock.Object);
            Assert.Throws<ArgumentException>(() => pers1.Withdraw(-500));
            mock.Verify(sms => sms.Send("снятие"), Times.Never());
        }



    }
}