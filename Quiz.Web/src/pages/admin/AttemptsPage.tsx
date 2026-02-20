import { useEffect, useMemo, useState } from "react";
import SortHeader from "../../components/SortHeader";
import { listAttempts } from "../../api/attemptsApi";
import type { AttemptListItemDto } from "../../types/dtos";

function modeLabel(mode: any) {
  if (mode === 0 || mode === "Binary") return "Binary";
  if (mode === 1 || mode === "MultipleChoice") return "MultipleChoice";
  return String(mode);
}

export default function AttemptsPage() {
  const [items, setItems] = useState<AttemptListItemDto[]>([]);
  const [total, setTotal] = useState(0);

  const [userId, setUserId] = useState("");
  const [isCorrect, setIsCorrect] = useState<string>(""); // "", "true", "false"
  const [mode, setMode] = useState<string>(""); // "", "Binary", "MultipleChoice"

  const [fromUtc, setFromUtc] = useState("");
  const [toUtc, setToUtc] = useState("");

  const [page, setPage] = useState(1);
  const [pageSize] = useState(20);

  const [sortBy, setSortBy] = useState<string>("answeredAtUtc");
  const [sortDir, setSortDir] = useState<"asc" | "desc">("desc");

  const [err, setErr] = useState("");

  const normalizedFrom = useMemo(() => (fromUtc ? new Date(fromUtc).toISOString() : undefined), [fromUtc]);
  const normalizedTo = useMemo(() => (toUtc ? new Date(toUtc).toISOString() : undefined), [toUtc]);

  async function load() {
    setErr("");
    try {
      const res = await listAttempts({
        userId: userId.trim() || undefined,
        isCorrect: isCorrect === "" ? undefined : isCorrect === "true",
        mode: mode || undefined,
        fromUtc: normalizedFrom,
        toUtc: normalizedTo,
        page,
        pageSize,
        sortBy,
        sortDir,
      });

      setItems(res.items);
      setTotal(res.total);
    } catch (e: any) {
      setErr(e?.message ?? "Failed to load attempts");
    }
  }

  useEffect(() => {
    load();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [userId, isCorrect, mode, normalizedFrom, normalizedTo, page, sortBy, sortDir]);

  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  return (
    <div>
      {err && (
        <div style={{ padding: 10, border: "1px solid #f99", background: "#fff5f5", marginBottom: 12 }}>
          {err}
        </div>
      )}

      <div style={{ display: "flex", gap: 12, alignItems: "end", marginBottom: 12, flexWrap: "wrap" }}>
        <div>
          <div style={{ fontSize: 12, opacity: 0.7 }}>UserId</div>
          <input value={userId} onChange={(e) => (setPage(1), setUserId(e.target.value))} placeholder="GUID" />
        </div>

        <div>
          <div style={{ fontSize: 12, opacity: 0.7 }}>Mode</div>
          <select value={mode} onChange={(e) => (setPage(1), setMode(e.target.value))}>
            <option value="">All</option>
            <option value="Binary">Binary</option>
            <option value="MultipleChoice">MultipleChoice</option>
          </select>
        </div>

        <div>
          <div style={{ fontSize: 12, opacity: 0.7 }}>Correct</div>
          <select value={isCorrect} onChange={(e) => (setPage(1), setIsCorrect(e.target.value))}>
            <option value="">All</option>
            <option value="true">Correct</option>
            <option value="false">Wrong</option>
          </select>
        </div>

        <div>
          <div style={{ fontSize: 12, opacity: 0.7 }}>From</div>
          <input type="datetime-local" value={fromUtc} onChange={(e) => (setPage(1), setFromUtc(e.target.value))} />
        </div>

        <div>
          <div style={{ fontSize: 12, opacity: 0.7 }}>To</div>
          <input type="datetime-local" value={toUtc} onChange={(e) => (setPage(1), setToUtc(e.target.value))} />
        </div>
      </div>

      <table width="100%" cellPadding={8} style={{ borderCollapse: "collapse" }}>
        <thead>
          <tr style={{ borderBottom: "1px solid #ddd" }}>
            <SortHeader label="Answered" sortKey="answeredAtUtc" currentSortBy={sortBy} currentSortDir={sortDir}
              onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))} />
            <th>User</th>
            <th>Quote</th>
            <th>Correct author</th>
            <SortHeader label="Mode" sortKey="mode" currentSortBy={sortBy} currentSortDir={sortDir}
              onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))} />
            <SortHeader label="Correct" sortKey="isCorrect" currentSortBy={sortBy} currentSortDir={sortDir}
              onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))} />
            <th>Answer</th>
          </tr>
        </thead>
        <tbody>
          {items.map((a) => (
            <tr key={a.id} style={{ borderBottom: "1px solid #eee" }}>
              <td>{a.answeredAtUtc && a.answeredAtUtc !== "0001-01-01T00:00:00" ? new Date(a.answeredAtUtc).toLocaleString() : "-"}</td>
              <td>
                <div style={{ fontWeight: 600 }}>{a.userName}</div>
                <div style={{ opacity: 0.7, fontSize: 12 }}>{a.userEmail}</div>
              </td>
              <td style={{ maxWidth: 360, whiteSpace: "nowrap", overflow: "hidden", textOverflow: "ellipsis" }}>
                {a.quoteText}
              </td>
              <td>{a.correctAuthor}</td>
              <td>{modeLabel(a.mode)}</td>
              <td>{a.isCorrect ? "✅" : "❌"}</td>
              <td>{a.answer}</td>
            </tr>
          ))}
          {items.length === 0 && (
            <tr>
              <td colSpan={7} style={{ opacity: 0.7 }}>
                No attempts
              </td>
            </tr>
          )}
        </tbody>
      </table>

      <div style={{ display: "flex", gap: 12, alignItems: "center", marginTop: 12 }}>
        <button disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
          Prev
        </button>
        <div>
          Page {page} / {totalPages} (total {total})
        </div>
        <button disabled={page >= totalPages} onClick={() => setPage((p) => p + 1)}>
          Next
        </button>
      </div>
    </div>
  );
}