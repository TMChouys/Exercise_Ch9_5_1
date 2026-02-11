using System;
using static System.Net.Mime.MediaTypeNames;

public class Student
{
    private int ID;
    private string Name;
    private Test Score;
    // 建構子
    public Student(int id, string n, int m, int f)
    {
        ID = id;
        Name = n;
        // 建立Test物件
        Score = new Test(m, f);
    }
    // 產生學生資料
    public string GetStudent()
    {
        string str;
        str = "學生編號:" + ID.ToString();
        str += "\n學生姓名:" + Name;
        str += "\n學生期中考成績:" + Score.GetMid();
        str += "\n學生期末考成績:" + Score.GetFinal();
        return str;
    }
}
