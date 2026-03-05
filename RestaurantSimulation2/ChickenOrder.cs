using System;

public class ChickenOrder : Order
{
    public ChickenOrder(int quantity) : base(quantity) { }

    public void CutUp() {
        Console.WriteLine("CutUp");
    }

    public override string Cook()
    {
        for (int i = 0; i < quantity; i++)
        {
            CutUp();
        }
        return $"Cooked {quantity} chicken(s).";
    }
}