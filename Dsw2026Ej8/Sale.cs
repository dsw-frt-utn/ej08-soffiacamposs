namespace Dsw2026Ej8
{
    internal class Sale
    {
        private decimal amount;

        public decimal GetAmount()
        {
            return amount;
        }

        public void SetAmount(decimal amount)
        {
            this.amount = amount;
        }

        public virtual decimal CalculateTotal()
        {
            return amount;
        }
    }
}