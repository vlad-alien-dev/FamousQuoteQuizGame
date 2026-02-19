import { useState } from "react";
import type { QuizMode } from "../types/dtos";
import { getMode, getUserId, setMode, setUserId } from "../state/settings";

export default function SettingsPage(props: { onBack: () => void }) {
  const [mode, setModeState] = useState<QuizMode>(getMode());
  const [userId, setUserIdState] = useState<string>(getUserId());

  function save() {
    setMode(mode);
    setUserId(userId.trim());
    props.onBack();
  }

  return (
    <div style={{ maxWidth: 520, margin: "40px auto", fontFamily: "system-ui" }}>
      <h2>Settings</h2>

      <div style={{ marginTop: 16 }}>
        <label style={{ display: "block", marginBottom: 8 }}>Quiz mode</label>
        <select value={mode} onChange={(e) => setModeState(e.target.value as QuizMode)}>
          <option value="Binary">Binary (Yes/No)</option>
          <option value="MultipleChoice">Multiple choice</option>
        </select>
      </div>

      <div style={{ marginTop: 16 }}>
        <label style={{ display: "block", marginBottom: 8 }}>UserId</label>
        <input
          value={userId}
          onChange={(e) => setUserIdState(e.target.value)}
          placeholder="Paste a seeded user GUID here"
          style={{ width: "100%" }}
        />
        <div style={{ fontSize: 12, opacity: 0.7, marginTop: 6 }}>
          For now, paste a UserId from the DB. Later we’ll add a Users dropdown.
        </div>
      </div>

      <div style={{ marginTop: 24, display: "flex", gap: 12 }}>
        <button onClick={save}>Save</button>
        <button onClick={props.onBack}>Cancel</button>
      </div>
    </div>
  );
}
