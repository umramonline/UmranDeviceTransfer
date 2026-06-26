using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace UmranDeviceTransfer.Core.HttpClients
{
    public class CoreHttpClient
    {
        private readonly string _defaultContentType;
        private readonly string _bearerToken;

        public CoreHttpClient(string defaultContentType = "application/json", string bearerToken = "")
        {
         
            _defaultContentType = defaultContentType;
            _bearerToken = bearerToken; // Token buradan alınacak

        }


        private async Task<HttpWebRequest> CreateRequest(string url, HttpMethod method, HttpContent content = null)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = method.Method;
            if (!string.IsNullOrEmpty(_bearerToken))
            {
                request.Headers.Add("Authorization", $"Bearer {_bearerToken}");
            }

            if (content != null)
            {
                request.ContentType = content.Headers.ContentType.MediaType;

                using (Stream requestStream = await request.GetRequestStreamAsync().ConfigureAwait(false))
                {
                    await content.CopyToAsync(requestStream);
                }
            }
            else
            {
                request.ContentType = _defaultContentType;
            }



            return request;
        }

        public async Task<string> PostAsync(string url, string jsondata)
        {
            try
            {
                var request = CreateRequest(url, HttpMethod.Post);


                byte[] dataBytes = System.Text.Encoding.UTF8.GetBytes(jsondata);

                request.Result.ContentLength = dataBytes.Length;

                using (Stream requestStream = request.Result.GetRequestStream())
                {
                    requestStream.Write(dataBytes, 0, dataBytes.Length);
                }


                using (HttpWebResponse response = (HttpWebResponse)request.Result.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    var read = reader.ReadToEndAsync().Result;
                    reader.Close();
                    response.Close();
                    return read;
                }
            }
            catch (WebException ex)
            {

                if (ex.Response is HttpWebResponse errorResponse)
                {
                    using (Stream errorStream = errorResponse.GetResponseStream())
                    using (StreamReader errorReader = new StreamReader(errorStream))
                    {
                        string errorBody = errorReader.ReadToEnd();
                        return errorBody;

                    }
                }
                else
                {
                    using (StreamReader errorReader = new StreamReader(""))
                    {
                        errorReader.ReadToEnd();
                        return await errorReader.ReadToEndAsync();

                    }
                }
            }

        }
        public async Task<string> PostAsync(string url, HttpContent content)
        {
            try
            {
                var request = CreateRequest( url, HttpMethod.Post, content);
                using (HttpWebResponse response = (HttpWebResponse)request.Result.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    var read = reader.ReadToEndAsync().Result;
                    reader.Close();
                    response.Close();
                    return read;
                }
            }
            catch (WebException ex)
            {

                if (ex.Response is HttpWebResponse errorResponse)
                {
                    using (Stream errorStream = errorResponse.GetResponseStream())
                    using (StreamReader errorReader = new StreamReader(errorStream))
                    {
                        string errorBody = errorReader.ReadToEnd();
                        return errorBody;

                    }
                }
                else
                {
                    using (StreamReader errorReader = new StreamReader(""))
                    {
                        errorReader.ReadToEnd();
                        return await errorReader.ReadToEndAsync();

                    }
                }
            }

        }


    }
}
