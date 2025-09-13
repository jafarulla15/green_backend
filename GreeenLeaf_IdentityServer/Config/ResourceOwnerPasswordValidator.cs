using Common.EntityModels;
using CommonBLL;
using GreeenLeaf_IdentityServer.Repository;
using IdentityModel;
using IdentityServer4.Models;
using IdentityServer4.Validation;
using System.Security.Claims;

namespace GreeenLeaf_IdentityServer.Config
{
    public class ResourceOwnerPasswordValidator : IResourceOwnerPasswordValidator
    {
        private readonly IRepository<User> _userRepository;

        public ResourceOwnerPasswordValidator(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task ValidateAsync(ResourceOwnerPasswordValidationContext context)
        {
            try
            {
                User user = await _userRepository.FilterOneAsync(x => x.Email == context.UserName);
                if (user != null)
                {
                    if (user.Password == Encrypter.Encrypt(context.Password))
                    {
                        context.Result = new GrantValidationResult(
                            subject: user.Id.ToString(),
                            authenticationMethod: "custom",
                            claims: GetUserClaims(user));

                        return;
                    }
                    context.Result = new GrantValidationResult(TokenRequestErrors.InvalidGrant, "Please insert your correct password!");
                    return;
                }
                context.Result = new GrantValidationResult(TokenRequestErrors.InvalidGrant, "Please insert a valid user ID!");
                return;
            }
            catch (Exception ex)
            {
                context.Result = new GrantValidationResult(TokenRequestErrors.InvalidGrant, "Invalid username or password");
            }
        }
        public static Claim[] GetUserClaims(User user)
        {
            return new Claim[]
            {
            new Claim("id", user.Id.ToString() ?? ""),
            new Claim(JwtClaimTypes.Name, user.FullName  ?? ""),
            new Claim(JwtClaimTypes.Email, user.Email  ?? ""),
            new Claim(JwtClaimTypes.Role, user.UserRoles)
            };
        }
    }
}
