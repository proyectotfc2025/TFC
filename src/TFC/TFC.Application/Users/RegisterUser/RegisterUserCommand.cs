using TFC.Application.Abstractions.Messaging;

namespace TFC.Application.Users.RegisterUser;

public sealed record RegisterUserCommand(
    string Email, 
    string Nombre, 
    string Apellidos, 
    string Password) : ICommand<Guid>;