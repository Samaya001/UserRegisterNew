namespace UserRegister;
public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string Email { get; set; }

    public User(int id, string firstName, string email)
    {
        Id = id;
        FirstName = firstName;
        Email = email;
    }
}



