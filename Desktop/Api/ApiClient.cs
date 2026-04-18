using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Desktop.Models;
using Desktop.Services;

namespace Desktop.Api
{
    public static class ApiClient
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://45.144.64.179/")
        };

        // Применяем токен к каждому запросу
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

        // ===================== LOGIN =====================
        public static async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                LoadingService.Instance.IsLoading = true;

                HttpResponseMessage response =
                    await _httpClient.PostAsJsonAsync("api/auth/login", request);

                string error = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(error);

                AuthResponse result =
                    await response.Content.ReadFromJsonAsync<AuthResponse>();

                if (result == null)
                    throw new Exception("Пустой ответ от сервера.");

                AuthState.Token = result.Token;
                ApplyToken();

                return result;
            }
            finally
            {
                LoadingService.Instance.IsLoading = false;
            }
        }

        // ===================== REGISTER =====================
        public static async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                LoadingService.Instance.IsLoading = true;

                HttpResponseMessage response =
                    await _httpClient.PostAsJsonAsync("api/auth/register", request);

                string error = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(error);

                AuthResponse result =
                    await response.Content.ReadFromJsonAsync<AuthResponse>();

                if (result == null)
                    throw new Exception("Пустой ответ от сервера.");

                if (!string.IsNullOrWhiteSpace(result.Token))
                {
                    AuthState.Token = result.Token;
                    ApplyToken();
                }

                return result;
            }
            finally
            {
                LoadingService.Instance.IsLoading = false;
            }
        }

        // ===================== GET TASKS =====================
        public static async Task<List<TaskDto>> GetTasksAsync()
        {
            try
            {
                LoadingService.Instance.IsLoading = true;

                ApplyToken();

                HttpResponseMessage response =
                    await _httpClient.GetAsync("api/tasks");

                string error = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(error);

                List<TaskDto> tasks =
                    await response.Content.ReadFromJsonAsync<List<TaskDto>>();

                return tasks ?? new List<TaskDto>();
            }
            finally
            {
                LoadingService.Instance.IsLoading = false;
            }
        }

        // ===================== ADD TASK =====================
        public static async Task<TaskDto> AddTaskAsync(TaskDto task)
        {
            try
            {
                LoadingService.Instance.IsLoading = true;

                ApplyToken();

                HttpResponseMessage response =
                    await _httpClient.PostAsJsonAsync("api/tasks", task);

                string error = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(error);

                TaskDto createdTask =
                    await response.Content.ReadFromJsonAsync<TaskDto>();

                if (createdTask == null)
                    throw new Exception("Пустой ответ от сервера.");

                return createdTask;
            }
            finally
            {
                LoadingService.Instance.IsLoading = false;
            }
        }

        // ===================== COMPLETE TASK =====================
        public static async Task CompleteTaskAsync(int taskId)
        {
            try
            {
                LoadingService.Instance.IsLoading = true;

                ApplyToken();

                HttpResponseMessage response =
                    await _httpClient.PutAsync($"api/tasks/{taskId}/complete", null);

                string error = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(error);
            }
            finally
            {
                LoadingService.Instance.IsLoading = false;
            }
        }

        // ===================== DELETE TASK =====================
        public static async Task DeleteTaskAsync(int taskId)
        {
            try
            {
                LoadingService.Instance.IsLoading = true;

                ApplyToken();

                HttpResponseMessage response =
                    await _httpClient.DeleteAsync($"api/tasks/{taskId}");

                string error = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(error);
            }
            finally
            {
                LoadingService.Instance.IsLoading = false;
            }
        }
    }
}