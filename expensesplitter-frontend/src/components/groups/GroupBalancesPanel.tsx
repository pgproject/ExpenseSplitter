
import type { GroupBalancesResponse } from "../../types/expense";
import { getCurrencyCode } from "../../utils/formatters";

interface GroupBalancesPanelProps {
  balances: GroupBalancesResponse | null;
}

function GroupBalancesPanel({
  balances,
}: GroupBalancesPanelProps) {
  if (!balances) {
    return (
      <div className="panel">
        <div className="panel-header">
          <h3>Group balances</h3>
        </div>
        <p>Unable to load balances.</p>
      </div>
    );
  }

  const sortedBalances = [...balances.balances].sort(
    (a, b) => b.balance - a.balance
  );

  return (
    <div className="panel">
      <div className="panel-header">
        <h3>Group balances</h3>
        <span className="group-count">
          {balances.balances.length}
        </span>
      </div>

      {sortedBalances.length === 0 ? (
        <p>No expenses to calculate balances yet.</p>
      ) : (
        sortedBalances.map((balance) => {
          const currencyCode = getCurrencyCode(balance.currency);

          const balanceClass =
            balance.balance > 0
              ? "positive"
              : balance.balance < 0
                ? "negative"
                : "";

          const fullName = [
            balance.firstName,
            balance.lastName,
          ]
            .filter((name) => name?.trim())
            .join(" ");

          const displayName = fullName || balance.email;

          const avatarLetter = (
            balance.firstName?.trim() ||
            balance.lastName?.trim() ||
            balance.email
          ).charAt(0).toUpperCase();

          return (
            <div
              className="member-item"
              key={`${balance.userId}-${balance.currency}`}
            >
              <div className="avatar">
                {avatarLetter}
              </div>

              <div className="item-info">
                <strong>{displayName}</strong>

                <small>
                  Paid: {balance.paid.toFixed(2)} {currencyCode}
                  {" · "}
                  Owed: {balance.owed.toFixed(2)} {currencyCode}
                </small>
              </div>

              <strong className={balanceClass}>
                {balance.balance > 0 ? "+" : ""}
                {balance.balance.toFixed(2)} {currencyCode}
              </strong>
            </div>
          );
        })
      )}
    </div>
  );
}

export default GroupBalancesPanel;
