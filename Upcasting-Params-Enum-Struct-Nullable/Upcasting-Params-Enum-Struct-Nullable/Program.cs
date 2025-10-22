using Upcasting_Params_Enum_Struct_Nullable.Models;

namespace Enum_Struct
{
    public class Program
    {
        public static void Main(string[] args)
        {
            #region enum
            //int input = Convert.ToInt32(Console.ReadLine());

            //switch (input)
            //{
            //    case (int)Roles.Member:
            //        Console.WriteLine("Member");
            //        break;
            //    case (int)Roles.Admin:
            //        Console.WriteLine("Admin");
            //        break;
            //    case (int)Roles.SuperAdmin:
            //        Console.WriteLine("SuperAdmin");
            //        break;
            //    default:
            //        Console.WriteLine("Bele bir rol yoxdur");
            //        break;
            //}
            #endregion

            #region params
            //int[] arrays = { 1, 2, 3, 4, 5, 6, 7 };
            //GetNumbers();
            #endregion

            #region nullable
            //int? a = 100;
            //int? b = a == null ? 50 : a;
            //int c = a ?? 50;

            //Console.WriteLine(c);

            //a = 1;
            //Console.WriteLine(++a);

            //Test test = new();
            //Console.WriteLine(test.Age);
            #endregion

            #region struct
            //Test test = new();
            //Console.WriteLine("test.id");
            #endregion

            //byte a = 5;
            //int b = a;

            //Eagle eagle1 = new Eagle();
            //Animal eagle2 = eagle1;
            //Eagle eagle3 = new();

            #region enumTask
            //int input = Convert.ToInt32(Console.ReadLine());

            //switch (input)
            //{
            //    case 0:
            //        Console.WriteLine("Monday");
            //        break;
            //    case 1:
            //        Console.WriteLine("Tuesday");
            //        break;
            //    case 2:
            //        Console.WriteLine("Wednesday");
            //        break;
            //    case 3:
            //        Console.WriteLine("Thursday");
            //        break;
            //    case 4:
            //        Console.WriteLine("Friday");
            //        break;
            //    case 5:
            //        Console.WriteLine("Saturday");
            //        break;
            //    case 6:
            //        Console.WriteLine("Sunday");
            //        break;
            //    default:
            //        Console.WriteLine("Xeta");
            //        break;
            //}
            #endregion

            #region nullableTask
            //int? x = null;
            //int? y = 7;
            //int sum = (x ?? 0) + (y ?? 0);
            //Console.WriteLine(sum);
            #endregion

            #region structTask
            //Person person = new Person { Name = "Ayhan", Age = 20 };
            //person.Print();
            #endregion

            #region paramsTask
            //int result = SumNumbers(10, 20, 30, 40);
            //Console.WriteLine(result);

            #endregion

        }
        #region enum
        //enum Roles
        //{
        //    Member,
        //    Admin,
        //    SuperAdmin
        //}
        #endregion

        #region params
        //static void GetNumbers(params int[] numbers)
        //{
        //    foreach (var item in numbers)
        //    {
        //        Console.WriteLine(item);
        //    }
        //}
        #endregion

        #region nullable
        //public class Test()
        //{
        //    public int Age { get; set; }
        //}
        #endregion

        #region struct
        //struct Test : ITest
        //{
        //    public int Id { get; set; }
        //    public Test(string name)
        //    {
        //        Id = 50;
        //    }
        //}

        //class Test1
        //{

        //}
        //interface ITest
        //{

        //}
        #endregion

        #region enumTask
        enum WeekDays
        {
            Monday,
            Tuesday, 
            Wednesday, 
            Thursday, 
            Friday, 
            Saturday, 
            Sunday
        }

        #endregion

        #region paramTask
        //static int SumNumbers(params int[] numbers)
        //{
        //    int sum = 0;
        //    foreach (int n in numbers)
        //    {
        //        sum += n;
        //    }
        //    return sum;
        //}
        #endregion
    }
}

