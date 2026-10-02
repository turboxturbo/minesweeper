namespace MinesweeperDesktop.DTO_s;

public class AuthReq
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class AuthResp
{
    public bool Status { get; set; } 
    public int UserId { get; set; }
    public string Message { get; set; } = string.Empty;
}
