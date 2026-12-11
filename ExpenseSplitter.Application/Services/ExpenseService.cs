using ExpenseSplitter.Application.DTOs.Expense.Request;
using ExpenseSplitter.Application.DTOs.Expense.Response;
using ExpenseSplitter.Application.Interfaces;
using ExpenseSplitter.Application.Interfaces.Groups;
using ExpenseSplitter.Application.Interfaces.Users;
using ExpenseSplitter.Domain.Entities;
using ExpenseSplitter.Domain.Exceptions.Expense;
using ExpenseSplitter.Domain.Exceptions.Group;

namespace ExpenseSplitter.Application.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IExpenseCategoryService _expenseCategoryService;
        private readonly IGroupRepository _groupRepository;
        private readonly IUserRepository _userRepository;

        public ExpenseService(
            ICurrentUserService currentUserService,
            IExpenseRepository expenseRepository,
            IExpenseCategoryService expenseCategoryService,
            IGroupRepository groupRepository,
            IUserRepository userRepository)
        {
            _currentUserService = currentUserService;
            _expenseRepository = expenseRepository;
            _expenseCategoryService = expenseCategoryService;
            _groupRepository = groupRepository;
            _userRepository = userRepository;
        }

        public async Task<CreateExpenseResponse> CreateAsync(
            CreateExpenseRequest request)
        {
            var expenseId = Guid.NewGuid();
            var userId = _currentUserService.UserId;

            await _expenseCategoryService.ValidateCategoryAccessAsync(
                request.categoryId);

            if (!request.currency.HasValue ||
                !Enum.IsDefined(request.currency.Value))
            {
                throw new InvalidExpenseCurrencyException();
            }

            var currency = request.currency.Value;

            var expense = new Expense(
                expenseId,
                request.name,
                userId,
                request.categoryId,
                currency,
                request.amount,
                request.date);

            if (request.allocation is not null)
            {
                var allocation = new ExpenseAllocation(
                    expense.Id,
                    request.allocation.groupId,
                    request.allocation.participantUserIds);

                var group = await _groupRepository.FindByIdAsync(
                    allocation.GroupId);

                if (group is null)
                    throw new GroupNotFoundException(allocation.GroupId);

                var groupMemberIds = group.Members
                    .Select(member => member.UserId)
                    .ToHashSet();

                if (!groupMemberIds.Contains(userId))
                    throw new UserIsNotGroupMemberException();

                if (allocation.ParticipantUserIds.Any(
                    participantId => !groupMemberIds.Contains(participantId)))
                {
                    throw new UserIsNotGroupMemberException();
                }

                expense.AddAllocation(allocation);
            }

            await _expenseRepository.AddAsync(expense);
            await _expenseRepository.SaveChangesAsync();

            return new CreateExpenseResponse(expense.Id);
        }

        public async Task<UpdateExpenseResponse> UpdateAsync(
            UpdateExpenseRequest request)
        {
            var expense = await _expenseRepository.FindByIdAsync(request.id);

            if (expense is null)
                throw new ExpenseNotFoundException();

            if (expense.UserIdAdded != _currentUserService.UserId)
                throw new UserIsNotExpenseOwnerException();

            await _expenseCategoryService.ValidateCategoryAccessAsync(
                request.categoryId);

            expense.Update(
                request.newName,
                request.amount,
                request.categoryId,
                request.newDate,
                request.currency);

            await _expenseRepository.UpdateAsync(expense);
            await _expenseRepository.SaveChangesAsync();

            return new UpdateExpenseResponse(expense.Id);
        }

        public async Task<RemoveExpenseResponse> RemoveAsync(
            RemoveExpenseRequest request)
        {
            var expense = await _expenseRepository.FindByIdAsync(request.id);

            if (expense is null)
                throw new ExpenseNotFoundException();

            if (expense.UserIdAdded != _currentUserService.UserId)
                throw new UserIsNotExpenseOwnerException();

            await _expenseRepository.DeleteAsync(expense);
            await _expenseRepository.SaveChangesAsync();

            return new RemoveExpenseResponse(expense.Id);
        }

        public async Task<List<GetExpensesResponse>> GetAllAsync()
        {
            var userId = _currentUserService.UserId;

            var expenses = await _expenseRepository.FindAllForUserAsync(userId);
            var userDetails = await GetUserDetailsAsync(expenses);

            return expenses.Select(expense =>
                MapToResponse(expense, userDetails[expense.UserIdAdded])
            ).ToList();
        }

        public async Task<List<GetExpensesResponse>> GetByGroupAsync(
            Guid groupId)
        {
            var userId = _currentUserService.UserId;

            var group = await _groupRepository.FindByIdAsync(groupId);

            if (group is null)
                throw new GroupNotFoundException(groupId);

            if (!group.Members.Any(member => member.UserId == userId))
                throw new UserIsNotGroupMemberException();

            var expenses = await _expenseRepository.FindAllForGroup(groupId);
            var userDetails = await GetUserDetailsAsync(expenses);

            return expenses.Select(expense =>
                MapToResponse(expense, userDetails[expense.UserIdAdded])
            ).ToList();
        }

        private async Task<Dictionary<Guid, UserDetails>> GetUserDetailsAsync(
            IEnumerable<Expense> expenses)
        {
            var userIds = expenses
                .Select(expense => expense.UserIdAdded)
                .Distinct()
                .ToList();

            var users = await _userRepository.FindByIdsAsync(userIds);

            return users.ToDictionary(
                user => user.Id,
                user => new UserDetails(
                    user.FirstName,
                    user.LastName,
                    user.Email
                )
            );
        }

        private static GetExpensesResponse MapToResponse(
            Expense expense,
            UserDetails user)
        {
            return new GetExpensesResponse(
                expense.Id,
                expense.Name,
                expense.Amount,
                expense.CategoryId,
                expense.UserIdAdded,
                user.FirstName,
                user.LastName,
                user.Email,
                expense.Date,
                (int)expense.Currency,
                expense.ExpenseAllocations.Select(allocation =>
                    new ExpenseAllocationResponse(
                        allocation.GroupId,
                        allocation.ParticipantUserIds
                    )
                ).ToList()
            );
        }

        private record UserDetails(
            string? FirstName,
            string? LastName,
            string Email);


        public async Task<GroupBalancesResponse> GetGroupBalancesAsync(Guid groupId)
        {
            var currentUserId = _currentUserService.UserId;

            var group = await _groupRepository.FindByIdAsync(groupId);

            if (group is null)
                throw new GroupNotFoundException(groupId);

            if (!group.Members.Any(member => member.UserId == currentUserId))
                throw new UserIsNotGroupMemberException();

            var expenses = await _expenseRepository.FindAllForGroup(groupId);

            var balances = new Dictionary<(Guid UserId, int Currency), decimal>();

            foreach (var expense in expenses)
            {
                var allocation = expense.ExpenseAllocations
                    .FirstOrDefault(x => x.GroupId == groupId);

                if (allocation is null)
                    continue;

                var participants = allocation.ParticipantUserIds;

                if (participants.Count == 0)
                    continue;

                var currency = (int)expense.Currency;
                var paidAmount = expense.Amount;

                var payerKey = (expense.UserIdAdded, currency);

                balances[payerKey] =
                    balances.GetValueOrDefault(payerKey) + paidAmount;

                var totalCents = (long)Math.Round(
                    paidAmount * 100,
                    MidpointRounding.AwayFromZero);

                var baseShare = totalCents / participants.Count;
                var remainingCents = totalCents % participants.Count;

                for (var i = 0; i < participants.Count; i++)
                {
                    var shareCents = baseShare +
                        (i < remainingCents ? 1 : 0);

                    var share = shareCents / 100m;
                    var participantKey = (participants[i], currency);

                    balances[participantKey] =
                        balances.GetValueOrDefault(participantKey) - share;
                }
            }

            var userBalances = balances
                .GroupBy(x => x.Key.Currency)
                .SelectMany(currencyGroup =>
                {
                    return currencyGroup.Select(x =>
                    {
                        var userId = x.Key.UserId;
                        var currency = x.Key.Currency;

                        var paid = expenses
                            .Where(expense =>
                                (int)expense.Currency == currency &&
                                expense.UserIdAdded == userId &&
                                expense.ExpenseAllocations.Any(
                                    a => a.GroupId == groupId))
                            .Sum(expense => expense.Amount);

                        var owed = expenses
                            .Where(expense =>
                                (int)expense.Currency == currency &&
                                expense.ExpenseAllocations.Any(
                                    a => a.GroupId == groupId) &&
                                expense.ExpenseAllocations
                                    .First(a => a.GroupId == groupId)
                                    .ParticipantUserIds.Contains(userId))
                            .Sum(expense =>
                            {
                                var allocation = expense.ExpenseAllocations
                                    .First(a => a.GroupId == groupId);

                                var totalCents = (long)Math.Round(
                                    expense.Amount * 100,
                                    MidpointRounding.AwayFromZero);

                                var baseShare = totalCents /
                                    allocation.ParticipantUserIds.Count;

                                var remainingCents = totalCents %
                                    allocation.ParticipantUserIds.Count;

                                var participantIndex =
                                    allocation.ParticipantUserIds.IndexOf(userId);

                                var shareCents = baseShare +
                                    (participantIndex < remainingCents ? 1 : 0);

                                return shareCents / 100m;
                            });

                        return new UserBalanceResponse(
                            userId,
                            paid,
                            owed,
                            paid - owed,
                            currency,
                            null,
                            null,
                            string.Empty
                        );
                    });
                }).ToList();

            var userIds = userBalances
                .Select(balance => balance.userId)
                .Distinct()
                .ToList();

            var users = await _userRepository.FindByIdsAsync(userIds);

            var usersById = users.ToDictionary(user => user.Id);

            var balancesWithUserDetails = userBalances
                .Select(balance =>
                {
                    var user = usersById[balance.userId];

                    return new UserBalanceResponse(
                        balance.userId,
                        balance.paid,
                        balance.owed,
                        balance.balance,
                        balance.currency,
                        user.FirstName,
                        user.LastName,
                        user.Email
                    );
                })
                .ToList();

            return new GroupBalancesResponse(
                groupId,
                balancesWithUserDetails
            );
        }

        public async Task<ExpenseDetailsResponse> GetDetailsAsync(
    Guid groupId,
    Guid expenseId)
        {
            var currentUserId = _currentUserService.UserId;

            var group = await _groupRepository.FindByIdAsync(groupId);

            if (group is null)
                throw new GroupNotFoundException(groupId);

            if (!group.Members.Any(member => member.UserId == currentUserId))
                throw new UserIsNotGroupMemberException();

            var expense = await _expenseRepository.FindByIdAsync(expenseId);

            if (expense is null)
                throw new ExpenseNotFoundException();

            var allocation = expense.ExpenseAllocations
                .FirstOrDefault(x => x.GroupId == groupId);

            if (allocation is null)
                throw new ExpenseNotFoundException();

            var participantIds = allocation.ParticipantUserIds;

            var userIds = participantIds
                .Append(expense.UserIdAdded)
                .Distinct()
                .ToList();

            var users = await _userRepository.FindByIdsAsync(userIds);

            var usersById = users.ToDictionary(user => user.Id);

            if (!usersById.TryGetValue(expense.UserIdAdded, out var author))
                throw new ExpenseNotFoundException();

            var totalCents = (long)Math.Round(
                expense.Amount * 100,
                MidpointRounding.AwayFromZero);

            var baseShare = totalCents / participantIds.Count;
            var remainingCents = totalCents % participantIds.Count;

            var participants = participantIds
                .Select((participantId, index) =>
                {
                    var participant = usersById[participantId];

                    var shareCents = baseShare +
                        (index < remainingCents ? 1 : 0);

                    return new ExpenseParticipantResponse(
                        participant.Id,
                        participant.FirstName,
                        participant.LastName,
                        participant.Email,
                        shareCents / 100m
                    );
                })
                .ToList();

            return new ExpenseDetailsResponse(
                expense.Id,
                expense.Name,
                expense.Amount,
                expense.CategoryId,
                expense.UserIdAdded,
                author.FirstName,
                author.LastName,
                author.Email,
                expense.Date,
                (int)expense.Currency,
                participants
            );
        }
    }
}
