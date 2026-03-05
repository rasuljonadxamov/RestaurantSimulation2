public class Cook
{
    public Order Submit(int quantity, MenuItem item)
    {
        if (item == MenuItem.Chicken) return new ChickenOrder(quantity);
        if (item == MenuItem.Egg) return new EggOrder(quantity);
        return null;
    }

    public void Prepare(Order order)
    {
        if (order != null)
        {
            order.Cook();
        }
    }
}