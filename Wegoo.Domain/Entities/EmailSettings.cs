namespace Wegoo.Domain.Entities;

public class EmailSettings
{
    [MaxLength(255)]
    public string From { get; set; }

    [MaxLength(255)]
    public string SmtpServer { get; set; }

	public int Port { get; set; }

    [MaxLength(255)]
    public string Username { get; set; }

    [MaxLength(255)]
    public string Password { get; set; }

}