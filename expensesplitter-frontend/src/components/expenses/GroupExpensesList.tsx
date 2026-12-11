
import { Receipt } from "lucide-react";

import type { GetExpensesResponse } from "../../types/expense";
import { useAuth } from "../../context/AuthContext";
import { useExpenseDetails } from "../../hooks/useExpenseDetails";
import ExpenseDetailsModal from "./ExpenseDetailsModal";
import ExpenseListItem from "./ExpenseListItem";

interface GroupExpensesListProps {
  groupId: string;
  expenses: GetExpensesResponse[];
}

function GroupExpensesList({
  groupId,
  expenses,
}: GroupExpensesListProps) {
  const { user } = useAuth();

  const {
    selectedExpense,
    isLoadingDetails,
    detailsError,
    openExpenseDetails,
    closeExpenseDetails,
  } = useExpenseDetails(groupId);

  const isDetailsModalOpen =
    isLoadingDetails || detailsError !== null || selectedExpense !== null;

  return (
    <>
      <section className="panel group-expenses-panel">
        <div className="panel-header">
          <h3>Group expenses</h3>
          <span className="group-count">{expenses.length}</span>
        </div>

        {expenses.length === 0 ? (
          <div className="empty-group-expenses">
            <Receipt size={36} />
            <strong>No expenses yet</strong>
            <p>There are no expenses assigned to this group.</p>
          </div>
        ) : (
          expenses.map((expense) => (
            <ExpenseListItem
              key={expense.expenseId}
              expense={expense}
              currentUserId={user?.id}
              onClick={openExpenseDetails}
            />
          ))
        )}
      </section>

      {isDetailsModalOpen && (
        <ExpenseDetailsModal
          expense={selectedExpense}
          isLoading={isLoadingDetails}
          error={detailsError}
          onClose={closeExpenseDetails}
        />
      )}
    </>
  );
}

export default GroupExpensesList;
