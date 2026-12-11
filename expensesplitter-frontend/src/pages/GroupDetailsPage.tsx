
import { useParams } from "react-router-dom";

import GroupExpensesList from "../components/expenses/GroupExpensesList";
import CreateExpenseModal from "../components/expenses/CreateExpenseModal";
import GroupDetailsHeader from "../components/groups/GroupDetailsHeader";
import GroupBalancesPanel from "../components/groups/GroupBalancesPanel";

import { useGroupDetails } from "../hooks/useGroupDetails";
import { useCreateExpense } from "../hooks/useCreateExpense";

function GroupDetailsPage() {
  const { groupId } = useParams<{ groupId: string }>();

  const {
    group,
    expenses,
    setExpenses,
    categories,
    balances,
    refreshBalances,
    isLoading,
    error,
  } = useGroupDetails(groupId);

  const {
    isCreateExpenseOpen,
    expenseName,
    amount,
    categoryId,
    currency,
    date,
    participantUserIds,
    isCreatingExpense,
    createExpenseError,
    setExpenseName,
    setAmount,
    setCategoryId,
    setCurrency,
    setDate,
    toggleParticipant,
    openCreateExpenseModal,
    closeCreateExpenseModal,
    handleCreateExpense,
  } = useCreateExpense(
    groupId,
    group,
    categories,
    setExpenses,
    refreshBalances
  );

  return (
    <>
      <main className="main">
        {isLoading ? (
          <div className="panel">
            <p>Loading group...</p>
          </div>
        ) : error ? (
          <div className="panel">
            <p className="negative">{error}</p>
          </div>
        ) : group ? (
          <>
            <GroupDetailsHeader
              groupId={groupId ?? ""}
              groupName={group.name}
              membersCount={group.members.length}
              onAddExpense={openCreateExpenseModal}
            />

            <GroupBalancesPanel balances={balances} />

            <GroupExpensesList 
            groupId={groupId ?? ""}
            expenses={expenses}
             />
          </>
        ) : null}
      </main>

      {isCreateExpenseOpen && group && (
        <CreateExpenseModal
          group={group}
          categories={categories}
          expenseName={expenseName}
          amount={amount}
          categoryId={categoryId}
          currency={currency}
          date={date}
          participantUserIds={participantUserIds}
          isCreatingExpense={isCreatingExpense}
          createExpenseError={createExpenseError}
          onClose={closeCreateExpenseModal}
          onSubmit={handleCreateExpense}
          onExpenseNameChange={setExpenseName}
          onAmountChange={setAmount}
          onCategoryChange={setCategoryId}
          onCurrencyChange={setCurrency}
          onDateChange={setDate}
          onToggleParticipant={toggleParticipant}
        />
      )}
    </>
  );
}

export default GroupDetailsPage;
