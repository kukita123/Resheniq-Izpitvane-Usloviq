namespace Resheniq_Izpitvane_Usloviq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region grupa 1
            // група 1 - задача 1
            //Анализирайте следния C# код, който трябва да чете възраст и да определя дали човек има право да гласува (18+ години). Открийте умишлените грешки и ги коригирайте на редовете по-долу.
            //int age = int.Parse(Console.ReadLine())
            //if age >= 18
            //{
            //                Console.WriteLine("Имате право да гласувате!");
            //            }
            //            else if
            //            {
            //                Console.WriteLine("Нямате право да гласувате!")
            //            }
            //korigirane na greshkite:
            int age = int.Parse(Console.ReadLine());
            if (age >= 18)
            {
                Console.WriteLine("Имате право да гласувате!");
            }
            else
            {
                Console.WriteLine("Нямате право да гласувате!");
            }


            //група 1 - задача 2
            //Напишете цялостна C# програма, която чете ден от седмицата (текстов низ) и възраст на посетител (цяло число). Програмата изчислява цената на билет по следните правила:
            //• Всички деца под 12 години плащат 6.00 €.
            //• Всички пенсионери(65 + години) плащат 8.00 €..
            //• За стандартни посетители(12 - 64 г.): в сряда цената е 10.00 €.., а в останалите дни е 12.00 €.
            //Отпечатайте крайната цена на билета, форматирана като валута({ price: F2} €.).
            //решение:
            Console.WriteLine("Enter the day of the week:");
            string day = Console.ReadLine();
            Console.WriteLine("Enter your age:");
            int age2 = int.Parse(Console.ReadLine());
            if(age2 < 12)
            {
                Console.WriteLine("Price: 6.00 €");
            }
            else if (age2 >= 65)
            {
                Console.WriteLine("Price: 8.00 €");
            }
            else
            {
                if (day.ToLower() == "wednesday")
                {
                    Console.WriteLine("Price: 10.00 €");
                }
                else
                {
                    Console.WriteLine("Price: 12.00 €");
                }
            }


            //група 1 - задача 3
            //Напишете C# програма, която чете номер на месец (число от 1 до 12) и с помощта на switch-case отпечатва съответния сезон:
            //• Месеци 12, 1, 2-> "Зима"
            //• Месеци 3, 4, 5-> "Пролет"
            //• Месеци 6, 7, 8-> "Лято"
            //• Месеци 9, 10, 11-> "Есен"
            //За всички останали числа изведете съобщение за грешка: "Невалиден месец!".
            //решение:
            Console.WriteLine("Enter the month number (1-12):");
            int month = int.Parse(Console.ReadLine());
            switch (month)
            {
                case 12:
                case 1:
                case 2:
                    Console.WriteLine("Зима");
                    break;
                case 3:
                case 4:
                case 5:
                    Console.WriteLine("Пролет");
                    break;
                case 6:
                case 7:
                case 8:
                    Console.WriteLine("Лято");
                    break;
                case 9:
                case 10:
                case 11:
                    Console.WriteLine("Есен");
                    break;
                default:
                    Console.WriteLine("Невалиден месец!");
                    break;
            }
            #endregion

            #region grupa2
            // група 2 - задача 1
            /*
            Анализирайте следния C# код, който трябва да чете точки от тест и да отпечатва дали ученикът преминава (50+ точки). Открийте умишлените грешки и ги коригирайте.
            double score = double.Parse(Console.ReadLine());
            switch (score) 
            {
                case score >= 50: 
                    Console.WriteLine("Изпитът е взет!") 
                    break;
                default
                    Console.WriteLine("Слаб 2"); break; 
            }

             */
            //решение:
            double score = double.Parse(Console.ReadLine());
            if (score >= 50)
            {
                Console.WriteLine("Изпитът е взет!");
            }
            else
            {
                Console.WriteLine("Слаб 2");
            }

            //група 2 - задача 2
            /*
             Напишете цялостна C# програма, която чете скорост на автомобил в населено място (реално число). Програмата извежда отговор спрямо ограниченията:
                • За скорост до 50.0 км/ч (включително): "Нормална скорост".
                • За скорост над 50.0 до 70.0 км/ч: "Превишение: Глоба 50€.".
                • За скорост над 70.0 до 90.0 км/ч: "Превишение: Глоба 150€.".
                • За скорост над 90.0 км/ч: "Опасно превишение: Глоба 400€. и лишаване от книжка!".

             */
            //решение:
            Console.WriteLine("Enter the speed of the car in km/h:");
            double speed = double.Parse(Console.ReadLine());
            if (speed <= 50.0)
            {
                Console.WriteLine("Нормална скорост");
            }
            else if (speed > 50.0 && speed <= 70.0)
            {
                Console.WriteLine("Превишение: Глоба 50€.");
            }
            else if (speed > 70.0 && speed <= 90.0)
            {
                Console.WriteLine("Превишение: Глоба 150€.");
            }
            else
            {
                Console.WriteLine("Опасно превишение: Глоба 400€. и лишаване от книжка!");
            }
            //група 2 - задача 3
            /*
             Напишете C# програма, която чете номер на ден от седмицата (1 до 7) и с помощта на switch-case отпечатва дали денят е работен или почивен:
            • Дни 1, 2, 3, 4, 5 -> "Работен ден"
            • Дни 6, 7 -> "Почивен ден"
            При въвеждане на друг номер изведете: "Грешен номер на ден!".      
             */
            //решение:
            Console.WriteLine("Enter the day number (1-7):");
            int dayNumber = int.Parse(Console.ReadLine());
            switch (dayNumber)
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                    Console.WriteLine("Работен ден");
                    break;
                case 6:
                case 7:
                    Console.WriteLine("Почивен ден");
                    break;
                default:
                    Console.WriteLine("Грешен номер на ден!");
                    break;
            }
            #endregion

            #region grupa3
            // група 3 - задача 1
            /*
             Анализирайте следния C# код за проверка дали дадена година е високосна. Открийте умишлените грешки и ги коригирайте.
                int year = int.Parse(Console.ReadLine());
                if (year % 4 == 0) && (year % 100 != 0) || (year % 400 == 0) 
                {
                    Console.WriteLine("Високосна година") 
                }
                else if 
                {
                    Console.WriteLine("Обикновена година");
                } 

             */
            //решение:
            int year = int.Parse(Console.ReadLine());
            if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
            {
                Console.WriteLine("Високосна година");
            }
            else
            {
                Console.WriteLine("Обикновена година");
            }

            //група 3 - задача 2
            /*
             Написване на C# програма – Магазин за дрехи с отстъпка 
                Напишете цялостна C# програма, която чете обща сума на покупката (реално число) и дали клиентът притежава клиентска карта (низ "yes"/"no"). Изчислете крайната сума с отстъпка по правилата:
                • При сума над 200 €: 15% отстъпка (ако има карта) или 10% отстъпка (ако няма карта).
                • При сума от 100 до 200 €включително: 10% отстъпка (ако има карта) или 5% отстъпка (ако няма карта).
                • При сума под 100 €5% отстъпка с карта или без отстъпка (0%) без карта.
                Отпечатайте спестената сума и крайната сума за плащане ({finalSum:F2}€.).

             */
            //решение:
            Console.WriteLine("Enter the total purchase amount:");
            double totalAmount = double.Parse(Console.ReadLine());
            Console.WriteLine("Do you have a customer card? (yes/no):");
            string hasCard = Console.ReadLine().ToLower();
            if(totalAmount > 200)
            {
                if (hasCard == "yes")
                {
                    double discount = totalAmount * 0.15;
                    double finalSum = totalAmount - discount;
                    Console.WriteLine($"Saved amount: {discount:F2}€, Final amount: {finalSum:F2}€.");
                }
                else
                {
                    double discount = totalAmount * 0.10;
                    double finalSum = totalAmount - discount;
                    Console.WriteLine($"Saved amount: {discount:F2}€, Final amount: {finalSum:F2}€.");
                }
            }
            else if (totalAmount >= 100 && totalAmount <= 200)
            {
                if (hasCard == "yes")
                {
                    double discount = totalAmount * 0.10;
                    double finalSum = totalAmount - discount;
                    Console.WriteLine($"Saved amount: {discount:F2}€, Final amount: {finalSum:F2}€.");
                }
                else
                {
                    double discount = totalAmount * 0.05;
                    double finalSum = totalAmount - discount;
                    Console.WriteLine($"Saved amount: {discount:F2}€, Final amount: {finalSum:F2}€.");
                }
            }
            else // totalAmount < 100
            {
                if (hasCard == "yes")
                {
                    double discount = totalAmount * 0.05;
                    double finalSum = totalAmount - discount;
                    Console.WriteLine($"Saved amount: {discount:F2}€, Final amount: {finalSum:F2}€.");
                }
                else
                {
                    Console.WriteLine($"Saved amount: 0.00€, Final amount: {totalAmount:F2}€.");
                }
            }
            //група 3 - задача 3
            /*
             Напишете C# програма, която чете код на геометрична фигура ("S" за квадрат, "R" за правоъгълник, "C" за кръг). С помощта на switch-case поискайте съответните размери и изчислете лицето на фигурата:
                • За "S": чете страна a и отпечатва лице = a * a.
                • За "R": чете страни a и b и отпечатва лице = a * b.
                • За "C": чете радиус r и отпечатва лице = Math.PI * r * r.
                При друг символ изведете: "Неизвестна фигура!".
             */
            //решение:
            Console.WriteLine("Enter the shape code (S for square, R for rectangle, C for circle):");
            string shapeCode = Console.ReadLine().ToUpper();
            switch (shapeCode)
            {
                case "S":
                    Console.WriteLine("Enter the side length:");
                    double a = double.Parse(Console.ReadLine());
                    double squareArea = a * a;
                    Console.WriteLine($"Area of square: {squareArea:F2}");
                    break;
                case "R":
                    Console.WriteLine("Enter the length of side a:");
                    double length = double.Parse(Console.ReadLine());
                    Console.WriteLine("Enter the length of side b:");
                    double width = double.Parse(Console.ReadLine());
                    double rectangleArea = length * width;
                    Console.WriteLine($"Area of rectangle: {rectangleArea:F2}");
                    break;
                case "C":
                    Console.WriteLine("Enter the radius:");
                    double r = double.Parse(Console.ReadLine());
                    double circleArea = Math.PI * r * r;
                    Console.WriteLine($"Area of circle: {circleArea:F2}");
                    break;
                default:
                    Console.WriteLine("Неизвестна фигура!");
                    break;
            }
            #endregion

            #region grupa4
            // група 4 - задача 1
            /*
             Анализирайте следния C# код за определяне на знак на число. Открийте умишлените грешки и ги коригирайте.
                int num = int.Parse(Console.ReadLine());
                switch (num)
                {
                    case num > 0: 
                        Console.WriteLine("Положително"); break;
                    case num < 0: 
                        Console.WriteLine("Отрицателно"); break;
                    default: // 
                        Console.WriteLine("Нула") 
}

             */
            //решение:
            int num = int.Parse(Console.ReadLine());
            if (num > 0)
            {
                Console.WriteLine("Положително");
            }
            else if (num < 0)
            {
                Console.WriteLine("Отрицателно");
            }
            else
            {
                Console.WriteLine("Нула");
            }

            //група 4 - задача 2
            /*
             Напишете цялостна C# програма, която чете точки от контролно (цяло число от 0 до 100). Програмата извежда текстова оценка и статус по следната скала:
            • 90 до 100 точки: "Отличен 6 - Отлично справяне!"
            • 70 до 89 точки: "Много добър 5 - Много добро справяне!"
            • 50 до 69 точки: "Добър 4 - Добър резултат."
            • 30 до 49 точки: "Среден 3 - Необходими са допълнителни усилия."
            • Под 30 точки: "Слаб 2 - Изпитът не е положен!"
            При точки извън [0, 100] изведете съобщение: "Невалиден брой точки!".
             */
            //решение:
            Console.WriteLine("Enter the score (0-100):");
            int score2 = int.Parse(Console.ReadLine());
            if (score2 >= 90 && score2 <= 100)
            {
                Console.WriteLine("Отличен 6 - Отлично справяне!");
            }
            else if (score2 >= 70 && score2 <= 89)
            {
                Console.WriteLine("Много добър 5 - Много добро справяне!");
            }
            else if (score2 >= 50 && score2 <= 69)
            {
                Console.WriteLine("Добър 4 - Добър резултат.");
            }
            else if (score2 >= 30 && score2 <= 49)
            {
                Console.WriteLine("Среден 3 - Необходими са допълнителни усилия.");
            }
            else if (score2 < 30 && score2 >= 0)
            {
                Console.WriteLine("Слаб 2 - Изпитът не е положен!");
            }
            else
            {
                Console.WriteLine("Невалиден брой точки!");
            }
            //група 4 - задача 3
            /*
             Напишете C# програма, която чете един римски символ от клавиатурата ('I', 'V', 'X', 'L', 'C') като тип char или string и с помощта на switch-case го преобразува в съответната му арабска стойност:
            • 'I' или 'i' -> 1
            • 'V' или 'v' -> 5
            • 'X' или 'x' -> 10
            • 'L' или 'l' -> 50
            • 'C' или 'c' -> 100
            За всеки друг символ изведете: "Неизвестна римска цифра!".
             */
            //решение:
            Console.WriteLine("Enter a Roman numeral (I, V, X, L, C):");
            string romanNumeral = Console.ReadLine().ToUpper();
            switch (romanNumeral)
            {
                case "I":
                    Console.WriteLine("1");
                    break;
                case "V":
                    Console.WriteLine("5");
                    break;
                case "X":
                    Console.WriteLine("10");
                    break;
                case "L":
                    Console.WriteLine("50");
                    break;
                case "C":
                    Console.WriteLine("100");
                    break;
                default:
                    Console.WriteLine("Неизвестна римска цифра!");
                    break;
            }
            #endregion

        }
    }
}
