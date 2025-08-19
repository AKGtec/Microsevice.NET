using Consul;

namespace ServiceB
{
    public static class ConsulExtensions
    {
        public static void RegisterWithConsul(this IApplicationBuilder app, IHostApplicationLifetime lifetime, IConfiguration config)
        {
            var consulClient = new ConsulClient(c => c.Address = new Uri("http://127.0.0.1:8500"));
            var registration = new AgentServiceRegistration()
            {
                ID = config["Service:Id"],
                Name = config["Service:Name"],
                Address = config["Service:Address"],
                Port = int.Parse(config["Service:Port"]),
                Check = new AgentServiceCheck
                {
                    HTTP = $"http://{config["Service:Address"]}:{config["Service:Port"]}/health",
                    Interval = TimeSpan.FromSeconds(10)
                }
            };

            consulClient.Agent.ServiceRegister(registration).Wait();

            lifetime.ApplicationStopping.Register(() =>
                consulClient.Agent.ServiceDeregister(registration.ID).Wait());
        }
    }
}
