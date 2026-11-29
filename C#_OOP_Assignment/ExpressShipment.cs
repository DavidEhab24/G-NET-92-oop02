using C__OOP_Assignment;

internal class ExpressShipment : StandardShipment
{
    private string expCode;
    private string expDesc;
    private decimal expWeight;
    private decimal expFee;
    private decimal expExtraFee;

    public ExpressShipment(string expCode, string expDesc, decimal expWeight, decimal expFee, decimal expExtraFee)
    {
        this.expCode = expCode;
        this.expDesc = expDesc;
        this.expWeight = expWeight;
        this.expFee = expFee;
        this.expExtraFee = expExtraFee;
    }
}