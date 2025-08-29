using Microsoft.AspNetCore.Http;
using Newtonsoft.Json; // Cần thiết cho việc serialize/deserialize đối tượng JSON

namespace shopbangiay.Extensions // RẤT QUAN TRỌNG: Namespace phải là tên_project.Extensions
{
    public static class SessionExtensions
    {
        // Phương thức mở rộng để lưu trữ đối tượng vào Session
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        // Phương thức mở rộng để lấy đối tượng từ Session
        public static T? GetObject<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            // Deserialize đối tượng. Trả về giá trị mặc định nếu chuỗi rỗng/null.
            return value == null ? default(T) : JsonConvert.DeserializeObject<T>(value);
        }
    }
}
