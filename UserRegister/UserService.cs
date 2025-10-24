namespace UserRegister;

public class UserService
{
    private User[] users;

    public UserService()
    {

        users = new User[]
        {
                new User(1, "Samaya", "samaya20@mail.com"),
                new User(2, "RamziTeacher", "ramzi@mail.com"),       //Static userler
                new User(3, "VilayatTeacher", "vilayat@mail.com"),
                new User(4, "Laman", "laman17@mail.com"),
                new User(5, "Nigar", "nigar16@mail.com")
        };
    }


    public void Create()
    {
        Console.WriteLine(" Yeni user qeydiyyatı");

        Console.Write("Ad: ");
        string name = Console.ReadLine();

        Console.Write("Email: ");                        //New user add elemek ucun
        string email = Console.ReadLine();

        int id;
        while (true)
        {
            Console.Write("Id daxil et: ");
            id = Convert.ToInt32(Console.ReadLine());

            if (GetById(id) == null)
            {
                break;
            }
            else
            {
                Console.WriteLine("Bu Id  var başqa Id daxil et.");
                
            }
        }

        User user = new User(id, name, email);
        Create(user);
        Console.WriteLine(" User add olundu!");
    }

    //Yeni user add 
    public void Create(User user)
    {
        if (GetById(user.Id) != null)
        {
            Console.WriteLine(" Bu Id  var, add olunmadı.");
            return;
        }

        User[] newUsers = new User[users.Length + 1];
        for (int i = 0; i < users.Length; i++)            //Useri array-ə əlavə etmək
            newUsers[i] = users[i];

        newUsers[newUsers.Length - 1] = user;
        users = newUsers;
    }


    public User GetById(int id)
    {
        for (int i = 0; i < users.Length; i++)
        {
            if (users[i].Id == id)
            {
                return users[i];
            }
        }

        return null;
    }


    public void GetAll()
    {
        Console.WriteLine("Bütün userler:");

        for (int i = 0; i < users.Length; i++)
        {
            Console.WriteLine($"Id: {users[i].Id}, Ad: {users[i].FirstName}, Email: {users[i].Email}");
        }
    }


    public void Delete(int id)
    {
        if (GetById(id) == null)
        {
            Console.WriteLine(" Bele Id-li user tapılmadı.");     //  useri sil
            return;
        }

        User[] newUsers = new User[users.Length - 1];
        int index = 0;

        for (int i = 0; i < users.Length; i++)
        {
            if (users[i].Id != id)
            {
                newUsers[index] = users[i];
                index++;
            }
        }

        users = newUsers;
        Console.WriteLine("Userr sen getdinn bloka!");
    }
}