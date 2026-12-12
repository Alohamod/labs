using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class singleton
    {
        //крч ну кривая идея реализации да у разных пользователей может быть разные настройкит яркости и громкости, тут скорее надо было про какой либо конфиг говорить и одинаковую глобальную настройку приложения
        public class Settings
        { 
            private static Settings? instance;
            private int _level_volume;
            private int _level_brighynes;

            public int Level_volume => _level_volume;
            public int Level_Brighynes => _level_brighynes;

            private Settings(int level_volume, int level_brightnes)
            {
                _level_brighynes = level_brightnes;
                _level_volume = level_volume;
            }
            public static Settings Create(int vol, int brig)
            {
                if (instance == null)
                {
                    instance = new Settings(vol, brig);
                }
                else
                {
                    Console.WriteLine("уже существует в одиночке может быть создан только 1 обьект");
                }
                return instance;

            }


        }                

}
}
