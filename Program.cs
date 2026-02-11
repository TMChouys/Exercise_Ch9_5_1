namespace Exercise_Ch9_5_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 宣告Student類別的物件變數
            Student joe;
            // 建立物件實例
            joe = new Student(1234, "陳會安", 92, 88);
            // 呼叫物件方法
            Console.WriteLine(joe.GetStudent());
            Console.Read();
        }
    }
}
