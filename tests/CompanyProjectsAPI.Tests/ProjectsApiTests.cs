using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CompanyProjectsAPI.Tests;

public class ProjectsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProjectsApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_Health_ReturnsOkAndHealthy()
    {
        // Arrange : préparer le client HTTP

        // Act : appeler l'API
        var response = await _client.GetAsync("/health");

        // Assert : vérifier le résultat
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_AllTasks_ReturnsSuccess()
    {
        // Arrange : préparer le client HTTP

        // Act : appeler l'API
        var response = await _client.GetAsync("/api/tasks/all");

        // Assert : vérifier le résultat
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Get_TaskById_ExistingId_ReturnsOkAndTask()
    {
        // Arrange : préparer les données
        var taskToCreate = new TaskItem(0, "Setup CI Pipeline", "To Do", "Urgent");

        // Act : créer une tâche
        var postResponse = await _client.PostAsJsonAsync("/api/tasks/create", taskToCreate);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var createdTask = await postResponse.Content.ReadFromJsonAsync<TaskItem>();
        Assert.NotNull(createdTask);

        // Act : récupérer la tâche par son ID
        var response = await _client.GetAsync($"/api/tasks/{createdTask.Id}");

        // Assert : vérifier le résultat
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var fetchedTask = await response.Content.ReadFromJsonAsync<TaskItem>();

        Assert.NotNull(fetchedTask);
        Assert.Equal(createdTask.Id, fetchedTask.Id);
        Assert.Equal(createdTask.Title, fetchedTask.Title);
        Assert.Equal(createdTask.Status, fetchedTask.Status);
        Assert.Equal(createdTask.Priority, fetchedTask.Priority);
    }

    [Fact]
    public async Task Get_TaskById_NonExistingId_ReturnsNotFound()
    {
        // Arrange : définir un ID inexistant
        var nonExistingId = 99999;

        // Act : rechercher la tâche
        var response = await _client.GetAsync($"/api/tasks/{nonExistingId}");

        // Assert : vérifier que la tâche n'existe pas
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_Task_ReturnsCreatedAndValidTask()
    {
        // Arrange : préparer les données
        var taskToCreate = new TaskItem(0, "Write Integration Tests", "In Progress", "High");

        // Act : envoyer la requête POST
        var response = await _client.PostAsJsonAsync("/api/tasks/create", taskToCreate);

        // Assert : vérifier la création
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var createdTask = await response.Content.ReadFromJsonAsync<TaskItem>();

        Assert.NotNull(createdTask);
        Assert.True(createdTask.Id > 0);
        Assert.Equal(taskToCreate.Title, createdTask.Title);
        Assert.Equal(taskToCreate.Status, createdTask.Status);
        Assert.Equal(taskToCreate.Priority, createdTask.Priority);
        Assert.Equal($"/api/tasks/{createdTask.Id}", response.Headers.Location.OriginalString);
    }
}
