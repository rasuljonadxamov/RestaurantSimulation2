//using System;
//using System.Windows.Forms;

//public class Cook
//{
//    private int chickenPrepared = 0;
//    private int eggPrepared = 0;

//    public void SubmitChicken(int quantity)
//    {
//    }

//    public void PrepareChicken(int quantity)
//    {
//        chickenPrepared += quantity;
//    }

//    public void SubmitEgg(int quantity)
//    {
//    }

//    public void PrepareEgg(int quantity)
//    {
//        eggPrepared += quantity;
//    }

//    public int GetPreparedChicken() => chickenPrepared;
//    public int GetPreparedEgg() => eggPrepared;
//}

//public class ChickenOrder : Order
//{
//    public ChickenOrder(int quantity) : base(quantity)
//    {
//    }

//    public void CutUp()
//    {
//    }

//    public override void Cook()
//    {
//        CutUp();
//    }
//}

//public class Server
//{
//    private MenuItem[][] tableRequests = new MenuItem[8][];
//    private int currentCustomerIndex = 0;
//    private readonly Cook cook;

//    public Server(Cook cook)
//    {
//        this.cook = cook;
//        for (int i = 0; i < 8; i++)
//            tableRequests[i] = new MenuItem[0];
//    }

//    public void ReceiveRequest(int chickenQty, int eggQty, MenuItem drink)
//    {
//        if (currentCustomerIndex >= 8)
//            return;

//        int totalItems = chickenQty + eggQty + (drink == MenuItem.NoDrink ? 0 : 1);
//        MenuItem[] customerItems = new MenuItem[totalItems];

//        int pos = 0;

//        for (int i = 0; i < chickenQty; i++)
//            customerItems[pos++] = MenuItem.Chicken;

//        for (int i = 0; i < eggQty; i++)
//            customerItems[pos++] = MenuItem.Egg;

//        if (drink != MenuItem.NoDrink)
//            customerItems[pos] = drink;

//        tableRequests[currentCustomerIndex] = customerItems;
//        currentCustomerIndex++;
//    }

//    public void SendAllToCook()
//    {
//        int totalChicken = 0;
//        int totalEgg = 0;

//        for (int c = 0; c < currentCustomerIndex; c++)
//        {
//            foreach (MenuItem item in tableRequests[c])
//            {
//                if (item == MenuItem.Chicken) totalChicken++;
//                if (item == MenuItem.Egg) totalEgg++;
//            }
//        }

//        if (totalChicken > 0)
//        {
//            cook.SubmitChicken(totalChicken);
//            cook.PrepareChicken(totalChicken);
//        }

//        if (totalEgg > 0)
//        {
//            cook.SubmitEgg(totalEgg);
//            cook.PrepareEgg(totalEgg);
//        }
//    }

//    public string ServeAndGetResults()
//    {
//        string result = "";

//        int preparedChicken = cook.GetPreparedChicken();
//        int preparedEgg = cook.GetPreparedEgg();

//        int servedChicken = 0;
//        int servedEgg = 0;

//        for (int c = 0; c < currentCustomerIndex; c++)
//        {
//            int custChicken = 0;
//            int custEgg = 0;
//            string drinkStr = "no drink";

//            foreach (MenuItem item in tableRequests[c])
//            {
//                if (item == MenuItem.Chicken) custChicken++;
//                else if (item == MenuItem.Egg) custEgg++;
//                else if (item != MenuItem.Chicken && item != MenuItem.Egg)
//                    drinkStr = item.ToString();
//            }

//            result += $"Customer {c} is served {custChicken} chicken, {custEgg} egg, {drinkStr}\r\n";

//            servedChicken += custChicken;
//            servedEgg += custEgg;
//        }

//        result += "\r\nPlease enjoy your food!";

//        if (servedChicken != preparedChicken || servedEgg != preparedEgg)
//            result += "\r\n(Warning: food count mismatch detected)";

//        return result;
//    }
//}

//public class EggOrder : Order
//{
//    public EggOrder(int quantity) : base(quantity)
//    {
//    }

//    public void Crack()
//    {
//    }

//    public void Discard()
//    {
//    }

//    public override void Cook()
//    {
//        Crack();
//    }
//}

//public enum MenuItem
//{
//    Chicken,
//    Egg,
//    Tea,
//    CocaCola,
//    Pepsi,
//    NoDrink
//}

//public class Order
//{
//    protected int quantity;

//    public Order(int quantity)
//    {
//        this.quantity = quantity;
//    }

//    public int GetQuantity()
//    {
//        return quantity;
//    }

//    public virtual void Cook()
//    {
//    }

//    public void SubtractQuantity(int amount)
//    {
//        if (amount > 0 && amount <= quantity)
//            quantity -= amount;
//        else
//            quantity = 0;
//    }
//}


//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace RestaurantSimulation2
//{
//    public partial class Form1 : Form
//    {
//        private Cook cook;
//        private Server server;
//        private int customerCount = 0;

//        public Form1()
//        {
//            InitializeComponent();

//            cook = new Cook();
//            server = new Server(cook);

//            cmbDrink.Items.AddRange(new[] { "Tea", "Coca Cola", "Pepsi", "No drink" });
//            cmbDrink.SelectedIndex = 0;
//        }

//        private void label3_Click(object sender, EventArgs e)
//        {
//            Console.WriteLine("Hi label3_Click");
//        }

//        private void label4_Click(object sender, EventArgs e)
//        {
//            Console.WriteLine("Hi label4_Click");
//        }

//        private void btnReceive_Click(object sender, EventArgs e)
//        {
//            int ch = (int)nudChicken.Value;
//            int eg = (int)nudEgg.Value;

//            MenuItem drink;
//            switch (cmbDrink.SelectedItem.ToString())
//            {
//                case "Tea":
//                    drink = MenuItem.Tea;
//                    break;
//                case "Coca Cola":
//                    drink = MenuItem.CocaCola;
//                    break;
//                case "Pepsi":
//                    drink = MenuItem.Pepsi;
//                    break;
//                default:
//                    drink = MenuItem.NoDrink;
//                    break;
//            }

//            server.ReceiveRequest(ch, eg, drink);

//            customerCount++;
//            nudChicken.Value = 0;
//            nudEgg.Value = 0;
//            cmbDrink.SelectedIndex = 0;

//            MessageBox.Show($"Request received from customer {customerCount - 1}");
//        }

//        private void btnSend_Click_1(object sender, EventArgs e)
//        {
//            server.SendAllToCook();
//            MessageBox.Show("All requests sent to Cook and prepared.");
//        }

//        private void btnServe_Click_1(object sender, EventArgs e)
//        {
//            txtResults.Text = server.ServeAndGetResults();
//        }

//    }
//}


