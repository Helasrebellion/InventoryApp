namespace InventoryApp.Models
{
    public static class IdGenerator
    {
        private static int _nextPartId = 1;
        private static int _nextProductId = 1;

        public static int NextPartId() => _nextPartId++;
        public static int NextProductId() => _nextProductId++;
    }
}
