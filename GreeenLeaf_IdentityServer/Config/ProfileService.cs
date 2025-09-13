using Common.EntityModels;
using CommonBLL;
using GreeenLeaf_IdentityServer.Repository;
using IdentityServer4.Models;
using IdentityServer4.Services;
using System.Security.Claims;

namespace GreeenLeaf_IdentityServer.Config
{
    public class ProfileService : IProfileService
    {
        private readonly IRepository<User> _userRepository;

        public ProfileService(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task GetProfileDataAsync(ProfileDataRequestContext context)
        {
            try
            {
                if (!string.IsNullOrEmpty(context.Subject.Identity.Name))
                {
                    var user = await _userRepository.FilterOneAsync(x => x.Email == context.Subject.Identity.Name);

                    if (user != null)
                    {
                        var claims = ResourceOwnerPasswordValidator.GetUserClaims(user);
                        context.IssuedClaims = claims.Where(x => context.RequestedClaimTypes.Contains(x.Type)).ToList();
                    }
                }
                else
                {
                    var userId = context.Subject.Claims.FirstOrDefault(x => x.Type == "id");

                    if (!string.IsNullOrEmpty(userId?.Value) && long.Parse(userId.Value) > 0)
                    {
                        var user = await _userRepository.GetAsync(long.Parse(userId.Value));

                        if (user != null)
                        {
                            context.IssuedClaims = new List<Claim> { new Claim("id", Convert.ToString(user.Id)) };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }
        public async Task IsActiveAsync(IsActiveContext context)
        {
            try
            {
                var userId = context.Subject.Claims.FirstOrDefault(x => x.Type == "id");

                if (!string.IsNullOrEmpty(userId?.Value) && long.Parse(userId.Value) > 0)
                {
                    var user = await _userRepository.FilterOneAsync(x => x.Id == long.Parse(userId.Value) && x.Status == (byte)Status.Active);

                    if (user == null)
                        context.IsActive = false;
                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}
