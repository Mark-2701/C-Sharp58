using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Intro
{
    internal class Exceptions
    {
        public void Run()
        {
            Console.WriteLine("Винятки, обробка виняткових ситуацій (Exception Handling)");
            try
            {
                // Потенційно небезпечний код (який може завершитись винятком)
                // вміщують у блок try
                // Factor(0, 0);  // ArgumentOutOfRangeException: Argument must be positive (Parameter 'from')
                // Винятки не накопичуються, перший, що виникає, зупиняє подальшу роботу 
                // Factor(1, 0);  // ArgumentOutOfRangeException: Argument must be positive (Parameter 'to')
                // Factor(2, 1);  // ArgumentException: Argument 'to' must not be smaller than 'from'
                // Factor(1, 20);  // OverflowException: Integer overflow
                Console.WriteLine(Factor(1,10));
            }
            catch (ArgumentOutOfRangeException ex)                        // блоки catch відповідають 
            {                                                             // за оброблення винятків
                Console.WriteLine(                                        // Блоків може бути багато,
                    $"ArgumentOutOfRangeException: {ex.Message}");        // кожен зі своїм типом
            }                                                             // винятків. Спрацьовує
            catch(ArgumentException ex)                                   // тільки один - перший, тип
            {                                                             // якого зводиться до винятку
                Console.WriteLine($"ArgumentException: {ex.Message}");    // (є типом або батьківським
            }                                                             // типом для винятку), тому 
            catch(OverflowException ex)                                   // порядок блоків: від дочірніх
            {                                                             // до батьківських типів.
                Console.WriteLine($"OverflowException: {ex.Message}");    // Останнім іде максимально 
            }                                                             // загальний - Exception
            catch (Exception ex)                                          // Якщо якийсь з блоків виконується,
            {                                                             // то виняткова ситуація скасовується
                Console.WriteLine($"Undefined Exception: {ex.Message}");  // і програма продовжує роботу.
            }                                                             // Якщо ні, то вся програма завершує
            finally                                                       // роботу в аварійному режимі.
            {                                                             // Блок finally виконується завжди
                Console.WriteLine("Finally");                             // як при нормальному виконанні, 
            }                                                             // так і при винятку.
        }

        private int Factor(int from, int to)
        {
            if(from <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(from), 
                    $"Argument must be positive");
            }
            if (to <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(to), 
                    $"Argument must be positive");
            }
            if(from > to)
            {
                throw new ArgumentException(
                    $"Argument '{nameof(to)}' must not be smaller than '{nameof(from)}'");
            }
            long res = 1;
            for (int i = from; i <= to; ++i)
            {
                res *= i;
                if(res > int.MaxValue)
                {
                    throw new OverflowException("Integer overflow");
                }
            }
            return (int)res;
        }
    }
}
/* Винятки, обробка виняткових ситуацій (Exception Handling)
 * У .NET винятки є частиною платформи і контролюються нею. 
 * Винятки позначають, що нормальна робота не може бути продовжена
 * і повідомляють причину виникнення проблеми
 * - типом винятку (класом)
 * - повідомленням, що передаєтся з об'єктом-винятком
 * Всі винятки є похідними від спільного класу Exception, але 
 * створення винятків цього типу не рекомендується, оскільки
 * губиться інформація про характер винятку.
 */