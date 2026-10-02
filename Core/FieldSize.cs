using System.ComponentModel;

namespace ClassLibrary1;

public enum FieldSize
{
    [Description("20 × 20")]
    Big,
    [Description("12 × 12")]
    Medium,
    [Description("9 × 9")]
    Small
}
