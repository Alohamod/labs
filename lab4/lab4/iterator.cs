using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    public class iterator
    {
        public interface Iiterator
        {
            bool HasNext();
            string Next();
        }
        public class Iterator_songs : Iiterator
        {
            private string[] _songs;
            private int _index_song = 0;
            public Iterator_songs(string[] songs)
            {
                _songs = songs;
            }
            public bool HasNext()
            {
                return _index_song < _songs.Length;
            }
            public string Next()
            {
                if (HasNext())
                {
                    return _songs[_index_song++];
                }
                return "песен нет";
            }
        }


    }
}
