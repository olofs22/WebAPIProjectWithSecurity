using FluentValidation;
using WebAPIProjectWithSecurity.DTO;
using WebAPIProjectWithSecurity.Models;

namespace WebAPIProjectWithSecurity.Services
{
    public class CreateItemRequestValidator : AbstractValidator<ItemCreateDTO> //fluentvalidation class that sets rules for different attributes
    {
        public CreateItemRequestValidator() //validator for creating a tournament, Title has to be minimum 3 characters and startdate has to be in the future, cant be past time
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MinimumLength(3);
        }
    }
}
