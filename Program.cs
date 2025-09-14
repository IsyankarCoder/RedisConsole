using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;


var builder = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();


var configuration = builder.Build();

var mySettingValue = configuration.GetValue<string>("ConnectionStrings:Redis");
Console.WriteLine($"MySetting: {mySettingValue}");


var cache = new RedisCache(new  RedisCacheOptions
{
    Configuration = mySettingValue
      
});


var name = GetByUsername("volkantolkan", "Samsun55");
Console.WriteLine($"Name from Redis Cache: {name}");


Console.ReadLine();

string GetByUsername(string username,string value)
{
    var user = cache.GetString(username);
    if(user is null)
    {
        user = $"User_{value}";
        cache.SetString(username, user);
    }
    return user;

}


