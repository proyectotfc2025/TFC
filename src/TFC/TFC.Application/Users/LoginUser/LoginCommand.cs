using System.Windows.Input;
using TFC.Application.Abstractions.Messaging;

namespace TFC.Application.Users.LoginUser;


public record LoginCommand(string Email, string Password) : ICommand<string>;