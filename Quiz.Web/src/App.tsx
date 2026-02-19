import { useState } from "react";
import QuizPage from "./pages/QuizPage";
import SettingsPage from "./pages/SettingsPage";

export default function App() {
  const [page, setPage] = useState<"quiz" | "settings">("quiz");

  if (page === "settings") {
    return <SettingsPage onBack={() => setPage("quiz")} />;
  }

  return <QuizPage onOpenSettings={() => setPage("settings")} />;
}
