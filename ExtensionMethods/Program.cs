using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtensionMethods
{
    public class OldClass
    {
        public int x = 100;
        public void Test1()
        {
            Console.WriteLine("Method one:" + this.x);
        }
        public void Test2()
        {
            Console.WriteLine("Method two:" + this.x);
        }
    }

    public static class NewClass
    {
        public static void Test3(this OldClass old)
        {
            Console.WriteLine("Method three:" + old.x);
        }

        public static void Test4(this OldClass old, int t)
        {
            Console.WriteLine("Method four:" + old.x + " , " + t);
        }

        public static void Test5(this OldClass old)
        {
            Console.WriteLine("Method five:" + old.x);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            OldClass old = new OldClass();
            old.Test1();
            old.Test2();
            //if this keyword is used in new class method while providing definition
            old.Test3();
            old.Test4(7);
            old.Test5();
            //if this keyword is not mentioned
            NewClass.Test3(old);
            NewClass.Test4(old, 5);
            NewClass.Test5(old);
            Console.ReadKey();

            
        }
    }
}
