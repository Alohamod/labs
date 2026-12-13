using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public class schepochra_obyazanostey
    {
        //хз может стоит сделать через общий родительный класс типа Worker или пример с колцентром лучше был
        public interface Iobyazanosti
        {

            public string my_obyazanosti(int level_work);
            public void Choose_next(Iobyazanosti next);
        }
        public class beginer : Iobyazanosti
        {
            private Iobyazanosti? _next;
            public void Choose_next(Iobyazanosti next)
            {
                _next = next;
            }

            public string my_obyazanosti(int level_work)
            {
                if (level_work <= 3)
                {
                    return "yes beginer";
                }
                else 
                {
                    return _next?.my_obyazanosti(level_work) ?? "no";
                }
            }
        }
        public class pro : Iobyazanosti 
        {
            private Iobyazanosti? _next;
            public void Choose_next(Iobyazanosti next)
            {
                _next = next;
            }

            public string my_obyazanosti(int level_work)
            {
                if (level_work <= 8)
                {
                    return "yes pro";
                }
                else
                {
                    return _next?.my_obyazanosti(level_work) ?? "no";
                }
            }
        }
        public class hacker : Iobyazanosti 
        {
            private Iobyazanosti? _next;
            public void Choose_next(Iobyazanosti next)
            {
                _next = next;
            }

            public string my_obyazanosti(int level_work)
            {
                if (level_work <= 10)
                {
                    return "yes hacker";
                }
                else
                {
                    
                    return _next?.my_obyazanosti(level_work) ?? "no";
                }
            }
        }
    }
}
