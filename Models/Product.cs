using System.ComponentModel;

namespace InventoryApp.Models
{
    public class Product
    {
        public BindingList<Part> AssociatedParts { get; } = new BindingList<Part>();

        public int ProductID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int InStock { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }

        public void addAssociatedPart(Part part) => AssociatedParts.Add(part);

        public bool removeAssociatedPart(int partID)
        {
            var p = lookupAssociatedPart(partID);
            if (p == null) return false;
            AssociatedParts.Remove(p);
            return true;
        }

        public Part lookupAssociatedPart(int partID)
        {
            foreach (var p in AssociatedParts)
                if (p.PartID == partID) return p;
            return null;
        }
    }
}
