namespace PayTrakWeb.Common.Constants;

public static class ComponentMasterLookupConstants
{
    public static class ComponentType
    {
        public const int Earning = 1;
        public const int Deduction = 2;
        public const int Others = 3;
    }

    public static class DataType
    {
        public const int Number = 1;
        public const int Boolean = 2;
        public const int String = 3;
    }

    public static class CalculationType
    {
        public const int Fixed = 1;
        public const int Formula = 2;
        public const int Variable = 3;
    }

    public static class RoundOffTo
    {
        public const string Lower = "LO";
        public const string Higher = "HI";
        public const string Nearest = "NE";
        public const string None = "NO";
    }
}
