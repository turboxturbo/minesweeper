using System.ComponentModel;

namespace ClassLibrary1;

public enum Timers
{
    [Description("10 минут")]
    TenMinutes,
    [Description("20 минут")]
    TwentyMinutes,
    [Description("40 минут")]
    FortyMinutes
}