interface IFraction
{
    int Nominator { get; }
    int Denominator { get; }

    public double GetDouble()
    {
        return (double)Nominator / Denominator;
    }

    public void ChangeFraction(int nominator, int denominator)
    {
        
    }
}