using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Types
{
    internal class Pract2
    {
        public void Start()
        {
            Console.WriteLine("Практика ч.2");
            // StartTask1();
            Task4();
        }
        private void StartTask1()
        {
            try
            {
                Task1();
            }
            catch(NullReferenceException ex)
            {
                Console.WriteLine($"Execution error: {ex.Message}");
            }
            catch(FormatException ex)
            {
                Console.WriteLine($"Procession error: {ex.Message}");
            }
            catch(OverflowException ex)
            {
                Console.WriteLine($"Evaluation error: {ex.Message}");
            }
        }
        private void Task4()
        {
            Console.Write("Enter expression with numbers and '*': ");
            String? expr = Console.ReadLine();
            long res = 1;
            try
            {
                String[] parts = expr.Split('*');
                foreach(String str in parts)
                {
                    res *= IntFromString(str);
                }
                Console.WriteLine($"Result: {res}");
            }
            catch
            {

            }
        }
        private void Task1()
        {
            Console.Write("Enter number and press Enter: ");
            String? numString = Console.ReadLine();
            
            Console.WriteLine($"Integer value: {IntFromString(numString)}");
        }
        private int IntFromString(String? numString)
        {
            if (numString == null)
            {
                throw new NullReferenceException("NULL got as ReadLine");
            }
            if (numString.Length == 0)
            {
                throw new FormatException("Empty string conversion impossible");
            }
            long res = 0;
            foreach (char c in numString)
            {
                int digit = (int)c - (int)'0';
                if (digit < 0 || digit > 9)
                {
                    throw new FormatException($"Non-digit symbol '{c}' (code {(int)c}) detected");
                }
                res = res * 10 + digit;
                if (res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow: number too big");
                }
            }
            return (int)res;
        }
    }
}
//  https://materials.itstep.org/content/a7e8faff-d99a-4875-9eaf-10161e71426a/uk