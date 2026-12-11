
import { useState } from "react";
import { Wallet, Receipt, LoaderCircle } from "lucide-react";

import type {
  GetExpensesResponse,
  ExpenseDetailsResponse,
} from "../../types/expense";

import { expenseService } from "../../services/expenseService";
import { formatAmount, formatDate } from "../../utils/formatters";
import { useAuth } from "../../context/AuthContext";

interface GroupExpensesListProps {
  groupId: string;
  expenses: GetExpensesResponse[];
}

function GroupExpensesList({
  groupId,
  expenses,
}: GroupExpensesListProps) {
  const { user } = useAuth();

  const [selectedExpense, setSelectedExpense] =
    useState<ExpenseDetailsResponse | null>(null);
  const [isLoadingDetails, setIsLoadingDetails] = useState(false);
  const [detailsError, setDetailsError] = useState<string | null>(null);

  async function handleExpenseClick(expenseId: string) {
    setIsLoadingDetails(true);
    setDetailsError(null);
    setSelectedExpense(null);

    try {
      const details = await expenseService.getDetails(
        groupId,
        expenseId
      );

      setSelectedExpense(details);
    } catch {
      setDetailsError("Failed to load expense details.");
    } finally {
      setIsLoadingDetails(false);
    }
  }

  function closeModal() {
    setSelectedExpense(null);
    setDetailsError(null);
  }

  function getUserName(
    firstName: string | null,
    lastName: string | null,
    email: string
  ) {
    return [firstName, lastName]
      .filter((name) => name?.trim())
      .join(" ") || email;
  }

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
          expenses.map((expense) => {
            const addedByCurrentUser =
              user !== null && expense.userIdAdded === user.id;

            const authorName = getUserName(
              expense.userAddedFirstName,
              expense.userAddedLastName,
              expense.userAddedEmail
            );

            return (
              <button
                className="expense-item expense-item-button"
                key={expense.expenseId}
                onClick={() => handleExpenseClick(expense.expenseId)}
                type="button"
              >
                <div className="expense-icon">
                  <Wallet size={20} />
                </div>

                <div className="item-info">
                  <strong>{expense.name}</strong>
                  <small>{formatDate(expense.date)}</small>

                  <small
                    className={
                      addedByCurrentUser
                        ? "expense-author expense-author-current"
                        : "expense-author expense-author-other"
                    }
                  >
                    {addedByCurrentUser
                      ? "Added by you"
                      : `Added by ${authorName}`}
                  </small>
                </div>

                <strong>
                  {formatAmount(expense.amount, expense.currency)}
                </strong>
              </button>
            );
          })
        )}
      </section>

      {(isLoadingDetails || detailsError || selectedExpense) && (
        <div className="modal-overlay" onClick={closeModal}>
          <div
            className="modal expense-details-modal"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="modal-header">
              <h3>Expense details</h3>
              <button
                className="modal-close"
                onClick={closeModal}
                type="button"
                aria-label="Close"
              >
                ×
              </button>
            </div>

            {isLoadingDetails ? (
              <div className="expense-details-loading">
                <LoaderCircle className="loading-spinner" size={28} />
                <p>Loading expense details...</p>
              </div>
            ) : detailsError ? (
              <p className="form-error">{detailsError}</p>
            ) : selectedExpense ? (
              <>
                <div className="expense-details-summary">
                  <strong>{selectedExpense.name}</strong>
                  <h2>
                    {formatAmount(
                      selectedExpense.amount,
                      selectedExpense.currency
                    )}
                  </h2>
                  <small>{formatDate(selectedExpense.date)}</small>
                </div>

                <div className="expense-details-author">
                  <span>Added by</span>
                  <strong>
                    {getUserName(
                      selectedExpense.userAddedFirstName,
                      selectedExpense.userAddedLastName,
                      selectedExpense.userAddedEmail
                    )}
                  </strong>
                </div>

                <div className="expense-details-participants">
                  <h4>Participants</h4>

                  {selectedExpense.participants.map((participant) => (
                    <div
                      className="expense-participant"
                      key={participant.userId}
                    >
                      <div>
                        <strong>
                          {getUserName(
                            participant.firstName,
                            participant.lastName,
                            participant.email
                          )}
                        </strong>
                        {participant.userId === selectedExpense.userIdAdded && (
                          <small>Added this expense</small>
                        )}
                      </div>

                      <strong>
                        {formatAmount(
                          participant.share,
                          selectedExpense.currency
                        )}
                      </strong>
                    </div>
                  ))}
                </div>
              </>
            ) : null}
          </div>
        </div>
      )}
    </>
  );
}

export default GroupExpensesList;
