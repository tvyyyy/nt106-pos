using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using BobaShop.Application.Contracts;
using BobaShop.Application.Recommendations.Dtos;
using BobaShop.Domain.Enums;

namespace BobaShop.ClientNetworkLogic.Services
{
    public class RecommendationApiClient
    {
        private readonly string _resourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
        private readonly HttpClient? _httpClient;
        private readonly bool _useMock;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public RecommendationApiClient(string? baseUrl = null, bool useMock = false, string? accessToken = null)
        {
            if (useMock || string.IsNullOrWhiteSpace(baseUrl))
            {
                _useMock = true;
                return;
            }

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/"),
                Timeout = TimeSpan.FromSeconds(15)
            };

            SetAccessToken(accessToken);
        }

        public void SetAccessToken(string? accessToken)
        {
            if (_httpClient is null) return;

            _httpClient.DefaultRequestHeaders.Authorization = string.IsNullOrWhiteSpace(accessToken)
                ? null
                : new AuthenticationHeaderValue("Bearer", accessToken);
        }

        private async Task<List<RecommendedProductDto>> GetListAsync(string url)
        {
            var envelope = await _httpClient!.GetFromJsonAsync<ApiResponse<List<RecommendedProductDto>>>(
                url, _jsonOptions);
            return envelope?.Data ?? new List<RecommendedProductDto>();
        }

        public async Task<List<RecommendedProductDto>> GetPopularAsync()
        {
            if (_useMock || _httpClient is null)
                return await GetPopularMockAsync();

            return await GetListAsync("api/recommendations/popular");
        }

        public async Task<List<RecommendedProductDto>> GetTopRatedAsync()
        {
            if (_useMock || _httpClient is null)
                return await GetTopRatedMockAsync();

            return await GetListAsync("api/recommendations/top-rated");
        }

        public async Task<List<RecommendedProductDto>> GetNewArrivalsAsync()
        {
            if (_useMock || _httpClient is null)
                return await GetNewArrivalsMockAsync();

            return await GetListAsync("api/recommendations/new");
        }

        public Task<List<RecommendedProductDto>> GetSuggestionsAsync() =>
            GetListAsync("api/recommendations/suggestions");

        public async Task<List<RecommendedProductDto>> GetForUserAsync(int userId)
        {
            if (_useMock || _httpClient is null)
                return await GetForYouMockAsync(userId);

            using var response = await _httpClient.GetAsync($"api/recommendations/for-you?userId={userId}");
            if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
                return new List<RecommendedProductDto>();

            response.EnsureSuccessStatusCode();
            var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<List<RecommendedProductDto>>>(_jsonOptions);
            return envelope?.Data ?? new List<RecommendedProductDto>();
        }

        public async Task<List<RecommendedProductDto>> GetPopularMockAsync()
        {
            await Task.Delay(500);
            return new List<RecommendedProductDto>
            {
                new() { ProductID = 1, Name = "Trà sữa trân châu", Price = 35000, Reason = "Bán chạy nhất", ImageURL = "shanchah.jpg", Score = 9.5 },
                new() { ProductID = 2, Name = "Trà đào cam sả", Price = 38000, Reason = "Khách hay gọi", ImageURL = "shancha 3.jpg", Score = 8.8 }
            };
        }

        public async Task<List<RecommendedProductDto>> GetTopRatedMockAsync()
        {
            await Task.Delay(500);
            return new List<RecommendedProductDto>
            {
                new() { ProductID = 3, Name = "Trà sữa Thái xanh", Price = 34000, Reason = "4.9 sao", ImageURL = "shancha1.jpg", Score = 4.9 }
            };
        }

        public async Task<List<RecommendedProductDto>> GetNewArrivalsMockAsync()
        {
            await Task.Delay(500);
            return new List<RecommendedProductDto>
            {
                new() { ProductID = 4, Name = "Trà ổi hồng", Price = 38000, Reason = "Món mới ra mắt", ImageURL = "shancha1.jpg" }
            };
        }

        // ĐÂY LÀ HÀM BẠN ĐANG THIẾU
        public async Task<List<RecommendedProductDto>> GetForYouMockAsync(int userId)
        {
            await Task.Delay(500);
            return new List<RecommendedProductDto>
            {
                new() {
                    ProductID = 8, Name = "Sữa tươi trân châu", Price = 38000, Reason = "Bạn hay đặt",
                    ImageURL = "shancha 3.jpg", Score = 9.0,
                    PreferredSize = DrinkSize.L, PreferredSugarLevel = SugarLevel.Percent50
                }
            };
        }

        public Image? LoadImage(string? url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            string fullPath = Path.Combine(_resourcePath, url);
            if (File.Exists(fullPath)) return Image.FromFile(fullPath);

            try
            {
                using var client = new System.Net.WebClient();
                byte[] data = client.DownloadData(url);
                using var ms = new MemoryStream(data);
                return Image.FromStream(ms);
            }
            catch { return null; }
        }
    }
}