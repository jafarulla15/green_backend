using Microsoft.Extensions.Configuration;
using System;

namespace CommonBLL
{
    public static class AppServicesHelper
    {
        static IConfiguration services = null;
        /// <summary>
        /// Provides static access to the framework's services provider
        /// </summary>
        public static IConfiguration Services
        {
            get { return services; }
            set
            {
                if (services != null)
                {
                    throw new Exception("Can't set once a value has already been set.");
                }
                services = value;
            }
        }
        /// <summary>
        /// Provides static access to the current HttpContext
        /// </summary>
        //public static HttpContext HttpContext_Current
        //{
        //    get
        //    {
        //        IHttpContextAccessor httpContextAccessor = services.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
        //        return httpContextAccessor?.HttpContext;
        //    }
        //}
        ////crate an instance of IHostingEnvironment
        //public static IHostingEnvironment HostingEnvironment
        //{
        //    get
        //    {
        //        return services.GetService(typeof(IHostingEnvironment)) as IHostingEnvironment;
        //    }
        //}

        ///// <summary>
        ///// Configuration settings from appsetting.json.
        ///// </summary>
        //public static MongoDbSettings Config
        //{
        //    get
        //    {
        //        //This works to get file changes.
        //        var s = services.GetService(typeof(IOptionsMonitor<MongoDbSettings>)) as IOptionsMonitor<MongoDbSettings>;
        //        MongoDbSettings config = s.CurrentValue;

        //        return config;
        //    }
        //}
    }
}
