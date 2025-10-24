namespace UserRegister;

public class Program
{
    static void Main(string[] args)
    {

        UserService service = new UserService();

        /*Console.WriteLine(" Bütün userleri  goster");
        service.GetAll();*/

        Console.WriteLine("Yeni user elave et");
        service.Create();

        /*Console.WriteLine("3. Id ile user tap");
        Console.Write("Id daxil et: ");
        int id = Convert.ToInt32(Console.ReadLine());
        var user = service.GetById(id);
        if (user != null)
        {
            Console.WriteLine($"Tapıldı: {user.FirstName} - {user.Email}");
        }
        else
        { 
        Console.WriteLine("User tapılmadı.");
        }*/
       /* Console.WriteLine("User sil");

        Console.Write("Silinecek userin Id-sini daxil ed: ");
        int deleteId = Convert.ToInt32(Console.ReadLine());
        service.Delete(deleteId);
*/


    }
}

