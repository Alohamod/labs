using static lab3.builder;

namespace lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // for singleton
            var a = singleton.Settings.Create(50, 80);
            var b = singleton.Settings.Create(20, 30);

            Console.WriteLine(a.Level_volume);
            Console.WriteLine(b.Level_volume);
            Console.WriteLine(b.Level_Brighynes);




            // for factory method
            var d = new factory_method.CarFactory();
            var s = new factory_method.WalkFactory();
            d.Delivery();
            s.Delivery();


            //for abstract factory

            var factory = new Abstract_Factory.Gaming_factory_device();

            var mouse = factory.CreateMouse();
            var keyboard = factory.CreateKeyboard();

            Console.WriteLine(mouse.CreateMouse());
            Console.WriteLine(keyboard.CreateKeyBoard());
            var factory_1 = new Abstract_Factory.Office_factory_device();

            mouse = factory_1.CreateMouse();
            keyboard = factory_1.CreateKeyboard();

            Console.WriteLine(mouse.CreateMouse());
            Console.WriteLine(keyboard.CreateKeyBoard());


            // for builder
            var builder = new GamingComputerBuilder();

            builder.BuildCPU("i5-10400f");
            builder.BuildGPU("встройска");
            builder.BuildRAM("ddr4", 16);


            Computer pc = builder.GetResult();

            Console.WriteLine(pc.CPU);
            Console.WriteLine(pc.GPU);
            Console.WriteLine(pc.RAM);
        }
    }
}
