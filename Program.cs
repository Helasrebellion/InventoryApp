using System;
using System.Windows.Forms;
using InventoryApp.Models;
using InventoryApp.Forms;

namespace InventoryApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Seed some sample data so grids are not empty on first run.
            SeedData();

            Application.Run(new MainForm());
        }

        private static void SeedData()
        {
            var p1 = new Inhouse { PartID = IdGenerator.NextPartId(), Name = "Wheel", InStock = 15, Price = 12.11m, Min = 1, Max = 25, MachineID = 101 };
            var p2 = new Outsourced { PartID = IdGenerator.NextPartId(), Name = "Seat", InStock = 10, Price = 8.50m, Min = 1, Max = 20, CompanyName = "Acme Co." };
            var p3 = new Inhouse { PartID = IdGenerator.NextPartId(), Name = "Frame", InStock = 5, Price = 35.00m, Min = 1, Max = 10, MachineID = 202 };

            Inventory.addPart(p1);
            Inventory.addPart(p2);
            Inventory.addPart(p3);

            var prod = new Product
            {
                ProductID = IdGenerator.NextProductId(),
                Name = "Bicycle",
                InStock = 3,
                Price = 199.99m,
                Min = 1,
                Max = 10
            };
            prod.addAssociatedPart(p1);
            prod.addAssociatedPart(p2);

            Inventory.addProduct(prod);
        }
    }
}
