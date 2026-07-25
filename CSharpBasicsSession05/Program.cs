using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Common;
using CSharpBasicsSession05.EnumExamples;
namespace CSharpBasicsSession05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Session 04
            #region Functions
            #region User-Defined Functions(Methods)
            //PrintWelcomeMessage();
            //int result = Sum(Y:10,X: 20);//By Name
            //Console.WriteLine(result);
            #endregion
            #region Passing By Value-[Value Type]
            //int pages = 400;
            //Console.WriteLine($"Pages:{pages}");
            //AddBounsPages(pages);
            //Console.WriteLine("After Calling Method");
            //Console.WriteLine($"Pages:{pages}");
            #endregion
            #region Passing By Value [Reference Type]
            //int[] Prices = { 25, 40 };
            //Console.WriteLine($"First Price:{Prices[0]}");
            //ApplyDiscont(Prices);
            //Console.WriteLine("After Calling Method");
            //Console.WriteLine($"First Price:{Prices[0]}");
            #endregion
            #region Passing by ref [Value type]
            //int pages = 400;
            //Console.WriteLine($"Pages:{pages}");
            //AddBounsPages( ref pages);
            //Console.WriteLine("After Calling Method");
            //Console.WriteLine($"Pages:{pages}");
            #endregion
            #region Passing By ref [Reference Type]
            //int[] Prices = { 25, 40 };
            //Console.WriteLine($"First Price:{Prices[0]}");
            //ApplyDiscont(ref Prices);
            //Console.WriteLine("After Calling Method");
            //Console.WriteLine($"First Price:{Prices[0]}");
            #endregion
            #region Passing Reference Type By value And By Ref
            #region By value
            //int[] prices = { 100, 200, 300 };
            //Console.WriteLine($"First Price:{prices[0]}");//100
            //ReplaceArray(prices);
            //Console.WriteLine("After Calling Method");
            //Console.WriteLine($"First Price:{prices[0]}");
            #endregion
            #region By Ref
            //int[] prices = { 100, 200, 300 };
            //Console.WriteLine($"First Price:{prices[0]}");//100
            //ReplaceArrayByRef(ref prices);
            //Console.WriteLine("After Calling Method");
            //Console.WriteLine($"First Price:{prices[0]}");
            #endregion
            #endregion
            #region Passing By out
            if (TryGetPrice("Clean Code", out int x))
            {
                Console.WriteLine($"Price found:{x}");
            }
            #endregion
            #region params
            //PrintAllNames("Omar", "Sara", "Ahmed", "Mariam");
            //string[] names = { "Omar", "Sara", "Ahmed", "Mariam" };
            //PrintAllNames(names);
            #endregion

            #endregion
            #endregion
            #region Session 05
            #region Class Library
            //int X = 10;
            //bool IsEvenNumber = NumberHelper.IsEven(X);
            //bool IsOddNumber = NumberHelper.IsOdd(X);
            //Console.WriteLine($"Is:{X} As Even Number:{IsEvenNumber}");
            //Console.WriteLine($"Is:{X} As ODD Number:{IsOddNumber}");
            #endregion
            #region Access Modifiers
            //TypeA typeA = new TypeA();
            //typeA.X = 1;//Invalid
            //typeA.Y = 2;//Invalid
            //typeA.Z = 5;//Valid
            #endregion
            #region Enum
            #region Example 01
            //Grade G01 = Grade.A;
            //if(G01==Grade.A)
            //    Console.WriteLine("Bravo");
            //else
            //{
            //    Console.WriteLine(":(");
            //}
            //----------------
            //G01 =(Grade) 4;
            //Console.WriteLine(G01);
            //---------
            //Without Validation
            //Grade grade =(Grade) 10;
            //Console.WriteLine(grade);
            //-------
            //With Validation
            bool isGrade = Enum.IsDefined(typeof(Grade), 10);
            if(isGrade)
            {
                Grade grade02 =(Grade) 10;
                Console.WriteLine(grade02);
            }
            else
            {
                Console.WriteLine("Invalid Grade Value");
            }
            //-------
            Gender Gen01 = new Gender();//Set Gen01 With Default Value 0
            Console.WriteLine(Gen01);//Male
            #endregion
            #region Example 02
            //Student student = new Student()
            //{
            //    Id = 1,
            //    Name = "Rana",
            //    StudentGender = Gender.Female,
            //    StudentGrade = Grade.B
            //};
            #endregion
            #region Example 03
            Student student = new Student();
            bool isParsed;
            Console.WriteLine("Please Enter Student Data");
            Console.WriteLine("Id:");
            int Id;
            do
            {
                isParsed = int.TryParse(Console.ReadLine(), out Id);
            }while(!isParsed);
            student.Id = Id;
            //---------
            Console.WriteLine("Name:");
            student.Name = Console.ReadLine();
            //---------
            Gender stdGender;
            do
            {
                Console.WriteLine("Gender:");
                isParsed = Enum.TryParse<Gender>(Console.ReadLine(), out stdGender);
            } while (!isParsed);
            student.StudentGender = stdGender;
            //------------------
            Grade stdGrade;
            do
            {
                Console.WriteLine("Grade:");
                isParsed = Enum.TryParse<Grade>(Console.ReadLine(), out stdGrade);
            } while (!isParsed);
            student.StudentGrade = stdGrade;
            Console.Clear();
            Console.WriteLine($"Hello:{student.Name} Welcome To Route\n Youre Grade:{student.StudentGrade}");
            #endregion
            #endregion
            #endregion

        }

        #region Helper Methods
        #region User-Defined Functions(Methods)
        public static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome To The Library System");
        }
         public static int Sum(int X, int Y)
        {
            return X + Y;
        }
        #endregion
        #region Passing By Value-[Value Type]
        public static void AddBounsPages(int pages)
        {
            pages += 50; //only changes the local copy
        }
        #endregion
        #region Passing By Value [Reference Type]
        public static void ApplyDiscont(int[]prices)
        {
            prices[0] -= 5;//modifies the shared array
        }
        #endregion
        #region Passing By ref [Value Type]
        public static void AddBounsPages( ref int pages)
        {
            pages += 50; 
        }
        #endregion
        #region Passing By ref [Reference Type]
        public static void ApplyDiscont( ref int[] prices)
        {
            prices[0] -= 5;
        }
        #endregion

        #region Passing Reference Type By value And By Ref
        public static void ReplaceArray(int[] prices)
        {
            prices = new int[] { 10, 12, 15 };
            //Reassigns only the local copy of the reference
            //The calle's arry reference is not changed
        }

        public static void ReplaceArrayByRef(ref int[] prices)
        {
            prices = new[] { 10, 12, 15 };
            // Ressigan the Caller's reference Beacuse it is passed by reference
        }
        #endregion
        #region Passing By out
        public static bool TryGetPrice(string title, out int price)
        {
            if (title == "C#")
            {
                price = 25;
                return true;
            }
            price = 0;
            return false;
        }
        #endregion
        #region Passing Params
        public static void PrintAllNames(params string[]names)
        {
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }
        #endregion
        #endregion

    }

}
