
import { Link } from "react-router-dom";
import { ArrowLeft, Plus, Settings } from "lucide-react";

interface GroupDetailsHeaderProps {
  groupId: string;
  groupName: string;
  membersCount: number;
  onAddExpense: () => void;
}

function GroupDetailsHeader({
  groupId,
  groupName,
  membersCount,
  onAddExpense,
}: GroupDetailsHeaderProps) {
  return (
    <>
      <div className="group-back">
        <Link to="/" className="text-button">
          <ArrowLeft size={17} /> Back to dashboard
        </Link>
      </div>

      <header className="header group-page-header">
        <div>
          <h2>{groupName}</h2>
          <p>{membersCount} members · Group details</p>
        </div>

        <div className="group-header-actions">
          <Link
            to={`/groups/${groupId}/settings`}
            className="secondary-button"
          >
            <Settings size={18} /> Group settings
          </Link>

          <button
            className="primary-button"
            onClick={onAddExpense}
          >
            <Plus size={18} /> Add expense
          </button>
        </div>
      </header>
    </>
  );
}

export default GroupDetailsHeader;
