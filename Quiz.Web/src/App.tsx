import { Routes, Route, useNavigate } from "react-router-dom";
import QuizPage from "./pages/QuizPage";
import SettingsPage from "./pages/SettingsPage";
import AdminLayout from "./pages/admin/AdminLayout";
import UsersPage from "./pages/admin/UsersPage";

function QuizWrapper() {
  const nav = useNavigate();
  return <QuizPage onOpenSettings={() => nav("/settings")} />;
}

function SettingsWrapper() {
  const nav = useNavigate();
  return <SettingsPage onBack={() => nav("/")} />;
}

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<QuizWrapper />} />
      <Route path="/settings" element={<SettingsWrapper />} />

      <Route path="/admin" element={<AdminLayout />}>
        <Route path="users" element={<UsersPage />} />
        {/* next step: quotes + attempts */}
      </Route>
    </Routes>
  );
}