import { useEffect, useMemo, useState } from "react";
import { getNextQuestion, submitAnswer } from "../api/quizApi";
import { getMode, getUserId } from "../state/settings";
import type { AnswerResultDto, QuizMode, QuizQuestionDto } from "../types/dtos";

type UiState = "idle" | "loading" | "answering" | "answered" | "error";

export default function QuizPage(props: { onOpenSettings: () => void }) {
  const [ui, setUi] = useState<UiState>("idle");
  const [err, setErr] = useState<string>("");
  const [q, setQ] = useState<QuizQuestionDto | null>(null);
  const [result, setResult] = useState<AnswerResultDto | null>(null);

  const mode: QuizMode = getMode();
  const userId = getUserId();

  const title = useMemo(() => (mode === "Binary" ? "Binary mode" : "Multiple choice"), [mode]);

  async function loadNext() {
    setErr("");
    setResult(null);

    if (!userId) {
      setUi("error");
      setErr("UserId is not set. Open Settings and paste a user GUID.");
      return;
    }

    setUi("loading");
    try {
      const next = await getNextQuestion(userId, mode);
      setQ(next);
      setUi("answering");
    } catch (e: any) {
      setUi("error");
      setErr(e?.message ?? "Failed to load question");
    }
  }

  async function answer(option: string) {
    if (!q) return;

    setUi("loading");
    try {
      const r = await submitAnswer({ attemptId: q.attemptId, answer: option });
      setResult(r);
      setUi("answered");
    } catch (e: any) {
      setUi("error");
      setErr(e?.message ?? "Failed to submit answer");
    }
  }

  useEffect(() => {
    loadNext();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [mode, userId]);

  return (
    <div style={{ maxWidth: 720, margin: "40px auto", fontFamily: "system-ui" }}>
      <div style={{ display: "flex", justifyContent: "space-between", alignItems: "center" }}>
        <h2>Famous Quote Quiz</h2>
        <button onClick={props.onOpenSettings}>Settings</button>
      </div>

      <div style={{ opacity: 0.7, marginBottom: 16 }}>{title}</div>

      {ui === "error" && (
        <div style={{ padding: 12, border: "1px solid #f99", background: "#fff5f5", marginBottom: 16 }}>
          <strong>Error:</strong> {err}
        </div>
      )}

      {!q && ui !== "error" ? (
        <div>Loading…</div>
      ) : q ? (
        <div style={{ padding: 16, border: "1px solid #ddd", borderRadius: 8 }}>
          <div style={{ fontSize: 18, marginBottom: 16 }}>&ldquo;{q.quoteText}&rdquo;</div>

          {/* Options */}
          {ui !== "answered" && (
            <div style={{ display: "flex", gap: 12, flexWrap: "wrap" }}>
              {q.options.map((opt) => (
                <button key={opt} onClick={() => answer(opt)} disabled={ui !== "answering"}>
                  {opt}
                </button>
              ))}
            </div>
          )}

          {/* Result message */}
          {result && (
            <div style={{ marginTop: 16, padding: 12, borderRadius: 8, border: "1px solid #ddd" }}>
              <div style={{ fontWeight: 600 }}>{result.isCorrect ? "✅ Correct" : "❌ Wrong"}</div>
              <div style={{ marginTop: 6 }}>{result.message}</div>

              {/* Reveal author */}
              <div style={{ marginTop: 12, opacity: 0.85 }}>
                <strong>Author:</strong> {result.correctAuthor}
              </div>
            </div>
          )}

          {/* Next */}
          {ui === "answered" && (
            <div style={{ marginTop: 16 }}>
              <button onClick={loadNext}>Next</button>
            </div>
          )}

          {/* Binary extra: show proposed author on question */}
          {q.proposedAuthorName && ui !== "answered" && (
            <div style={{ marginTop: 12, opacity: 0.75 }}>
              Proposed author: <strong>{q.proposedAuthorName}</strong>
            </div>
          )}
        </div>
      ) : null}
    </div>
  );
}
