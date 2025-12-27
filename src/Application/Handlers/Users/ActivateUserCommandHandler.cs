using Application.Commands.Users;
using Application.DTOs;
using Application.Mappings;
using Domain.Exceptions;
using Domain.Interfaces;
using MediatR;

namespace Application.Handlers.Users;

/// <summary>
/// Handler for ActivateUserCommand
/// </summary>
public class ActivateUserCommandHandler : IRequestHandler<ActivateUserCommand, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> Handle(ActivateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken);
        if (user == null)
        {
            throw new EntityNotFoundException(nameof(Domain.Entities.User), request.Id);
        }

        user.Activate();
        await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.ToDto();
    }
}

