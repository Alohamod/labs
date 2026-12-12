using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class builder
    {
        public class Computer
        {
            public string CPU = "";
            public string GPU = "";
            public int RAM = 0;
            public string RAM_type = "";
        }
        public interface IComputerBuilder
        {
            void BuildCPU(string c);
            void BuildGPU(string g);
            void BuildRAM(string type, int kol);

            Computer GetResult();
        }
        public class GamingComputerBuilder : IComputerBuilder
        {
            private Computer computer = new Computer();

            public void BuildCPU(string cpu)
            {
                computer.CPU = cpu;
            }

            public void BuildGPU(string gpu)
            {
                computer.GPU = gpu;
            }

            public void BuildRAM(string type, int kol)
            {
                computer.RAM_type = type;
                computer.RAM = kol;
            }

            public Computer GetResult()
            {
                return computer;
            }
        }





    }
}
