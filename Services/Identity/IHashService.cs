namespace Blog.Services.Identity;

public interface IHashService
{
    string Hash(string password);
}
