using Newtonsoft.Json;
using UmranDeviceTransfer.Model.Login;
using UmranDeviceTransfer.Repository.Base;

namespace UmranDeviceTransfer.Repository.Login
{
    public class LoginRepository: BaseRepository<LoginRepository>
    {
        public LoginResponse Login(LoginRequest model)
        {
            LoginResponse loginResponse = new LoginResponse();  

            Core.HttpClients.CoreHttpClient httpClient = new Core.HttpClients.CoreHttpClient();
            string jsonlogin = @"{
            ""telephone"": """ + model.CepNo.Replace("(", "").Replace(")", "").Replace(" ", "") + @""",
            ""password"": """ + model.Sifre + @"""
            }";
            var result = httpClient.PostAsync(@"https://umram.online/api/create-token", jsonlogin);
            var data = JsonConvert.DeserializeObject<LoginResponse>(result.Result.ToString());
            return data;
        }
    }
}
