namespace OnlineShop.Web.DTO.Address;

public class UpdateAddressRequest
{
    public string AddressId { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
    public string PostalCode { get; set; }
}