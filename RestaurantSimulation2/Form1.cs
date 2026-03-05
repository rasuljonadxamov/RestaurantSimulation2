using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestaurantSimulation2
{
    public partial class Form1 : Form
    {
        private Cook cook;
        private Server server;
        private int customerCount = 0;

        public Form1()
        {
            InitializeComponent();

            cook = new Cook();
            server = new Server(cook);

            cmbDrink.Items.AddRange(new[] { "Tea", "Coca Cola", "Pepsi", "No drink" });
            cmbDrink.SelectedIndex = 0;
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Hi label3_Click");
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Hi label4_Click");
        }

        private void btnReceive_Click(object sender, EventArgs e)
        {
            int ch = (int)nudChicken.Value;
            int eg = (int)nudEgg.Value;

            MenuItem drink;
            switch (cmbDrink.SelectedItem.ToString())
            {
                case "Tea":
                    drink = MenuItem.Tea;
                    break;
                case "Coca Cola":
                    drink = MenuItem.CocaCola;
                    break;
                case "Pepsi":
                    drink = MenuItem.Pepsi;
                    break;
                default:
                    drink = MenuItem.NoDrink;
                    break;
            }

            server.ReceiveRequest(ch, eg, drink);

            customerCount++;
            nudChicken.Value = 0;
            nudEgg.Value = 0;
            cmbDrink.SelectedIndex = 0;

            MessageBox.Show($"Request received from customer {customerCount - 1}");
        }

        private void btnSend_Click_1(object sender, EventArgs e)
        {
            server.SendAllToCook();
            MessageBox.Show("All requests sent to Cook and prepared.");
        }

        private void btnServe_Click_1(object sender, EventArgs e)
        {
            txtResults.Text = server.ServeAndGetResults();
        }

    }
}
