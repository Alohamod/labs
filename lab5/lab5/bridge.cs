using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5
{
    public class bridge
    {
        public interface IWeapon
        {
            public int Dalnost { get; }
            public int Attack();

        }
        public class Sward: IWeapon
        {
            private int _uron;
            private int _dalnost;

            public int Dalnost => _dalnost;

            public Sward(int uron, int dalnost)
            {
                _dalnost = dalnost;
                _uron = uron;
            }
            public int Attack()
            {
                return _uron;
            }
        }
        public class Luk : IWeapon
        {
            private int _uron;
            private int _dalnost;

            public int Dalnost => _dalnost;

            public Luk(int uron, int dalnost)
            {
                _dalnost = dalnost;
                _uron = uron;
            }
            public int Attack()
            {
                return _uron;
            }
        }

        public abstract class Pers
        {
            private IWeapon _weapon;
            public IWeapon Weapom => _weapon;

            public Pers(IWeapon weapon)
            {
                _weapon = weapon;
            }
            public abstract int GetDamage();
        }
        public class Sward_man : Pers
        {

            public Sward_man(IWeapon weapon) : base(weapon)
            {
            }
            public override int GetDamage()
            {
                if (Weapom.Dalnost <= 3 )
                {
                    return Weapom.Attack() * 2;
                }
                return Weapom.Attack();
            }
        }
        public class luk_man : Pers
        {

            public luk_man(IWeapon weapon) : base(weapon)
            {
            }
            public override int GetDamage()
            {
                if (Weapom.Dalnost >=10)
                {
                    return Weapom.Attack() * 2;
                }
                return Weapom.Attack();
            }
        }
    }
}
