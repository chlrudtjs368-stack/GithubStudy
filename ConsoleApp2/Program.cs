using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int value1;

            //
            value1 = 12;

            //
            int value2 = 13;

            // 대입연산자 ( = )



            // 비교/같음 연산자
            // bool타입을 반환 (true / false)
            bool operator2;

            operator2 = value1 < value2; // value1이 value2 미만인가




            // 논리연산자
            // bool 타입을 반환 (true / false)
            // NOT(!) : 논리를 반대로 출력 (true => false / false => true)

            // 조건부 논리연산자
            // AND(&&): 주어진 데이터들이 모두 true일때만 true 출력
            // OR(||): 주어진 데이터들 중 하나만 true여도 true 출력



            // Parse, TryParse -----------------------------------------------------
            // 입력받은 값(거의 대부분 문자열)을 특정 데이터로 변환해야 할 때

            // Parse
            string userInput = "123";  // or Console.ReadLine();
            int inputValue = int.Parse(userInput);
            Console.WriteLine(userInput + inputValue);

            // TryParse
            string userInput2 = "123";
            int inputValue2; // 데이터가 정상적으로 변환되면 데이터를 넣어줄 변수
            bool isConverted = int.TryParse(userInput2, out inputValue2);

            // 조건문 -----------------------------

            if (isConverted == false)

            {
                // 수행할 로직
            }

            // switch
            // 숫자 혹은 비교 조건이 여러가지일 때 (정확하게 맞아 떨어지는 경우들)

            int userSelectedNumber = 3;

            switch (userSelectedNumber)
            {
                case 1:
                    Console.WriteLine("마을로 이동");
                    
                case 2:
                    Console.WriteLine("던전으로 이동");
                
                case 3:
                    Console.WriteLine("상점으로 이동");

                default:
                    Console.WriteLine("잘못된 입력");
                    break;


                
            }

            // ----------------------------------


            // 선언
            // [접근제한자] [반환형] [이름] (매개변수)




        }
    }
}
