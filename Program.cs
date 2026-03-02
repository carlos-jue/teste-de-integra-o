using Projeto_CSharp_Integracao.Services;

var service = new UserService();

var users = await service.GetUsersAsync();

foreach (var user in users)
{
    Console.WriteLine($"Nome: {user.name} | Email: {user.email}");
}