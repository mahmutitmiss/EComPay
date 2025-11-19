using System;

namespace EComPay.Domain.Exceptions
{
    public sealed class StockShortageException : BusinessRuleException
    {
        public string ItemId { get; }
        public int Needed { get; }
        public int InStock { get; }

        public StockShortageException(string itemId, int needed, int inStock)
            : base($"Not enough inventory for '{itemId}'. Needed {needed}, available {inStock}.")
        {
            ItemId = itemId;
            Needed = needed;
            InStock = inStock;
        }
    }
}
