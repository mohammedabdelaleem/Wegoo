namespace Wegoo.Domain.Entities;
public class SimpleEntity
{
	public int Id { get; set; }

    [MaxLength(255)]
    public string Name { get; set; }
}
