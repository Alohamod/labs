using static lab4.strategy;

namespace lab4
{
    public class Program
    {
        static void Main(string[] args)
        {
            Payment payment = new Payment(new CardPay());
            Console.WriteLine(payment.Pay(1000));
            payment.SetStrategy(new SBPPay());
            Console.WriteLine(payment.Pay(1000));




            var beginner = new schepochra_obyazanostey.beginer();
            var pro = new schepochra_obyazanostey.pro();
            var hacker = new schepochra_obyazanostey.hacker();

            beginner.Choose_next(pro);
            pro.Choose_next(hacker);

            Console.WriteLine(beginner.my_obyazanosti(2));
            Console.WriteLine(beginner.my_obyazanosti(7));
            Console.WriteLine(beginner.my_obyazanosti(9));
            Console.WriteLine(beginner.my_obyazanosti(15));




            string[] songs = {"хаски - песня для к", "2", "3" };
            var playlist = new iterator.Iterator_songs(songs);
            Console.WriteLine(playlist.Next());
            Console.WriteLine(playlist.Next());
            Console.WriteLine(playlist.Next());
            Console.WriteLine(playlist.Next());
        }
    }
}
