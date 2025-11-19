using System;

namespace _20251119
{
    class Program
    {
        static void Main(string[] args)
        {
            //for迴圈練習1
            /*
            int i;
            for(i=0; i < 10; i++)
            {
                Console.WriteLine(i);
                Console.ReadLine();
            }

            Console.WriteLine("結束初始值="+i);
            */

            //for迴圈練習2
            /*
            int i;
            for (i = 100; i > 90; i--)
            {
                Console.WriteLine(i);
                Console.ReadLine();
            }
            */

            //While迴圈練習1
            /*
            bool continueLoop = true;
            
            while(continueLoop)
            {
                Console.WriteLine("輸入true繼續迴圈;輸入false中斷迴圈");
                continueLoop = Convert.ToBoolean(Console.ReadLine());
            }
            */

            //While迴圈練習2
            /*
            bool continueLoop = false;

            do
            {
                Console.WriteLine("輸入true繼續迴圈;輸入false中斷迴圈");
                continueLoop = Convert.ToBoolean(Console.ReadLine());
            } while (continueLoop);
            */

            //for迴圈練習3
            /*
            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 9; j++)
                {
                    Console.Write("{0}x{1}={2}\t",i,j,i*j);
                    Console.ReadLine();
                }
            }
            */

            //while迴圈練習3
            /*
            int i = 0;
            do
            {
                Console.WriteLine($"外層 do-while: i = {i}");

                for (int j = 0; j < 2 + i; j++)
                {
                    Console.WriteLine($"  內層 for: j = {j}");
                }

                i++;

            } while (i < 3);   // 根據需求調整條件
            */

            //continue練習1
            /*
            int i = 0;
            while( i < 100)
            {
                i += 1;
                if( i % 2 == 0)
                {
                    continue;
                }
                Console.WriteLine(i);
            }
            */

            int j = 25;
            for(int i = 1;i<=100;i++)
            {
                Console.WriteLine(i);
                if(i==j)
                {
                    break;
                }
                //Console.WriteLine(i);
            }

        }
    }
}
