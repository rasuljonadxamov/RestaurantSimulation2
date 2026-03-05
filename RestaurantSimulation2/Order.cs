public abstract class Order {
    protected int quantity;
    public Order(int quantity) => this.quantity = quantity;
    public int GetQuantity() => quantity;
    public abstract string Cook();
}
