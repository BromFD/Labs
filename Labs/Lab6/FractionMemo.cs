class FractionMemo : IFraction
{
    private IFraction _fraction;
    private double? _cachedValue;

    public int Nominator => _fraction.Nominator;
    public int Denominator => _fraction.Denominator;

    public FractionMemo(IFraction fraction)
    {
        _fraction = fraction;
    }

    public double GetDouble()
    {
        return _cachedValue ??= _fraction.GetDouble();;
    }

    public void ChangeFraction(int nominator, int denominator)
    {
        _fraction.ChangeFraction(nominator, denominator);
        _cachedValue = null;
    }
}