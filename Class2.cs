using System;

public class Test
{
    private int Mid;
    private int Final;
    // 建構子
    public Test(int Mid, int Final)
    {
        this.Mid = Mid;
        this.Final = Final;
    }
    // 存取方法
    public void SetMid(int Mid) { this.Mid = Mid; }
    public void SetFinal(int Final) { this.Final = Final; }
    public int GetMid() { return Mid; }
    public int GetFinal() { return Final; }
    // 物件方法: 取得平均成績
    public double GetAvg() { return (Mid + Final) / 2.0; }
}
