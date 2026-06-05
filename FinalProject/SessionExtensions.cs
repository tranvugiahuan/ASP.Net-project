using Microsoft.AspNetCore.Http;
using Newtonsoft.Json; // Đây là thư viện bạn vừa cài xong

namespace FinalProject
{
    
    public static class SessionExtensions
    {

        public static void Set<T>(this ISession session, string key, T value)
        {
   
            var jsonString = JsonConvert.SerializeObject(value);

    
            session.SetString(key, jsonString);
        }


        public static T? Get<T>(this ISession session, string key)
        {
          
            var value = session.GetString(key);

            return value == null ? default : JsonConvert.DeserializeObject<T>(value);
        }
    }
}