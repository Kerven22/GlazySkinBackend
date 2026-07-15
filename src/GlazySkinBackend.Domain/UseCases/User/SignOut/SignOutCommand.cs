using GlazySkin.Domain.Authentication;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.SignOut;

public record SignOutCommand():IRequest;