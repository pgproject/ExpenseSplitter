
using ExpenseSplitter.Application.DTOs.Groups.Request;
using ExpenseSplitter.Application.DTOs.Groups.Response;
using ExpenseSplitter.Application.Interfaces.Groups;
using ExpenseSplitter.Application.Interfaces.Users;
using ExpenseSplitter.Application.Services;
using ExpenseSplitter.Domain.Entities.Groups;
using ExpenseSplitter.Domain.Entities.User;
using ExpenseSplitter.Domain.Enums;
using ExpenseSplitter.Domain.Exceptions.Group;
using ExpenseSplitter.Domain.Exceptions.User;
using Moq;

namespace ExpenseSplitter.Application.Test
{
    public class GroupServiceTest
    {
        private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
        private readonly Mock<IGroupRepository> _groupRepositoryMock = new();
        private readonly Mock<IUserRepository> _userRepositoryMock = new();

        private readonly GroupService _groupService;

        public GroupServiceTest()
        {
            _groupService = new GroupService(
                _currentUserServiceMock.Object,
                _groupRepositoryMock.Object,
                _userRepositoryMock.Object);
        }

        private void SetupCurrentUser(Guid userId)
        {
            _currentUserServiceMock
                .Setup(x => x.UserId)
                .Returns(userId);
        }

        private static User CreateUser(Guid userId, string email = "test@example.com")
        {
            var user = new User(email, "password")
            {
                Id = userId
            };

            return user;
        }

        // CREATE GROUP

        [Fact]
        public async Task CreateAsync_Should_CreateGroup_When_RequestIsValid()
        {
            var ownerId = Guid.NewGuid();
            var user = CreateUser(ownerId);

            SetupCurrentUser(ownerId);

            _userRepositoryMock
                .Setup(x => x.FindByIdAsync(ownerId))
                .ReturnsAsync(user);

            var request = new CreateGroupRequest(
                "Trip to Italy",
                new CreateGroupSettingsRequest(true, false));

            var result = await _groupService.CreateAsync(request);

            Assert.Equal("Trip to Italy", result.name);
            Assert.NotEqual(Guid.Empty, result.groupId);

            _groupRepositoryMock.Verify(
                x => x.AddAsync(It.Is<Group>(group =>
                    group.Id == result.groupId &&
                    group.Name == request.name &&
                    group.Members.Single().UserId == ownerId &&
                    group.Members.Single().Role == GroupMemberRole.Owner &&
                    group.Settings.OnlyOwnerCanAddMember &&
                    !group.Settings.OnlyOwnerCanRemoveMember)),
                Times.Once);

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task CreateAsync_Should_Throw_When_NameIsEmpty()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            SetupCurrentUser(userId);

            _userRepositoryMock
                .Setup(x => x.FindByIdAsync(userId))
                .ReturnsAsync(user);

            var request = new CreateGroupRequest(
                "",
                new CreateGroupSettingsRequest(false, false));

            await Assert.ThrowsAsync<InvalidGroupNameException>(
                () => _groupService.CreateAsync(request));

            _groupRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Group>()),
                Times.Never);

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task CreateAsync_Should_Throw_When_SettingsIsNull()
        {
            var userId = Guid.NewGuid();
            var user = CreateUser(userId);

            SetupCurrentUser(userId);

            _userRepositoryMock
                .Setup(x => x.FindByIdAsync(userId))
                .ReturnsAsync(user);

            var request = new CreateGroupRequest("Italy", null!);

            await Assert.ThrowsAsync<NullReferenceException>(
                () => _groupService.CreateAsync(request));

            _groupRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Group>()),
                Times.Never);

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task CreateAsync_Should_Throw_When_UserDoesNotExist()
        {
            var userId = Guid.NewGuid();

            SetupCurrentUser(userId);

            _userRepositoryMock
                .Setup(x => x.FindByIdAsync(userId))
                .ReturnsAsync((User?)null);

            var request = new CreateGroupRequest(
                "Trip to Italy",
                new CreateGroupSettingsRequest(false, false));

            await Assert.ThrowsAsync<UserNotFoundException>(
                () => _groupService.CreateAsync(request));

            _groupRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Group>()),
                Times.Never);

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        // ADD MEMBER

        [Fact]
        public async Task AddMember_Should_AddMember_When_RequestIsValid()
        {
            var ownerId = Guid.NewGuid();
            var newMemberId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                ownerId,
                new GroupSettings(Currency.PLN));

            var user = CreateUser(newMemberId, "member@test.com");

            SetupCurrentUser(ownerId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var request = new AddMemberRequest(user.Email, group.Id);

            var result = await _groupService.AddMember(request);

            Assert.Equal(user.Email, result.email);
            Assert.Equal(group.Id, result.groupId);

            Assert.Contains(group.Members, member =>
                member.UserId == newMemberId &&
                member.Role == GroupMemberRole.Member);

            _groupRepositoryMock.Verify(
                x => x.FindByIdAsync(group.Id),
                Times.Once);

            _userRepositoryMock.Verify(
                x => x.FindByEmailAsync(user.Email),
                Times.Once);

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task AddMember_Should_Throw_When_GroupDoesNotExist()
        {
            var ownerId = Guid.NewGuid();
            var groupId = Guid.NewGuid();

            SetupCurrentUser(ownerId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(groupId))
                .ReturnsAsync((Group?)null);

            var request = new AddMemberRequest("member@test.com", groupId);

            await Assert.ThrowsAsync<GroupNotFoundException>(() =>
                _groupService.AddMember(request));

            _userRepositoryMock.Verify(
                x => x.FindByEmailAsync(It.IsAny<string>()),
                Times.Never);

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task AddMember_Should_Throw_When_UserDoesNotExist()
        {
            var ownerId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                ownerId,
                new GroupSettings(Currency.PLN));

            SetupCurrentUser(ownerId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync("member@test.com"))
                .ReturnsAsync((User?)null);

            var request = new AddMemberRequest("member@test.com", group.Id);

            await Assert.ThrowsAsync<UserNotFoundException>(() =>
                _groupService.AddMember(request));

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task AddMember_Should_Throw_When_CurrentUserIsNotGroupMember()
        {
            var ownerId = Guid.NewGuid();
            var currentUserId = Guid.NewGuid();
            var newMemberId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                ownerId,
                new GroupSettings(Currency.PLN));

            var user = CreateUser(newMemberId, "member@test.com");

            SetupCurrentUser(currentUserId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var request = new AddMemberRequest(user.Email, group.Id);

            await Assert.ThrowsAsync<UserIsNotGroupMemberException>(() =>
                _groupService.AddMember(request));

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task AddMember_Should_Throw_When_CurrentUserIsNotOwner()
        {
            var ownerId = Guid.NewGuid();
            var currentUserId = Guid.NewGuid();
            var newMemberId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                ownerId,
                new GroupSettings(Currency.PLN));

            group.AddMember(ownerId, currentUserId);
            group.Settings.ChangeSettings(true, false, Currency.PLN);

            var user = CreateUser(newMemberId, "member@test.com");

            SetupCurrentUser(currentUserId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var request = new AddMemberRequest(user.Email, group.Id);

            await Assert.ThrowsAsync<OnlyGroupOwnerCanAddMembersException>(() =>
                _groupService.AddMember(request));

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task AddMember_Should_Throw_When_UserIsAlreadyMember()
        {
            var ownerId = Guid.NewGuid();
            var newMemberId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                ownerId,
                new GroupSettings(Currency.PLN));

            var user = CreateUser(newMemberId, "member@test.com");

            group.AddMember(ownerId, newMemberId);

            SetupCurrentUser(ownerId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var request = new AddMemberRequest(user.Email, group.Id);

            await Assert.ThrowsAsync<GroupAlreadyContainsMemberException>(() =>
                _groupService.AddMember(request));

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        // CHANGE OWNERSHIP

        [Fact]
        public async Task ChangeOwnership_Should_ChangeOwner_When_RequestIsValid()
        {
            var currentOwnerId = Guid.NewGuid();
            var newOwnerId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                currentOwnerId,
                new GroupSettings(Currency.PLN));

            var user = CreateUser(newOwnerId, "newowner@test.com");

            group.AddMember(currentOwnerId, newOwnerId);

            SetupCurrentUser(currentOwnerId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var request = new ChangeOwnershipRequest(user.Email, group.Id);

            var result = await _groupService.ChangeOwnership(request);

            Assert.Equal(user.Email, result.newOwnerEmail);
            Assert.Equal(group.Id, result.groupId);

            Assert.Equal(
                GroupMemberRole.Member,
                group.Members.Single(x => x.UserId == currentOwnerId).Role);

            Assert.Equal(
                GroupMemberRole.Owner,
                group.Members.Single(x => x.UserId == newOwnerId).Role);

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task ChangeOwnership_Should_Throw_When_GroupDoesNotExist()
        {
            var groupId = Guid.NewGuid();

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(groupId))
                .ReturnsAsync((Group?)null);

            var request = new ChangeOwnershipRequest("newowner@test.com", groupId);

            await Assert.ThrowsAsync<GroupNotFoundException>(() =>
                _groupService.ChangeOwnership(request));

            _userRepositoryMock.Verify(
                x => x.FindByEmailAsync(It.IsAny<string>()),
                Times.Never);

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task ChangeOwnership_Should_Throw_When_NewOwnerDoesNotExist()
        {
            var currentOwnerId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                currentOwnerId,
                new GroupSettings(Currency.PLN));

            SetupCurrentUser(currentOwnerId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync("newowner@test.com"))
                .ReturnsAsync((User?)null);

            var request = new ChangeOwnershipRequest("newowner@test.com", group.Id);

            await Assert.ThrowsAsync<UserNotFoundException>(() =>
                _groupService.ChangeOwnership(request));

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task ChangeOwnership_Should_Throw_When_CurrentUserIsNotOwner()
        {
            var ownerId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var newOwnerId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                ownerId,
                new GroupSettings(Currency.PLN));

            group.AddMember(ownerId, memberId);

            var newOwner = CreateUser(newOwnerId, "newowner@test.com");
            group.AddMember(ownerId, newOwnerId);

            SetupCurrentUser(memberId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync(newOwner.Email))
                .ReturnsAsync(newOwner);

            var request = new ChangeOwnershipRequest(newOwner.Email, group.Id);

            await Assert.ThrowsAsync<OnlyGroupOwnerCanTransferOwnershipException>(() =>
                _groupService.ChangeOwnership(request));

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task ChangeOwnership_Should_Throw_When_CurrentOwnerTransfersOwnershipToHimself()
        {
            var ownerId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                ownerId,
                new GroupSettings(Currency.PLN));

            var user = CreateUser(ownerId, "owner@test.com");

            SetupCurrentUser(ownerId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var request = new ChangeOwnershipRequest(user.Email, group.Id);

            await Assert.ThrowsAsync<CannotTransferOwnershipToCurrentOwnerException>(() =>
                _groupService.ChangeOwnership(request));

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }

        [Fact]
        public async Task ChangeOwnership_Should_Throw_When_NewOwnerIsNotGroupMember()
        {
            var ownerId = Guid.NewGuid();
            var newOwnerId = Guid.NewGuid();

            var group = new Group(
                "Trip to Italy",
                ownerId,
                new GroupSettings(Currency.PLN));

            var user = CreateUser(newOwnerId, "newowner@test.com");

            SetupCurrentUser(ownerId);

            _groupRepositoryMock
                .Setup(x => x.FindByIdAsync(group.Id))
                .ReturnsAsync(group);

            _userRepositoryMock
                .Setup(x => x.FindByEmailAsync(user.Email))
                .ReturnsAsync(user);

            var request = new ChangeOwnershipRequest(user.Email, group.Id);

            await Assert.ThrowsAsync<UserIsNotGroupMemberException>(() =>
                _groupService.ChangeOwnership(request));

            _groupRepositoryMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Never);
        }
    }
}
