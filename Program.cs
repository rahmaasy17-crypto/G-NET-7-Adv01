using ConsoleApp1.from10_15;
using ConsoleApp1.from11_15;
using ConsoleApp1.from15_20;
using ConsoleApp1.from16_20;
using ConsoleApp1.from2_5;
using ConsoleApp1.from6_10;
using System.ComponentModel;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    class Staticgenaric<T>
    {
        public static int Count=1;
        public void print() { Console.WriteLine(Count++); }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            // generic class uses type parameters[< T >] and specifies it with actual types when you create an instance
            //we use generics to prevent douplication in code because we write one implementation for many types
            //, avoid using objects so no boxing and unboxing and high type safety & performance.
            #endregion
            #region Question02
            //Container<int> C = new Container<int>(5);
            //C.Add(1);
            //C.Add(2);
            //C.Add(3);
            //Console.WriteLine(C.Get(0));// getting value by index
            #endregion
            #region Question03
            //Multiparameter<int, string> M = new(1, "Ali");
            //Console.WriteLine(M);
            #endregion
            #region Question04
            //  int a = 4, b = 5;
            // GenaricMethods.Swap(ref a, ref b);
            // Console.WriteLine($"a={a} and b={b} ");
            #endregion
            #region Question05
            // int[] nums = { 1, 2, 3, 44, 5 };
            // Console.WriteLine(GenaricMethods.FindMax(nums));
            #endregion

            #region Question06
            //  ProductRepository p = new ProductRepository();

            // Console.WriteLine(p.GetById(5));
            #endregion

            #region Question07
            // Value_Type<int> v = new Value_Type<int>();//valied
            //// Value_Type<string> v1 = new Value_Type<string>();//valied

            // Console.WriteLine(v.Concatmyvalue(1,2));
            #endregion
            #region Question08
            // RefranceType<string> s = new RefranceType<string>();//valied
            //// RefranceType<int> s2 = new RefranceType<int>();//invalid

            // s.Set("ali");
            #endregion
            #region Question09
            //NewConstraint<Employee> obj = new NewConstraint<Employee>();
            //Console.WriteLine(obj.CreateObject()); 
            #endregion
            #region Question10
            //Message m = new Message();
            //Printer<Message> p = new Printer<Message>();
            //p.Printing(m);
            #endregion
            #region Question11
            //Dog dog = new Dog();
            //BaseClass<Dog> d = new BaseClass<Dog>();
            //d.Eating(dog);
            #endregion
            #region Question12
            //Dog d=new Dog();
            // multipleConstraints<Dog> dog=new multipleConstraints<Dog>();
            // dog.Data(d);

            #endregion
            #region Question13
            // Q13: What does the 'default' keyword do in generics ?:
            // default keyword in generics  Returns the default value of a type :int Returns 0, reference types Returns null and bool Returns false 
            #endregion
            #region Question14
            //SafeList<int> list = new SafeList<int>();
            //Console.WriteLine( list.Get(-1));
            #endregion

            #region Question15

            // Icovariance<Animal> animalProducer = new DogGenerator();//Valid because Icovariance return Animal output[genaric type] and DogProducer return dog [dog is animal] 
            #endregion
            #region Question16
            //Action<MyAnimal> handleAnimal = a => a.Speak();

            // Action<MyDog> handleDog = handleAnimal;

            //handleDog(new MyDog());
            #endregion
            #region Question17
            //Q17: Difference is covariance: appear in  out [output only(return)] 
            //                  contravariance: appear in  [input only  (parameter)]
            #endregion
            #region Question18
            // Q18: How do static members work in generic types ?
            // static members in generics : Each closed generic type has its own copy of static fields.[have separate static data][no sharing data in all types]
            Staticgenaric<int> first = new Staticgenaric<int>();
            Staticgenaric<string> second = new Staticgenaric<string>();
            first.print();//1
            second.print(); //1
            #endregion
            #region Question19
            //DONE
            #endregion
            #region Question20
            Cache<string, int> cache = new Cache<string, int>();

            // Add data (valid for 5 seconds)
            cache.Add("age", 25, 5);

            Console.WriteLine(cache.Get("age"));   // 25
            Console.WriteLine(cache.Contains("age")); // True
            cache.Remove("age");
            #endregion
        }
    }
}
