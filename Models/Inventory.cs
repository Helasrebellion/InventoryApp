using System.ComponentModel;

namespace InventoryApp.Models
{
    public static class Inventory
    {
        public static BindingList<Product> Products { get; } = new BindingList<Product>();
        public static BindingList<Part> AllParts { get; } = new BindingList<Part>();

        public static void addProduct(Product product) => Products.Add(product);

        public static bool removeProduct(int productID)
        {
            var p = lookupProduct(productID);
            if (p == null) return false;
            Products.Remove(p);
            return true;
        }

        public static Product lookupProduct(int productID)
        {
            foreach (var p in Products)
                if (p.ProductID == productID) return p;
            return null;
        }

        public static void updateProduct(int index, Product product) => Products[index] = product;

        public static void addPart(Part part) => AllParts.Add(part);

        public static bool deletePart(Part part) => AllParts.Remove(part);

        public static Part lookupPart(int partID)
        {
            foreach (var p in AllParts)
                if (p.PartID == partID) return p;
            return null;
        }

        public static void updatePart(int index, Part part) => AllParts[index] = part;
    }
}
