
import { LoaderCircle } from "lucide-react";

import type { ExpenseDetailsResponse } from "../../types/expense";
import { formatAmount, formatDate } from "../../utils/formatters";
import { getUserName } from "./expenseHelpers";

interface ExpenseDetailsModalProps {
  expense: ExpenseDetailsResponse | null;
  isLoading: boolean;
  error: string | null;
  onClose: () => void;
}

function ExpenseDetailsModal({
  expense,
  isLoading,
  error,
  onClose,
}: ExpenseDetailsModalProps) {
  return (
    <div className="modal-overlay" onClick={onClose}>
      <div
        className="modal expense-details-modal"
        onClick={(event) => event.stopPropagation()}
      >
        <div className="modal-header">
          <h3>Expense details</h3>
          <button
            className="modal-close"
            onClick={onClose}
            type="button"
            aria-label="Close"
          >
            ×
          </button>
        </div>

        {isLoading ? (
          <div className="expense-details-loading">
            <LoaderCircle className="loading-spinner" size={28} />
            <p>Loading expense details...</p>
          </div>
        ) : error ? (
          <p className="form-error">{error}</p>
        ) : expense ? (
          <>
            <div className="expense-details-summary">
              <strong>{expense.name}</strong>
              <h2>{formatAmount(expense.amount, expense.currency)}</h2>
              <small>{formatDate(expense.date)}</small>
            </div>

            <div className="expense-details-author">
              <span>Added by</span>
              <strong>
                {getUserName(
                  expense.userAddedFirstName,
                  expense.userAddedLastName,
                  expense.userAddedEmail
                )}
              </strong>
            </div>

            <div className="expense-details-participants">
              <h4>Participants</h4>

              {expense.participants.map((participant) => (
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

                    {participant.userId === expense.userIdAdded && (
                      <small>Added this expense</small>
                    )}
                  </div>

                  <strong>
                    {formatAmount(participant.share, expense.currency)}
                  </strong>
                </div>
              ))}
            </div>
          </>
        ) : null}
      </div>
    </div>
  );
}

export default ExpenseDetailsModal;
