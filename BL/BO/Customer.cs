namespace BO;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsClubMember { get; set; }

    public override string ToString() => this.ToStringProperty();
}
