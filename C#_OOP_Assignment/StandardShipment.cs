namespace C__OOP_Assignment
{
    internal class StandardShipment
    {
        private string stdCode;
        private string stdDesc;
        private decimal stdWeight;
        private decimal stdFee;

        public StandardShipment(string stdCode, string stdDesc, decimal stdWeight, decimal stdFee)
        {
            this.stdCode = stdCode;
            this.stdDesc = stdDesc;
            this.stdWeight = stdWeight;
            this.stdFee = stdFee;
        }
    }
}