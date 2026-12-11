
import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { ArrowLeft } from "lucide-react";

import GroupMembersPanel from "../components/groups/GroupMembersPanel";
import GroupSettingsPanel from "../components/groups/GroupSettingsPanel";

import { groupService } from "../services/groupService";
import { useAddGroupMember } from "../hooks/useAddGroupMember";
import { getCurrencyCode } from "../utils/formatters";

import type { GetGroupDetailsResponse } from "../types/group";

function GroupSettingsPage() {
  const { groupId } = useParams<{ groupId: string }>();

  const [group, setGroup] = useState<GetGroupDetailsResponse | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!groupId) {
      setError("Group ID is missing.");
      setIsLoading(false);
      return;
    }

    const loadGroup = async () => {
      try {
        setIsLoading(true);
        setError(null);

        const response = await groupService.getById(groupId);
        setGroup(response);
      } catch (err) {
        setError(
          err instanceof Error
            ? err.message
            : "Failed to load group."
        );
      } finally {
        setIsLoading(false);
      }
    };

    loadGroup();
  }, [groupId]);

  const {
    newMemberEmail,
    isAddingMember,
    addMemberError,
    addMemberSuccess,
    setNewMemberEmail,
    handleAddMember,
  } = useAddGroupMember({
    groupId,
    group,
    onGroupUpdated: setGroup,
    onMembersUpdated: () => {},
  });

  return (
    <main className="main">
      <div className="group-back">
        <Link
          to={groupId ? `/groups/${groupId}` : "/"}
          className="text-button"
        >
          <ArrowLeft size={17} /> Back to group
        </Link>
      </div>

      {isLoading ? (
        <div className="panel">
          <p>Loading group settings...</p>
        </div>
      ) : error ? (
        <div className="panel">
          <p className="negative">{error}</p>
        </div>
      ) : group ? (
        <>
          <header className="header">
            <div>
              <h2>{group.name} – Settings</h2>
              <p>Manage group members and preferences</p>
            </div>
          </header>

          <div className="group-settings-grid">
            <GroupMembersPanel
              members={group.members}
              newMemberEmail={newMemberEmail}
              isAddingMember={isAddingMember}
              addMemberError={addMemberError}
              addMemberSuccess={addMemberSuccess}
              onEmailChange={setNewMemberEmail}
              onAddMember={handleAddMember}
            />

            <GroupSettingsPanel
              settings={group.settings}
              currencyLabel={getCurrencyCode(
                group.settings.defaultCurrency
              )}
            />
          </div>
        </>
      ) : null}
    </main>
  );
}

export default GroupSettingsPage;
