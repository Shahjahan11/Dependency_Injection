using System.Security.Cryptography.X509Certificates;

public class UserService
{
    private readonly IUserRepository _repo;
    public UserService(IUserRepository repo)
    {
        _repo=repo;
    }
    public void PrintUser()
    {
        Console.WriteLine(_repo.GetUser());
    }
}