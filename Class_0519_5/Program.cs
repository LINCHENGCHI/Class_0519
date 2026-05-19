using System;

namespace Class_0519_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 正確建立 Person 物件，並傳入初始值
            Person person = new Person("諸葛亮", "神機妙算", "臥龍崗學院");

            // 顯示初始資料
            Console.WriteLine($"【初始狀態】姓名: {person.name}, 特質: {person.guile}, 學校: {person.school}");
            Console.WriteLine("--------------------------------------------------");

            // 測試實作的方法
            string result1 = person.SetName("周瑜");
            string result2 = person.SetGuile("反間計");
            string result3 = person.SetSchool("東吳水軍學府");

            // 印出方法回傳的訊息
            Console.WriteLine(result1);
            Console.WriteLine(result2);
            Console.WriteLine(result3);
            Console.WriteLine("--------------------------------------------------");

            // 顯示更新後的資料
            Console.WriteLine($"【更新狀態】姓名: {person.name}, 特質: {person.guile}, 學校: {person.school}");

            Console.ReadLine(); // 讓主控台視窗維持開啟
        }
    }
}