import type { QuizMode } from "../types/dtos";

const MODE_KEY = "quiz_mode";
const USER_KEY = "quiz_userId";

export function getMode(): QuizMode {
  const v = localStorage.getItem(MODE_KEY);
  return v === "MultipleChoice" ? "MultipleChoice" : "Binary";
}

export function setMode(mode: QuizMode) {
  localStorage.setItem(MODE_KEY, mode);
}

export function getUserId(): string {
  return localStorage.getItem(USER_KEY) ?? "";
}

export function setUserId(userId: string) {
  localStorage.setItem(USER_KEY, userId);
}
