using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Desktop.Models;

namespace Desktop.Api
{
    public static class ApiClient
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://45.144.64.179/")
        };

        private static void ApplyToken()
        {
            if (string.IsNullOrWhiteSpace(AuthState.Token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
                return;
            }

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", AuthState.Token);
        }

        public static async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            // ПРИМЕР. Замени путь на реальный из Swagger
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
            string errorText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(errorText);

            AuthResponse result = await response.Content.ReadFromJsonAsync<AuthResponse>();

            if (result == null)
                throw new Exception("Пустой ответ от сервера.");

            AuthState.Token = result.Token;
            ApplyToken();

            return result;
        }

        public static async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            // ПРИМЕР. Замени путь на реальный из Swagger
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/auth/register", request);
            string errorText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(errorText);

            AuthResponse result = await response.Content.ReadFromJsonAsync<AuthResponse>();

            if (result == null)
                throw new Exception("Пустой ответ от сервера.");

            if (!string.IsNullOrWhiteSpace(result.Token))
            {
                AuthState.Token = result.Token;
                ApplyToken();
            }

            return result;
        }

        public static async Task<List<TaskDto>> GetTasksAsync()
        {
            ApplyToken();

            // ПРИМЕР. Замени путь на реальный из Swagger
            HttpResponseMessage response = await _httpClient.GetAsync("api/tasks");
            string errorText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(errorText);

            List<TaskDto> tasks = await response.Content.ReadFromJsonAsync<List<TaskDto>>();

            return tasks ?? new List<TaskDto>();
        }

        public static async Task<TaskDto> AddTaskAsync(TaskDto task)
        {
            ApplyToken();

            // ПРИМЕР. Замени путь на реальный из Swagger
            HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/tasks", task);
            string errorText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(errorText);

            TaskDto createdTask = await response.Content.ReadFromJsonAsync<TaskDto>();

            if (createdTask == null)
                throw new Exception("Пустой ответ от сервера.");

            return createdTask;
        }

        public static async Task CompleteTaskAsync(int taskId)
        {
            ApplyToken();

            // ПРИМЕР. Замени путь на реальный из Swagger
            HttpResponseMessage response = await _httpClient.PutAsync($"api/tasks/{taskId}/complete", null);
            string errorText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(errorText);
        }

        public static async Task DeleteTaskAsync(int taskId)
        {
            ApplyToken();

            // ПРИМЕР. Замени путь на реальный из Swagger
            HttpResponseMessage response = await _httpClient.DeleteAsync($"api/tasks/{taskId}");
            string errorText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(errorText);
        }
    }
}