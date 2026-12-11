
using ExpenseSplitter.Application.DTOs.ExpenseCategory.Request;
using ExpenseSplitter.Application.Interfaces;
using ExpenseSplitter.Application.Interfaces.Users;
using ExpenseSplitter.Application.Services;
using ExpenseSplitter.Domain.Entities;
using ExpenseSplitter.Domain.Entities.User;
using ExpenseSplitter.Domain.Enums;
using ExpenseSplitter.Domain.Exceptions.ExpenseCategory;
using ExpenseSplitter.Domain.Exceptions.User;
using Moq;

namespace ExpenseSplitter.Application.Test
{
    public class ExpenseCategoryServiceTest
    {
        private readonly Mock<IExpenseCategoryRepository> _expenseCategoryRepositoryMock = new();
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        private readonly Mock<IUserRepository> _userRepositoryMock = new();

        private readonly ExpenseCategoryService _expenseCategoryService;

        public ExpenseCategoryServiceTest()
        {
            _expenseCategoryService = new ExpenseCategoryService(
                _expenseCategoryRepositoryMock.Object,
                _currentUserServiceMock.Object,
                _userRepositoryMock.Object);
        }

        private void SetupUser(Guid userId, User? user = null)
        {
            _currentUserServiceMock
                .Setup(x => x.UserId)
                .Returns(userId);

            _userRepositoryMock
                .Setup(x => x.FindByIdAsync(userId))
                .ReturnsAsync(user);
        }

        private static User CreateUser(Guid userId)
        {
            var user = new User("user@test.com", "password");
            user.Id = userId;
            return user;
        }

        // CREATE

        [Fact]
        public async Task CreateCategoryExpense_Should_CreateCategory_When_RequestIsValid()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            SetupUser(userId, user);

            var request = new CreateCategoryExpenseRequest(Guid.NewGuid(), "Car");

            var result = await _expenseCategoryService.CreateCategoryExpense(request);

            Assert.Equal("Car", result.categoryName);
            Assert.NotEqual(Guid.Empty, result.categoryId);

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindByNameAsync("Car", userId),
                Times.Once);

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindPublicByNameAsync("Car"),
                Times.Once);

            _expenseCategoryRepositoryMock.Verify(
                x => x.AddAsync(It.Is<ExpenseCategory>(category =>
                    category.Name == "Car" &&
                    category.UserId == userId)),
                Times.Once);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task CreateCategoryExpense_Should_Throw_When_UserDoesNotExist()
        {
            var userId = Guid.NewGuid();

            SetupUser(userId);

            var request = new CreateCategoryExpenseRequest(Guid.NewGuid(), "Car");

            await Assert.ThrowsAsync<UserNotFoundException>(() =>
                _expenseCategoryService.CreateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<ExpenseCategory>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task CreateCategoryExpense_Should_Throw_When_UserIsNotAllowedToCreateCategory()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            user.UserSettings.ChangeUserSettings(
                new UserSettings(false, false, true, true, Currency.PLN));

            SetupUser(userId, user);

            var request = new CreateCategoryExpenseRequest(Guid.NewGuid(), "Car");

            await Assert.ThrowsAsync<ThisUserIsNotAllowedToCreateExpenseCategoryException>(() =>
                _expenseCategoryService.CreateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindByNameAsync(It.IsAny<string>(), It.IsAny<Guid>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<ExpenseCategory>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task CreateCategoryExpense_Should_Throw_When_PrivateCategoryWithSameNameExists()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            var existingCategory = new ExpenseCategory("Car", userId);

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByNameAsync("Car", userId))
                .ReturnsAsync(existingCategory);

            var request = new CreateCategoryExpenseRequest(Guid.NewGuid(), "Car");

            await Assert.ThrowsAsync<ExpenseCategoryNameAlreadyExistsException>(() =>
                _expenseCategoryService.CreateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindPublicByNameAsync(It.IsAny<string>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<ExpenseCategory>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task CreateCategoryExpense_Should_Throw_When_PublicCategoryWithSameNameExists()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            var publicCategory = new ExpenseCategory("Car", null);

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindPublicByNameAsync("Car"))
                .ReturnsAsync(publicCategory);

            var request = new CreateCategoryExpenseRequest(Guid.NewGuid(), "Car");

            await Assert.ThrowsAsync<ExpenseCategoryNameAlreadyExistsException>(() =>
                _expenseCategoryService.CreateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<ExpenseCategory>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        // UPDATE

        [Fact]
        public async Task UpdateCategoryExpense_Should_ChangeName_When_RequestIsValid()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            var category = new ExpenseCategory("Car", userId);

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByIdAsync(category.Id))
                .ReturnsAsync(category);

            var request = new UpdateExpenseCategoryRequest(category.Id, "Sport");

            var result = await _expenseCategoryService.UpdateCategoryExpense(request);

            Assert.Equal(category.Id, result.categoryId);
            Assert.Equal("Car", result.oldName);
            Assert.Equal("Sport", result.newName);
            Assert.Equal("Sport", category.Name);

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindByNameAsync("Sport", userId),
                Times.Once);

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindPublicByNameAsync("Sport"),
                Times.Once);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task UpdateCategoryExpense_Should_Throw_When_UserIsNotAllowedToEditCategory()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            user.UserSettings.ChangeUserSettings(
                new UserSettings(false, true, false, true, Currency.PLN));

            SetupUser(userId, user);

            var request = new UpdateExpenseCategoryRequest(Guid.NewGuid(), "Sport");

            await Assert.ThrowsAsync<ThisUserIsNotAllowedToEditExpenseCategoryException>(() =>
                _expenseCategoryService.UpdateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindByIdAsync(It.IsAny<Guid>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryExpense_Should_Throw_When_CategoryDoesNotExist()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);
            var categoryId = Guid.NewGuid();

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByIdAsync(categoryId))
                .ReturnsAsync((ExpenseCategory?)null);

            var request = new UpdateExpenseCategoryRequest(categoryId, "Sport");

            await Assert.ThrowsAsync<InvalidCategoryExpenseException>(() =>
                _expenseCategoryService.UpdateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryExpense_Should_Throw_When_CategoryBelongsToAnotherUser()
        {
            var userId = Guid.NewGuid();
            var anotherUserId = Guid.NewGuid();

            var user = CreateUser(userId);
            var category = new ExpenseCategory("Car", anotherUserId);

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByIdAsync(category.Id))
                .ReturnsAsync(category);

            var request = new UpdateExpenseCategoryRequest(category.Id, "Sport");

            await Assert.ThrowsAsync<InvalidCategoryExpenseException>(() =>
                _expenseCategoryService.UpdateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryExpense_Should_Throw_When_NewNameIsSameAsCurrentName()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            var category = new ExpenseCategory("Car", userId);

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByIdAsync(category.Id))
                .ReturnsAsync(category);

            var request = new UpdateExpenseCategoryRequest(category.Id, "Car");

            await Assert.ThrowsAsync<ExpenseCategoryNameUnchangedException>(() =>
                _expenseCategoryService.UpdateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryExpense_Should_Throw_When_NewNameAlreadyExistsForUser()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            var currentCategory = new ExpenseCategory("Car", userId);
            var existingCategory = new ExpenseCategory("Sport", userId);

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByIdAsync(currentCategory.Id))
                .ReturnsAsync(currentCategory);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByNameAsync("Sport", userId))
                .ReturnsAsync(existingCategory);

            var request = new UpdateExpenseCategoryRequest(currentCategory.Id, "Sport");

            await Assert.ThrowsAsync<ExpenseCategoryNameAlreadyExistsException>(() =>
                _expenseCategoryService.UpdateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindPublicByNameAsync(It.IsAny<string>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryExpense_Should_Throw_When_NewNameAlreadyExistsAsPublicCategory()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            var currentCategory = new ExpenseCategory("Car", userId);
            var publicCategory = new ExpenseCategory("Sport", null);

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByIdAsync(currentCategory.Id))
                .ReturnsAsync(currentCategory);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindPublicByNameAsync("Sport"))
                .ReturnsAsync(publicCategory);

            var request = new UpdateExpenseCategoryRequest(currentCategory.Id, "Sport");

            await Assert.ThrowsAsync<ExpenseCategoryNameAlreadyExistsException>(() =>
                _expenseCategoryService.UpdateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task UpdateCategoryExpense_Should_Throw_When_UserDoesNotExist()
        {
            var userId = Guid.NewGuid();

            SetupUser(userId);

            var request = new UpdateExpenseCategoryRequest(Guid.NewGuid(), "Sport");

            await Assert.ThrowsAsync<UserNotFoundException>(() =>
                _expenseCategoryService.UpdateCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindByIdAsync(It.IsAny<Guid>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        // REMOVE

        [Fact]
        public async Task RemoveCategoryExpense_Should_RemoveCategory_When_RequestIsValid()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            var category = new ExpenseCategory("Car", userId);

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByIdAsync(category.Id))
                .ReturnsAsync(category);

            var request = new RemoveCategoryExpenseRequest(category.Id);

            var result = await _expenseCategoryService.RemoveCategoryExpense(request);

            Assert.Equal(category.Id, result.categoryId);
            Assert.Equal("Car", result.categoryName);

            _expenseCategoryRepositoryMock.Verify(
                x => x.DeleteAsync(category),
                Times.Once);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task RemoveCategoryExpense_Should_Throw_When_UserIsNotAllowedToRemoveCategory()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            user.UserSettings.ChangeUserSettings(
                new UserSettings(false, true, true, false, Currency.PLN));

            SetupUser(userId, user);

            var request = new RemoveCategoryExpenseRequest(Guid.NewGuid());

            await Assert.ThrowsAsync<ThisUserIsNotAllowedToDeleteExpenseCategoryException>(() =>
                _expenseCategoryService.RemoveCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindByIdAsync(It.IsAny<Guid>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.DeleteAsync(It.IsAny<ExpenseCategory>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task RemoveCategoryExpense_Should_Throw_When_CategoryDoesNotExist()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);
            var categoryId = Guid.NewGuid();

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByIdAsync(categoryId))
                .ReturnsAsync((ExpenseCategory?)null);

            var request = new RemoveCategoryExpenseRequest(categoryId);

            await Assert.ThrowsAsync<InvalidCategoryExpenseException>(() =>
                _expenseCategoryService.RemoveCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.DeleteAsync(It.IsAny<ExpenseCategory>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task RemoveCategoryExpense_Should_Throw_When_CategoryBelongsToAnotherUser()
        {
            var userId = Guid.NewGuid();
            var anotherUserId = Guid.NewGuid();

            var user = CreateUser(userId);
            var category = new ExpenseCategory("Car", anotherUserId);

            SetupUser(userId, user);

            _expenseCategoryRepositoryMock
                .Setup(x => x.FindByIdAsync(category.Id))
                .ReturnsAsync(category);

            var request = new RemoveCategoryExpenseRequest(category.Id);

            await Assert.ThrowsAsync<InvalidCategoryExpenseException>(() =>
                _expenseCategoryService.RemoveCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.DeleteAsync(It.IsAny<ExpenseCategory>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task RemoveCategoryExpense_Should_Throw_When_UserDoesNotExist()
        {
            var userId = Guid.NewGuid();

            SetupUser(userId);

            var request = new RemoveCategoryExpenseRequest(Guid.NewGuid());

            await Assert.ThrowsAsync<UserNotFoundException>(() =>
                _expenseCategoryService.RemoveCategoryExpense(request));

            _expenseCategoryRepositoryMock.Verify(
                x => x.FindByIdAsync(It.IsAny<Guid>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.DeleteAsync(It.IsAny<ExpenseCategory>()),
                Times.Never);

            _expenseCategoryRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }
    }
}

