namespace C__OOP_Assignment
{
    internal class InternationalShipment : StandardShipment
    {
        private string intlCode;
        private string intlDesc;
        private decimal intlWeight;
        private decimal intlFee;
        private string intlCountry;
        private decimal intlCustomsFee;

        public InternationalShipment(string intlCode, string intlDesc, decimal intlWeight, decimal intlFee, string intlCountry, decimal intlCustomsFee)
        {
            this.intlCode = intlCode;
            this.intlDesc = intlDesc;
            this.intlWeight = intlWeight;
            this.intlFee = intlFee;
            this.intlCountry = intlCountry;
            this.intlCustomsFee = intlCustomsFee;
        }
    }
}