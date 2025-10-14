using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Project.Services
{
    public class GeminiChatService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _model;

        public GeminiChatService(IConfiguration config, IHttpClientFactory factory)
        {
            _http = factory.CreateClient();
            _apiKey = config["Gemini:ApiKey"] ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? string.Empty;
            _model = config["Gemini:Model"] ?? "gemini-1.5-flash";
            _http.Timeout = TimeSpan.FromSeconds(30);
        }

        public async Task<string> GetReplyAsync(string userMessage, string? userContext = null)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                return "Chat service is not configured. Please add Gemini:ApiKey or GEMINI_API_KEY.";
            }

            var lowerMessage = userMessage.ToLower();
            if (lowerMessage.Contains("hello") || lowerMessage.Contains("hi") || lowerMessage.Contains("hey"))
            {
                return "Hello! 👋 I'm your AI assistant for InnovaMedix Pharmora. I can help you with product information, store hours, order tracking, and general inquiries. How can I assist you today?";
            }
            else if (lowerMessage.Contains("hours") || lowerMessage.Contains("time") || lowerMessage.Contains("open"))
            {
                return "🕒 Our store hours are Monday to Friday: 9:00 AM - 9:00 PM, Saturday: 9:00 AM - 7:00 PM, Sunday: 10:00 AM - 6:00 PM. We're here to serve you!";
            }
            else if (lowerMessage.Contains("order") || lowerMessage.Contains("track"))
            {
                return "📦 To track your order, please visit our 'Track Order' page and enter your order number and email address. You can also contact our customer service for assistance.";
            }
            else if (lowerMessage.Contains("product") || lowerMessage.Contains("medicine"))
            {
                return "💊 We have a wide range of pharmaceutical products including pain relief, antibiotics, vitamins, and more. Please browse our Products page to see our full catalog.";
            }
            else if (lowerMessage.Contains("contact") || lowerMessage.Contains("help"))
            {
                return "📞 For assistance, you can contact us through our Contact page, or reach out to our customer service team. We're here to help!";
            }

            if (userMessage.ToLower() == "test")
            {
                try
                {
                    var testModels = new[] { "gemini-1.5-flash", "gemini-1.0-pro", "gemini-pro" };
                    var testVersions = new[] { "v1beta", "v1" };
                    
                    foreach (var version in testVersions)
                    {
                        foreach (var model in testModels)
                        {
                            try
                            {
                                var testPayload = new { contents = new[] { new { role = "user", parts = new[] { new { text = "Hello" } } } } };
                                var url = $"https://generativelanguage.googleapis.com/{version}/models/{model}:generateContent?key={_apiKey}";
                                var testResponse = await _http.PostAsync(url,
                                    new StringContent(JsonSerializer.Serialize(testPayload), Encoding.UTF8, "application/json"));

                                if (testResponse.IsSuccessStatusCode)
                                {
                                    return $"✅ API key is working! Successfully connected to {model} via {version}. You can now chat normally.";
                                }
                                else if ((int)testResponse.StatusCode == 403)
                                {
                                    return "❌ API key is invalid or doesn't have permission. Please check your Google AI Studio API key.";
                                }
                                else if ((int)testResponse.StatusCode == 429)
                                {
                                    return "⏳ Rate limit exceeded. Please try again in a few minutes.";
                                }
                                else
                                {
                                    var errorContent = await testResponse.Content.ReadAsStringAsync();
                                    return $"⚠️ API test failed with {model} ({version}): Status {(int)testResponse.StatusCode} - {errorContent.Substring(0, Math.Min(100, errorContent.Length))}";
                                }
                            }
                            catch (Exception ex)
                            {
                                return $"❌ API test error with {model} ({version}): {ex.Message}";
                            }
                        }
                    }
                    
                    return "❌ All API tests failed. Please check your API key and internet connection.";
                }
                catch (Exception ex)
                {
                    return $"❌ API test error: {ex.Message}";
                }
            }

            var systemPrompt = @"You are a helpful and knowledgeable medical store assistant for InnovaMedix Pharmora, a leading pharmaceutical company.

IMPORTANT GUIDELINES:
- Be friendly, professional, and concise in your responses
- NEVER provide medical diagnosis or treatment advice
- Always recommend consulting a licensed doctor for medical concerns
- Focus on product information, store services, and general inquiries

YOU CAN HELP WITH:
- Product information and availability
- Store locations and operating hours
- Order placement and tracking
- Prescription requirements
- Return and refund policies
- Delivery information and timings
- General store policies and procedures
- Account and profile assistance

RESPONSE STYLE:
- Use emojis appropriately to make responses friendly
- Keep responses under 200 words when possible
- Be helpful but always prioritize customer safety
- If unsure about medical information, always defer to healthcare professionals

CONTEXT: {userContext}";

            var payload = new
            {
                contents = new object[]
                {
                    new
                    {
                        role = "user",
                        parts = new object[]
                        {
                            new { text = systemPrompt + (string.IsNullOrWhiteSpace(userContext) ? string.Empty : $" Context: {userContext}") + "\n\nUser: " + (userMessage ?? string.Empty) }
                        }
                    }
                },
                generationConfig = new { temperature = 0.3, maxOutputTokens = 512 }
            };

            var reqJson = JsonSerializer.Serialize(payload);

            async Task<HttpResponseMessage> SendAsync(string version, string model)
            {
                var urlTry = $"https://generativelanguage.googleapis.com/{version}/models/{model}:generateContent?key={_apiKey}";
                return await _http.PostAsync(urlTry, new StringContent(reqJson, Encoding.UTF8, "application/json"));
            }

            var candidateModels = new List<(string model, string version)>();
            candidateModels.Add((_model, "v1beta"));
            candidateModels.Add(("gemini-1.5-flash", "v1beta"));
            candidateModels.Add(("gemini-1.5-pro", "v1beta"));
            candidateModels.Add(("gemini-1.0-pro", "v1"));
            candidateModels.Add(("gemini-pro", "v1beta"));
            candidateModels.Add(("gemini-pro", "v1"));

            HttpResponseMessage? res = null;
            foreach (var (model, version) in candidateModels)
            {
                res = await SendAsync(version, model);
                if (res.IsSuccessStatusCode) break;

                if ((int)res.StatusCode == 429)
                {
                    return "Sorry, I'm receiving too many requests right now. Please try again in a few minutes.";
                }

                if ((int)res.StatusCode == 400)
                {
                    var errorContent = await res.Content.ReadAsStringAsync();
                    if (errorContent.Contains("quota") || errorContent.Contains("limit"))
                    {
                        return "Sorry, I've reached my usage limit. Please try again later or check your Google AI Studio quota.";
                    }
                }

                if ((int)res.StatusCode == 404)
                {
                    res.Dispose();
                    var alternateVersion = version == "v1" ? "v1beta" : "v1";
                    res = await SendAsync(alternateVersion, model);
                    if (res.IsSuccessStatusCode) break;
                }
            }
            if (res == null || !res.IsSuccessStatusCode)
            {
                var status = res == null ? 0 : (int)res.StatusCode;
                var errorDetail = "Unknown error";

                if (res != null)
                {
                    try
                    {
                        var errorContent = await res.Content.ReadAsStringAsync();
                        errorDetail = $"Status: {status}, Response: {errorContent.Substring(0, Math.Min(100, errorContent.Length))}";
                        
                        // Provide user-friendly error messages
                        if (status == 404)
                        {
                            return "🔧 I'm having trouble connecting to the AI service right now. This might be a temporary issue with the model availability. Please try again in a few minutes, or contact support if the problem persists.";
                        }
                        else if (status == 403)
                        {
                            return "🔑 There's an issue with the AI service configuration. Please contact the administrator to check the API settings.";
                        }
                        else if (status == 429)
                        {
                            return "⏳ I'm receiving too many requests right now. Please wait a moment and try again.";
                        }
                    }
                    catch
                    {
                        errorDetail = $"Status: {status}";
                    }
                }

                return $"🔧 I'm experiencing technical difficulties right now (Error {status}). Please try again in a few minutes, or contact support if the issue continues.";
            }

            using var stream = await res.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            if (!doc.RootElement.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0)
            {
                return "No reply.";
            }

            var content = candidates[0].GetProperty("content").GetProperty("parts");
            var sb = new StringBuilder();
            foreach (var p in content.EnumerateArray())
            {
                if (p.TryGetProperty("text", out var t))
                {
                    sb.Append(t.GetString());
                }
            }
            return sb.ToString().Trim();
        }
    }
}
