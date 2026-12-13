using static lab5.Adapter;
using static lab5.proxy;

namespace lab5
{
    public class Program
    {
        static void Main(string[] args)
        {

            ICarMehanic mechanic1 = new Mechanic_Proxy(true);
            ICarMehanic mechanic2 = new Mechanic_Proxy(false);

            Console.WriteLine(mechanic1.FixCar());
            Console.WriteLine(mechanic2.FixCar());



            Persona persona = new Persona("Roman Homets");
            IFuri furi = new Adapter_persona_to_furi(persona);
            Console.WriteLine(furi.GetFuriName());



            bridge.IWeapon sword = new bridge.Sward(10, 2);
            bridge.IWeapon bow = new bridge.Luk(15, 20);
            bridge.Pers warrior = new bridge.Sward_man(sword);
            bridge.Pers archer = new bridge.luk_man(bow);

            Console.WriteLine(warrior.GetDamage());
            Console.WriteLine(archer.GetDamage());

            bridge.Pers warrior2 = new bridge.Sward_man(bow);
            bridge.Pers archer2 = new bridge.luk_man(sword);

            Console.WriteLine(warrior2.GetDamage());
            Console.WriteLine(archer2.GetDamage());
        }
    }
}
