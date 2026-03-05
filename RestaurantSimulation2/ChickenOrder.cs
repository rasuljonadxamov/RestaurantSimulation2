public class ChickenOrder : Order
{
    public ChickenOrder(int quantity) : base(quantity) { }

    public void CutUp() { /* Logic for cutting */ }

    public override string Cook()
    {
        for (int i = 0; i < quantity; i++)
        {
            CutUp();
        }
        return $"Cooked {quantity} chicken(s).";
    }
}