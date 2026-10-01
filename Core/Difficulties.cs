using System.ComponentModel;

namespace ClassLibrary1;

public enum Difficulties
{
    [Description("10% мин")]
    Easy,
    [Description("15% мин")]
    Medium,
    [Description("20% мин")]
    Hard
}
