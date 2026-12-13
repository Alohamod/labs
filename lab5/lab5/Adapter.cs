using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static lab5.Adapter;

namespace lab5
{
    public class Adapter //более наглядный пример мне нравиться с русской вилкой и европейской там и на ощуп понятно что адаптер делает
    {
        public class Persona
        {
            private string _name;
            public string Name => _name;
            public Persona(string name)
            {
                _name = name;
            }
        }
        public interface IFuri
        {
            string GetFuriName();
        }
        public class Adapter_persona_to_furi : IFuri
        {
            private Persona _persona;
            public Adapter_persona_to_furi(Persona persona)
            {
                _persona = persona;
            }

            public string GetFuriName()
            {
                return (_persona.Name + "tyan" );
            }
        }
    }
}
