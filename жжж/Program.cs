using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace жжж
{
    
        
        
         
        class Student
        {
            public string FIO;     
            public int ocenka1;    
            public int ocenka2;    

            public void Show()
            {
                Console.WriteLine("ФИО: {0}", FIO);
                Console.WriteLine("Оценка 1: {0}", ocenka1);
                Console.WriteLine("Оценка 2: {0}", ocenka2);
            }

            public float SredOcenka()
            {
                return (ocenka1 + ocenka2) / 2.0f;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                Student st = new Student();
                st.FIO = "Иванов";
                st.ocenka1 = 3;
                st.ocenka2 = 5;
                Console.WriteLine("Данные о студенте");
                st.Show();
                float vv = st.SredOcenka();
                Console.WriteLine("Средняя оценка: {0}", vv);
                Console.ReadKey();
            }
        }
    }





        
    
