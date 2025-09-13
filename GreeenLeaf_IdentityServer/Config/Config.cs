using IdentityServer4.Models;

namespace GreeenLeaf_IdentityServer.Config
{
    public class Config
    {
        public static IEnumerable<IdentityResource> GetIdentityResources()
        {
            return new List<IdentityResource>
            {
                new IdentityResources.OpenId(),
                new IdentityResources.Profile(),
                new IdentityResources.Email(),
            };
        }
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
                },
                 new ApiResource("externalAccessApi", "External Access API")
                {
                    Scopes = {new Scope("externalAccess")}
                }
            };
        }
        public static IEnumerable<Client> GetClients()
        {
            return new[]
            {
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
                },
                new Client
                {
                    ClientId = "externalVisitor",
                    AllowedGrantTypes = GrantTypes.Implicit,
                    ClientSecrets =
                    {
                        new Secret("secret".Sha256())
                    },
                    AllowedScopes = { "externalAccess" }
                }
            };
        }
    }
}
