using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool
{
    internal class FileUploader
    {
        private readonly HttpClient _httpClient;

        public FileUploader()
        {
            _httpClient = new HttpClient();
        }

        public async Task<string> UploadFileAsync(string url,string deviceId, string filePath)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            if (string.IsNullOrEmpty(url))
                throw new ArgumentException("URL cannot be null or empty.", nameof(url));

            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException("File not found.", filePath);
            // 检查文件扩展名是否为 CSV
            if (Path.GetExtension(filePath).ToLower() != ".csv")
                throw new ArgumentException("The file must be a CSV file.", nameof(filePath));
            using (MultipartFormDataContent form = new MultipartFormDataContent())
            {
                byte[] fileBytes = File.ReadAllBytes(filePath);
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("text/csv");

                form.Add(fileContent, "file", Path.GetFileName(filePath)); // Adjust field name as needed
                form.Add(new StringContent(deviceId), "decvice_id"); // Add deviceId to the form data
                HttpResponseMessage response = await _httpClient.PostAsync(url, form);
                response.EnsureSuccessStatusCode(); // Throw if not a success code.

                return await response.Content.ReadAsStringAsync(); // Return response content if needed
            }
        }
    }
}
