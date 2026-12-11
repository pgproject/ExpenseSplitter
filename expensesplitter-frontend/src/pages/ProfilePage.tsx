
import { useState } from "react";
import { User, ArrowLeft, Save } from "lucide-react";
import { Link } from "react-router-dom";

import { useAuth } from "../context/AuthContext";

function ProfilePage() {
  const { user, updateProfile } = useAuth();

  const [firstName, setFirstName] = useState(user?.firstName ?? "");
  const [lastName, setLastName] = useState(user?.lastName ?? "");

  const [isSaving, setIsSaving] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  const handleSubmit = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    setError("");
    setSuccess("");
    setIsSaving(true);

    try {
      await updateProfile({
        firstName: firstName.trim() || null,
        lastName: lastName.trim() || null,
      });

      setSuccess("Profile updated successfully.");
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : "Failed to update profile."
      );
    } finally {
      setIsSaving(false);
    }
  };

  return (
    <main className="main">
      <header className="header">
        <div>
          <Link to="/settings" className="back-link">
            <ArrowLeft size={16} /> Back to Settings
          </Link>

          <h2>Profile</h2>
          <p>Manage your personal information.</p>
        </div>
      </header>

      <section className="settings-section">
        <div className="panel">
          <div className="panel-header">
            <h3>
              <User size={20} /> Personal information
            </h3>
          </div>

          <form onSubmit={handleSubmit} className="profile-form">
            <div className="form-group">
              <label htmlFor="firstName">First name</label>
              <input
                id="firstName"
                type="text"
                maxLength={100}
                value={firstName}
                onChange={(e) => setFirstName(e.target.value)}
                placeholder="Enter your first name"
              />
            </div>

            <div className="form-group">
              <label htmlFor="lastName">Last name</label>
              <input
                id="lastName"
                type="text"
                maxLength={100}
                value={lastName}
                onChange={(e) => setLastName(e.target.value)}
                placeholder="Enter your last name"
              />
            </div>

            <div className="form-group">
              <label>Email</label>
              <input
                type="email"
                value={user?.email ?? ""}
                disabled
              />
            </div>

            {error && <p className="status-error">{error}</p>}
            {success && <p className="status-active">{success}</p>}

            <button type="submit" disabled={isSaving}>
              <Save size={16} />
              {isSaving ? "Saving..." : "Save changes"}
            </button>
          </form>
        </div>
      </section>
    </main>
  );
}

export default ProfilePage;
