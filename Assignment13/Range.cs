namespace Assignment13;

public class Range<T>where T: IComparable<T>
{
    public Range(T minimumValue, T maximunValue)
    {
        MinimumValue = minimumValue;
        MaximumValue = maximunValue;
    }

    public T MinimumValue { get; set; }
    public T MaximumValue { get; set; }

    public bool IsInRange(T value)
    {
        return value.CompareTo(MinimumValue) >= 0 && value.CompareTo(MaximumValue) <= 0;
    }
    
    public double Length()
    {
        try
        {
            double minValue = Convert.ToDouble(MinimumValue);
            double maxValue = Convert.ToDouble(MaximumValue);
            return maxValue - minValue;
        }
        catch
        {
            throw new InvalidOperationException("Length can only be calculated for numeric types.");
        }
    }
}
    
    
