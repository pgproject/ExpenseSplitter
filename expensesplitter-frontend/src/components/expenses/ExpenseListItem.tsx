
import { Wallet } from "lucide-react";

import type { GetExpensesResponse } from "../../types/expense";
import { formatAmount, formatDate } from "../../utils/formatters";
import { getUserName } from "./expenseHelpers";

interface ExpenseListItemProps {
  expense: GetExpensesResponse;
  currentUserId: string | undefined;
  onClick: (expenseId: string) => void;
}

function ExpenseListItem({
  expense,
  currentUserId,
  onClick,
}: ExpenseListItemProps) {
  const addedByCurrentUser =
    currentUserId !== undefined && expense.userIdAdded === currentUserId;

  const authorName = getUserName(
    expense.userAddedFirstName,
    expense.userAddedLastName,
    expense.userAddedEmail
  );

  return (
    <button
      className="expense-item expense-item-button"
      onClick={() => onClick(expense.expenseId)}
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
          {addedByCurrentUser ? "Added by you" : `Added by ${authorName}`}
        </small>
      </div>

      <strong>{formatAmount(expense.amount, expense.currency)}</strong>
    </button>
  );
}

export default ExpenseListItem;
