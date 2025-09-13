using Common;
using IdentityServer4.Models;
using IdentityServer4.Test;
using Microsoft.EntityFrameworkCore;
using HumanResource.Models;
using System.Security.Claims;
using UserIdentityServer.Models;

namespace UserIdentityServer
{
    public class Config
    {
        //public static IEnumerable<IdentityResource> IdentityResources =>
        //new List<IdentityResource>
        //{
        //    new IdentityResources.OpenId(),
        //    new IdentityResources.Profile(),
        //};
        public static IEnumerable<ApiResource> GetApiResources()
        {
            return new List<ApiResource>
            {
                 new ApiResource("userApi", "Server Helper API")
                {
                    Scopes = {new Scope("user")}
                },
                 new ApiResource("employeeApi", "Human Resource API")
                {
                    Scopes = {new Scope("employee")}
                }
            };
        }
        //public static IEnumerable<ApiResource> ApiResources()
        //{
        //    return new List<ApiResource>
        //    {
        //        new ApiResource("userApi", "My Resource API")
        //    };
        //}
        //public static IEnumerable<ApiScope> ApiScopes()
        //{
        //    return new List<ApiScope>
        //    {
        //        new ApiScope("user", "My API")
        //    };
        //}
        public static IEnumerable<Client> GetClients()
        {
            return new[]
            {
                // for public api
                new Client
                {
                    ClientId = "client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets =
                    {
                        new Secret("secret".Sha256())
                    },
                    AllowedScopes = { "user" }
                },
                new Client
                {
                    ClientId = "client1",
                    AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                    ClientSecrets =
                    {
                        new Secret("secret".Sha256())
                    },
                    AllowedScopes = { "user", "employee" }
                }
            };
        }
        public static List<TestUser> GetUsers()
        {
            UserDbContext dbContext = new UserDbContext();
            List<TestUser> testUsers = new List<TestUser>();
           // List<User> users = new List<User>();
            List<User> users = dbContext.User.AsNoTracking().ToList();
            foreach (User user in users)
            {
                TestUser testUser = new TestUser()
                {
                    SubjectId = user.UserRoles,
                    Username = user.Email,
                    Password = Encrypter.Decrypt(user.Password),
                    Claims = new[] { new Claim("id", Convert.ToString(user.Id)) }
                };
                testUsers.Add(testUser);
            }
            return testUsers;
        }

        //public static IEnumerable<IdentityResource> IdentityResources =>
        //    new[]
        //    {
        //        new IdentityResources.OpenId(),
        //       new IdentityResources.Profile(),
        //       new IdentityResource
        //       {
        //           Name = "role",
        //           UserClaims = new List<string> {"role"}
        //       }
        //    };
        // public static ApiScope ApiScopes =>
        //new List<ApiScope>
        //{
        //   new ApiScope("user");
        //};
        //public static IEnumerable<ApiResource> ApiResources =>
        //    new[]
        //    {
        //         new ApiResource("user", "My User API")
        //        {
        //            Scopes ={ "user" }
        //        }
        //new ApiResource("User")
        //{
        //    Scopes = new List<string>{"User.read", "User.write"},
        //    ApiSecrets = new List<Secret> {new Secret("ScopeSecret".Sha256())},
        //    UserClaims = new List<string> {"role"}
        //},
        // new ApiResource("GreenLeafServiceHelper")
        //{
        //    Scopes = new List<string>{ "GreenLeafServiceHelper.read", "GreenLeafServiceHelper.write"},
        //    ApiSecrets = new List<Secret> {new Secret("ScopeSecret".Sha256())},
        //    UserClaims = new List<string> {"role"}
        //}
        // };
        //public static IEnumerable<Client> Clients =>
        //    new List<Client>
        //    {
        //        new Client
        //        {
        //            ClientId = "client",
        //            //ClientName = "Client Credential Client",
        //            // no interactive user, use the clientid/secret for authentication
        //            AllowedGrantTypes = GrantTypes.ClientCredentials,

        //            // secret for authentication
        //            ClientSecrets =
        //            {
        //                new Secret("secret".Sha256())
        //            },

        //            // scopes that client has access to
        //            AllowedScopes = { "user" }
        //        }
        //    };
    }
}
