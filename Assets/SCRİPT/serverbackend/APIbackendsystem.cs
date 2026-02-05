//using UnityEngine;
//using System.Collections;
//using System.Net.Http;
//using System.Text;
//using System.Threading.Tasks;
//using Newtonsoft.Json;

//public class APIManager : MonoBehaviour
//{
//    private static readonly string BASE_URL = ""; // Sunucunun IP adresi

//    public static async Task RegisterUser(string username, string email)
//    {
//        using (HttpClient client = new HttpClient())
//        {
//            var data = new { username, email };
//            string jsonData = JsonConvert.SerializeObject(data);
//            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

//            HttpResponseMessage response = await client.PostAsync($"{BASE_URL}/register", content);
//            string result = await response.Content.ReadAsStringAsync();
//            Debug.Log(result);
//        }
//    }

//    public static async Task UpdateScore(string email, int score)
//    {
//        using (HttpClient client = new HttpClient())
//        {
//            var data = new { email, score };
//            string jsonData = JsonConvert.SerializeObject(data);
//            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

//            HttpResponseMessage response = await client.PostAsync($"{BASE_URL}/update-score", content);
//            string result = await response.Content.ReadAsStringAsync();
//            Debug.Log(result);
//        }
//    }

//    public static async Task GetLeaderboard()
//    {
//        using (HttpClient client = new HttpClient())
//        {
//            HttpResponseMessage response = await client.GetAsync($"{BASE_URL}/leaderboard");
//            string result = await response.Content.ReadAsStringAsync();
//            Debug.Log(result);
//        }
//    }
//}


