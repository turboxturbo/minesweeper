using System.ComponentModel;

namespace ClassLibrary1;

public enum FieldSize
{
    [Description("16 × 16")]
    Big,
    [Description("12 × 12")]
    Medium,
    [Description("9 × 9")]
    Small
}
