namespace AcademyCore.API.Repositories
{
    public interface ITokenRepository
    {
        string CreateJwtToken(string email, string role);
    }
}