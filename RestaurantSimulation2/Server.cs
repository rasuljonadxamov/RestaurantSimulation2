public class Server {
    private MenuItem[][] tableRequests = new MenuItem[8][];
    private int currentCustomerIndex = 0;
    private readonly Cook cook;
    private Order chickenOrderResult;
    private Order eggOrderResult;

    public Server(Cook cook) {
        this.cook = cook;
        for (int i = 0; i < 8; i++) tableRequests[i] = new MenuItem[0];
    }

    public void ReceiveRequest(int chickenQty, int eggQty, MenuItem drink) {
        if (currentCustomerIndex >= 8) return;
        int totalItems = chickenQty + eggQty + (drink == MenuItem.NoDrink ? 0 : 1);
        MenuItem [] items = new MenuItem[totalItems];
        int p = 0;
        for (int i = 0; i < chickenQty; i++) items[p++] = MenuItem.Chicken;
        for (int i = 0; i < eggQty; i++) items[p++] = MenuItem.Egg;
        if (drink != MenuItem.NoDrink) items[p] = drink;
        tableRequests [currentCustomerIndex] = items;
        currentCustomerIndex ++;
    }

    public void SendAllToCook() {
        int totalCh = 0, totalEg = 0;

        for (int i = 0; i < currentCustomerIndex; i++) {
            foreach (MenuItem item in tableRequests[i]) {
                if (item == MenuItem.Chicken) totalCh++;
                if (item == MenuItem.Egg) totalEg++;
            }
        }

        if (totalCh > 0) {
            chickenOrderResult = cook.Submit(totalCh, MenuItem.Chicken);
            cook.Prepare(chickenOrderResult);
        }

        if (totalEg > 0) {
            eggOrderResult = cook.Submit(totalEg, MenuItem.Egg);
            cook.Prepare(eggOrderResult);
        }
    }

    public string ServeAndGetResults() {
        string result = "";

        for (int i = 0; i < currentCustomerIndex; i++) {
            int ch = 0, eg = 0;
            string dr = "no drink";

            foreach (var item in tableRequests[i]) {
                if (item == MenuItem.Chicken) ch++;
                else if (item == MenuItem.Egg) eg++;
                else dr = item.ToString();
            }

            result += $"Customer {i} is served {ch} chicken, {eg} egg, {dr}\r\n";
        }

        return result + "\r\nPlease enjoy your food!";
    }
}
