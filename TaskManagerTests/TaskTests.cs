using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManager.Controllers;
using TaskManager.DTOs;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManagerTests
{
    [TestFixture]
    public class TaskTests
    {
        private Mock<ITaskService> _mockTaskService;
        private TasksController _controller;

        [SetUp]
        public void Setup()
        {
            _mockTaskService = new Mock<ITaskService>();
            _controller = new TasksController(_mockTaskService.Object);
        }

        [Test]
        public async System.Threading.Tasks.Task GetAllTasks()
        {
            var mockTasks = new List<TaskManager.Models.Task>
            {
                new TaskManager.Models.Task { Id = 1, Title = "complete project", Status = Status.Pending },
                new TaskManager.Models.Task { Id = 2, Title = "submit project", Status = Status.Completed }
            };

            _mockTaskService.Setup(service => service.GetAllAsync()).ReturnsAsync(mockTasks);

            var result = await _controller.GetAll();

            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(mockTasks));
        }

        [Test]
        public async System.Threading.Tasks.Task GetTaskById()
        {
            var mockTask = new TaskManager.Models.Task { Id = 1, Title = "complete project", Priority = Priority.High };

            _mockTaskService.Setup(service => service.GetByIdAsync(1)).ReturnsAsync(mockTask);

            var result = await _controller.GetById(1);

            var okResult = result as OkObjectResult;
            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(mockTask));
        }


        [Test]
        public async System.Threading.Tasks.Task CreateTasks()
        {
            var createDto = new CreateTaskDto { Title = "complete project", Description = "Task description" };
            var createdTask = new TaskManager.Models.Task { Id = 1, Title = "submit project", Description = "Task description" };

            _mockTaskService.Setup(service => service.CreateAsync(createDto)).ReturnsAsync(createdTask);

            var result = await _controller.Create(createDto);

            var createdAtActionResult = result as CreatedAtActionResult;
            Assert.That(createdAtActionResult, Is.Not.Null);

            Assert.That(createdAtActionResult.ActionName, Is.EqualTo("GetById"));
            Assert.That(createdAtActionResult.RouteValues["id"], Is.EqualTo(1));
            Assert.That(createdAtActionResult.Value, Is.EqualTo(createdTask));
        }

        [Test]
        public async System.Threading.Tasks.Task DeleteTask()
        {
            _mockTaskService.Setup(service => service.DeleteAsync(1)).ReturnsAsync(true);

            var result = await _controller.Delete(1);

            var noContentResult = result as NoContentResult;
            Assert.That(noContentResult, Is.Not.Null);
            Assert.That(noContentResult.StatusCode, Is.EqualTo(204));
        }
    }
}
