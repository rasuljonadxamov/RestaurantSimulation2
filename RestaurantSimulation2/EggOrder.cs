using System;

public class EggOrder : Order
{
    private int? quality;
    private static int instanceCount = 0;
    private static Random rand = new Random();

    public EggOrder(int quantity) : base(quantity)
    {
        instanceCount++;
        // Requirement: Quality null every 2nd, 4th, etc.
        if (instanceCount % 2 == 0) quality = null;
        else quality = rand.Next(1, 101);
    }

    public int? GetQuality() => quality;

    public void Crack()
    {
        // Exception if quality is low (simulates rotten)
        if (quality.HasValue && quality < 25)
            throw new Exception("Rotten egg detected!");
    }

    public void DiscardShell() { /* Logic for shell disposal */ }

    public override string Cook()
    {
        bool rottenFound = false;
        for (int i = 0; i < quantity; i++)
        {
            try
            {
                Crack();
            }
            catch (Exception)
            {
                rottenFound = true;
            }
            finally
            {
                DiscardShell(); // Always discard shell
            }
        }
        return $"Cooked {quantity} eggs. " + (rottenFound ? "Warning: Rotten found!" : "All good.");
    }
}